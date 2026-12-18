

using core.data;

public class ClientSession
{
    public void Authenticate(User user, Club? club = null)
    {
        User = user;
        Club = club;
    }

    public void Clear()
    {
        User = null;
        Club = null;
    }

    public User? User {get; private set;}
    public Club? Club {get; private set;}

    public bool Authenticated => User is not null;
    public bool NewUser => User?.NewUser ?? false;
}