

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

        await _database.InsertNewUser("Javier");
        _serverListener.Start();

        //Tareas Automáticas

        _ = Task.Run(() => NewUserControl());

        while (true)
        {
            TcpClient client = await _serverListener.AcceptTcpClientAsync();
            _ = Task.Run(() => ClientHandler(client));
        }
    }

    private async Task ClientHandler(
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
                    var userName = message.Split('\\')[0];
                    var password = message.Split('\\')[1];

                    var validation = await _database.ValidateConnectionParameters(userName, password);

                    switch (validation)
                    {
                        //Login normal
                        case 1:
                            await writer.WriteLineAsync("1111");
                        break;
                        
                        //Nuevo usuario
                        case 2:
                            await writer.WriteLineAsync("2222");

                            var nPassword = await reader.ReadLineAsync();

                            await _database.NewPassword(userName, nPassword);
                            
                            await writer.WriteLineAsync("1111");
                        break;

                        default:
                            await writer.WriteLineAsync("0000");
                        break;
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

    private async Task NewUserControl()
    {
        while (true)
        {
            var nUserList = await _database.ListNewUsers();
            
            if (nUserList.Any())
            {
                var actualDate = DateTime.Now;

                foreach((string username, DateTime userDate) user in nUserList)
                {
                    TimeSpan dif = actualDate - user.userDate;
                    if (dif.TotalHours > 24)
                    {
                        await _database.DeleteUser(user.username);
                    }
                }
            }
        }
    }

    private Database _database;
    private TcpListener _serverListener;
    private int _port;
}