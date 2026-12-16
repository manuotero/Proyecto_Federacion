

using System.Net.Sockets;

public static class ClientConnection
{
    public static async Task LaunchSocket(TcpClient client)
    {
        string remoteIp = client.Client.RemoteEndPoint?.ToString() ?? "unknown";
        
    
    }


    private static StreamReader _clientReader;
    private static StreamWriter _clientWriter;
}