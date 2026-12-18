

using System.Net.Sockets;
using core.data;
using core.Protocol;

public record ConnectionParameters(
    int Port,
    string Host,
    TimeSpan Timeout
);

public class ClientConnection
{
    public ClientConnection(ConnectionParameters cp)
    {
        _params = cp;
    }

    public async Task LaunchClient(CancellationToken ct = default)
    {
        _client = new TcpClient();
        await _client.ConnectAsync(_params.Host, _params.Port, ct);

        _clientStream = _client.GetStream();
    }

    public async Task<ResponseEnvelope>SendRequest(
        RequestMethod command,
        object? payload = null,
        CancellationToken ct = default
    ){
        if (_clientStream is null)
            throw new InvalidOperationException("ERROR: No active connection to the server.");
        
        using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        timeoutCts.CancelAfter(_params.Timeout);

        await _requestLocker.WaitAsync(timeoutCts.Token);
        try
        {
            var request = RequestEnvelope.Create(command, payload, ProtocolSerializer.JsonOptions);

            await ProtocolSerializer.SendAsync(_clientStream, request, ct: timeoutCts.Token);

            ResponseEnvelope? response = await ProtocolSerializer.ReceiveAsync<ResponseEnvelope>(
                _clientStream,
                ct: timeoutCts.Token
            );

            if (response is null)
                throw new EndOfStreamException("Server closed connection before response.");
            
            return response;
        }
        catch (IOException)
        {
            ConnectionLost?.Invoke();
            throw;
        }
        finally
        {
            _requestLocker.Release();
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_clientStream is not null) await _clientStream.DisposeAsync();
        _client?.Dispose();
        _requestLocker.Dispose();
    }

    public event Action? ConnectionLost;

    private readonly SemaphoreSlim _requestLocker = new(1, 1);
    private readonly ConnectionParameters _params;
    private TcpClient? _client;
    private Stream? _clientStream;
}