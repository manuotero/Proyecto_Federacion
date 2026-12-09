

using System.Net.Sockets;
using System.Text;

public class Client
{
    public Client(int port, string ip)
    {
        _ip = ip;
        _port = port;
    }

    public async Task LaunchClient()
    {
        Console.Write("Username: ");
        var username = Console.ReadLine();
        Console.Write("Password: ");
        var password = Console.ReadLine();

        var message = username + "\\" + password;

        try
        {
            using var client = new TcpClient();

            await client.ConnectAsync(_ip, _port);

            await using NetworkStream stream = client.GetStream();
            using var reader = new StreamReader(stream, Encoding.UTF8);
            using var writer = new StreamWriter(stream, Encoding.UTF8) {AutoFlush = true};

            await writer.WriteLineAsync(message);

            string? response;
            while ((response = await reader.ReadLineAsync()) != null)
            {
                Console.WriteLine($"[LOCAL <- SERVER] {response}");
            }

        
        }catch(SocketException e)
        {
            Console.WriteLine($"[LOCAL] Unable to connec to {_ip}:{_port}: {e.Message}");
        }
    }
    
    private int _port;
    private string _ip;
}