using System.Net;
using System.Net.Sockets;

namespace core_server;

public static class ServerLauncher
{
    public static async Task Launch(CancellationToken ct)
    {
        _clientListener.Start();

        //Automatic Tasks
        _ = Task.Run(() => ExecuteAutomaticTasks(ct));

        while (true)
        {
            TcpClient client = await _clientListener.AcceptTcpClientAsync();
            _ = Task.Run(() => ClientConnection.LaunchSocket(client));
        }
    }

    private static async Task ExecuteAutomaticTasks(CancellationToken ct)
    {
        
    }



    private const int _port = 5000;
    private static Database _database 
        = new("localhost", "federation", "root", "220801Cepo.");
    private static TcpListener _clientListener
        = new(IPAddress.Any, _port);
}
