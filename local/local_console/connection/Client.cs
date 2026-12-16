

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
        var tries = 3;

        try
        {
            using var client = new TcpClient();

            await client.ConnectAsync(_ip, _port);

            await using NetworkStream stream = client.GetStream();
            using var reader = new StreamReader(stream, Encoding.UTF8);
            using var writer = new StreamWriter(stream, Encoding.UTF8) {AutoFlush = true};

            while(tries > 0)
            {
                Console.Write("Username: ");
                var username = Console.ReadLine();
                Console.Write("Password: ");
                var password = Console.ReadLine();

                var message = username + "\\" + password;

                await writer.WriteLineAsync(message);
                
                string? response;
                while((response = await reader.ReadLineAsync()) != null)
                {
                    if (response.Equals("100"))
                    {
                        Console.WriteLine($"[LOCAL] Connected to {_ip}:{_port} succesfully");
                        
                    
                    }else if (response.Equals("101"))
                    {
                        Console.WriteLine($"[LOCAL] New user connected to {_ip}:{_port}.");
                        var nPass = ChangePassword();
                        await writer.WriteLineAsync(nPass);
                    }
                    else
                    {
                        Console.WriteLine($"[LOCAL] Unable to connect to {_ip}:{_port}: wrong parameters");
                        tries--;
                        break;
                    }
                }
            }

            if (tries == 0)
            {
                Console.WriteLine($"[LOCAL] Too many attempts to connect to {_ip}:{_port}.");
            }

            client.Close();

        }catch(SocketException e)
        {
            Console.WriteLine($"[LOCAL] Unable to connect to {_ip}:{_port}: {e.Message}");
        }
    }

    private string ChangePassword()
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
    
    private readonly int _port;
    private readonly string _ip;
}