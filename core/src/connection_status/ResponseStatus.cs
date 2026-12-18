
namespace core.data;
public enum ResponseStatus
{
    Detected = 000,
    Accepted = 100,
    NewUser = 101,
    Refused = 300,
    Blocked = 301,
    Closed = 200
}

public static class ResponseStatusExtensions
{
    public static int GetCode(this ResponseStatus status) => (int)status;
    public static string GetLogDesc(this ResponseStatus status) => status switch
    {
        ResponseStatus.Detected => "Detected connection from ",
        ResponseStatus.Accepted => "Accepted connection from ",
        ResponseStatus.NewUser => "New user attempted connection from ",
        ResponseStatus.Refused => "Refused connection from ",
        ResponseStatus.Blocked => "Blocked connection from ",
        ResponseStatus.Closed => "Closed connection from "
    };
}