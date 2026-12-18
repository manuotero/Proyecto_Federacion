
namespace core_server.control;

public static class AutomaticControlTasks
{
    public static async Task LogStatusControl(CancellationToken ct)
    {
        LogParser.UpdateLogPath();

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

    public static async Task NewUserControl(Database database)
    {
        while (true)
        {
            var nUserList = await database.ListNewUsers();
            
            if (nUserList.Any())
            {
                var actualDate = DateTime.Now;

                foreach((string username, DateTime userDate) user in nUserList)
                {
                    TimeSpan dif = actualDate - user.userDate;
                    if (dif.TotalHours > 24)
                    {
                        await database.DeleteUser(user.username);
                    }
                }
            }
        }
    }

    private static DateTime _lastLogDate;
}