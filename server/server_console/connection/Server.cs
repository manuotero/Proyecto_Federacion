

using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using Microsoft.Extensions.Hosting;

public class Server
{
    public Server(int port, string server, string database,
                string id, string password)
    {
        _serverListener = new TcpListener(IPAddress.Any, port);
        _port = port;
        _database = new Database(server, database, id, password);
    }

    public async Task StartServer()
    {
        _serverListener.Start();

        Console.WriteLine($"[SERVER] awaiting connections on port " + _port);

        while (true)
        {
            TcpClient client = await _serverListener.AcceptTcpClientAsync();

            _ = Task.Run(() => AsyncClientHandler(client));
        }
    }

    private async Task AsyncClientHandler(
        TcpClient client)
    {
        string remoteIp = client.Client.RemoteEndPoint?.ToString() ?? "unknown";

        Console.WriteLine($"[SERVER] detected connection from " + remoteIp);

        try
        {
            using(client)
            await using (NetworkStream stream = client.GetStream())
            using (var reader = new StreamReader(stream, Encoding.UTF8))
            using (var writer = new StreamWriter(stream, Encoding.UTF8) {AutoFlush = true})
            {
                string? message;
                while ((message = await reader.ReadLineAsync()) != null)
                {
                    string username = message.Trim('\\');
                    string password = message.Trim('\\');

                    var validation = _database.ValidateConnectionParameters(username, password);

                    if (await validation == 1)
                    {
                        await writer.WriteLineAsync($"OK: Message received by server ({DateTime.Now:HH:mm:ss})");
                    }
                    else if (await validation == 0)
                    {
                        await writer.WriteLineAsync($"Attempted connection with unregistered parameters ({DateTime.Now:HH:mm:ss})");
                    }
                    else
                    {
                        //Lógica de nuevo usuario
                        await writer.WriteLineAsync($"New user trying to log in. Set new PASSWORD");

                        while((message = await reader.ReadLineAsync()) != null)
                        {
                            
                        }
                    }
                }
            }
        }catch(Exception e)
        {
            Console.WriteLine($"[SERVER] Error on connection with {remoteIp}: {e.Message}");
        }
        finally
        {
            Console.WriteLine($"[SERVER] Closed connection with {remoteIp}");
        }
    }

    private Database _database;
    private TcpListener _serverListener;
    private int _port;
}