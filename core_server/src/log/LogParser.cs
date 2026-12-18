using System.Globalization;
using System.Text;

using core.data;

public static class LogParser
{
    public static void UpdateLogPath()
    {
        _now = DateTime.Now;
        string baseFolder = Path.Combine(AppContext.BaseDirectory, "logs");
        string date = _now.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture);
        string dateWHours = _now.ToString("dd-MM-yyyy_HH-mm", CultureInfo.InvariantCulture);
        string newFolder = Path.Combine(baseFolder, $"{date}");

        Directory.CreateDirectory(newFolder);

        _logpath = Path.Combine(newFolder, $"{dateWHours}.txt");        
    }

    public static async Task ConnectionMessageBuilder(string remoteIp, ResponseStatus status)
    {
        StringBuilder msg = 
            new StringBuilder($"[{DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss", CultureInfo.InvariantCulture)}] :> ");
        
        msg.Append(ResponseStatusExtensions.GetLogDesc(status));
        msg.Append($": {remoteIp}\n");
        
        await ParseMessage(msg.ToString());
    }

    private static async Task ParseMessage(string msg)
    {
        await _semaphore.WaitAsync();
        try
        {
            if (_logpath is not null)
            {
                await File.AppendAllTextAsync(_logpath, msg);
            }
        }
        finally
        {
            _semaphore.Release();
        }
    }

    private static DateTime _now;
    private static string? _logpath;
    private static readonly SemaphoreSlim _semaphore = new(1, 1);
}