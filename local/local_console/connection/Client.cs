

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
            
            var responseType = 0;
            
            string? response;
            while((response = await reader.ReadLineAsync()) != null 
                    && responseType == 0)
            {
                if (response.Equals("1111"))
                {
                    Console.WriteLine($"[LOCAL] Connected to {_ip}:{_port} succesfully");
                    responseType = 1;
                }else if (response.Equals("2222"))
                {
                    Console.WriteLine($"[LOCAL] New user connected to {_ip}:{_port}.");
                    var nPass = ChangePassword();
                    responseType = 2;
                }
                else
                {
                    Console.WriteLine($"[LOCAL] Unable to connect to {_ip}:{_port}: wrong parameters");
                    responseType = 3;
                }
            }
 
            client.Close();

        }catch(SocketException e)
        {
            Console.WriteLine($"[LOCAL] Unable to connect to {_ip}:{_port}: {e.Message}");
        }
    }

    private async Task<string> ChangePassword()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("PASSWORD CHANGE: ");
            Console.Write("New password: ");
            var passW1 = Console.ReadLine();
            Console.Write("Confirm password: ");
            var passW2 = Console.ReadLine();

            if (passW1.Equals(passW2))
            {
                return passW1;
            }
        }
    }
    
    private int _port;
    private string _ip;
}