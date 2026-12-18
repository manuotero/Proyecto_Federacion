

using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using core.data;
using core.Protocol;

public static class ClientHandler
{
    public static async Task LaunchSocket(TcpClient client, Database database,
                                            CancellationToken ct)
    {
        _remoteIp = client.Client.RemoteEndPoint?.ToString() ?? "unknown";
        _database = database;
        
        await LogParser.ConnectionMessageBuilder(_remoteIp, ResponseStatus.Detected);

        try
        {
            using(client)
            await using (NetworkStream stream = client.GetStream())
            {
                try
                {
                    while (!ct.IsCancellationRequested)
                    {
                        RequestEnvelope? request = await ProtocolSerializer.ReceiveAsync<RequestEnvelope>(
                            stream,
                            ct: ct
                        );

                        if (request is null) break;

                        ResponseEnvelope response = await HandleRequest(request, ct);

                        await LogParser.ConnectionMessageBuilder(_remoteIp, response.Status);
                        
                        await ProtocolSerializer.SendAsync(stream, response, ct: ct);
                    }
                }catch(OperationCanceledException) when (ct.IsCancellationRequested){}
            }
            
        }catch (IOException ex) when (ex.InnerException is SocketException { ErrorCode: 10053 or 10054 })
        {
            await LogParser.ConnectionMessageBuilder(_remoteIp, ResponseStatus.Blocked);
        }
        finally
        {
            await LogParser.ConnectionMessageBuilder(_remoteIp, ResponseStatus.Closed);
        }
    }

    private static async Task<ResponseEnvelope> HandleRequest(RequestEnvelope? re, 
                                                CancellationToken ct)
    {
        if (re is null)
        {
            await LogParser.ConnectionMessageBuilder(_remoteIp, ResponseStatus.Refused);
            return ResponseEnvelope.Create(ResponseStatus.Refused, null, null);
        }

        return re.Command switch
        {
            RequestMethod.Login => await ValidateLogin(re),
            _=> ResponseEnvelope.Create(ResponseStatus.Refused, null, null)
        };
    }

    private static async Task<ResponseEnvelope> ValidateLogin(RequestEnvelope re)
    {
        if (re.Data is not {ValueKind: JsonValueKind.Object} data ||
            !data.TryGetProperty("Username", out var userprop) || userprop.ValueKind != JsonValueKind.String ||
            !data.TryGetProperty("Username", out var passprop) || passprop.ValueKind != JsonValueKind.String )
            return ResponseEnvelope.Create(ResponseStatus.Refused, null, null);

        var validation = await _database.ValidateConnectionParameters(userprop.GetString(), passprop.GetString());

        return validation switch
        {
            0 => ResponseEnvelope.Create(ResponseStatus.Refused, null, null),
            1 => ResponseEnvelope.Create(ResponseStatus.Accepted, null, null),
            2 => ResponseEnvelope.Create(ResponseStatus.NewUser, null, null)
        };
    }

    private static Database _database;
    private static string _remoteIp;
}