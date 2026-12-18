using System.Net;
using System.Net.Sockets;
using core_server.control;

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
            _ = Task.Run(() => ClientHandler.LaunchSocket(client, _database, ct));
        }
    }

    private static async Task ExecuteAutomaticTasks(CancellationToken ct)
    {
        await AutomaticControlTasks.LogStatusControl(ct);
        await AutomaticControlTasks.NewUserControl(_database);
    }

    private const int _port = 5000;
    private static Database _database 
        = new("localhost", "federation", "root", "220801Cepo.");
    private static TcpListener _clientListener
        = new(IPAddress.Any, _port);
}
