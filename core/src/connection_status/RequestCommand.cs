
public enum RequestMethod
{
    Login,
    PasswordChange
}

public static class RequestMethodExtensions
{
    public static string GetLogDesc(this RequestMethod status) => status switch
    {
        RequestMethod.Login => "Soliciting connection to ",
    };
}