
namespace core_server.control;

public static class AutomaticControlTasks
{
    public static async Task LogStatusControl(CancellationToken ct)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromMinutes(10));

        try
        {
            while (await timer.WaitForNextTickAsync(ct))
            {
                LogParser.UpdateLogPath();
            }
        }
        catch (OperationCanceledException)
        {
            
        }
    }


    private static DateTime _lastLogDate;
}