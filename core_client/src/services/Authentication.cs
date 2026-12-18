
using core.data;

public class Authentication
{
    public Authentication(ClientConnection c, ClientSession s)
    {
        _connection = c;
        _session = s;
    }

    public async Task<OperationResult<User>> LoginAsync(
        string username,
        string password,
        CancellationToken ct = default)
    {
        try
        {
            var response = await _connection.SendRequest(
                RequestMethod.Login,
                new { Username = username, Password = password },
                ct);

            if (!response.IsOk || response.Data is null)
            {
                return OperationResult<User>.Fail(
                    response.Status);
            }

            User user = response.DeserializeData<User>();
            _session.Authenticate(user);

            return OperationResult<User>.Ok(response.Status, user);
        }
        catch (OperationCanceledException)
        {
            return OperationResult<User>.Fail(ResponseStatus.Refused);
        }
        catch (IOException)
        {
            return OperationResult<User>.Fail(ResponseStatus.Refused);
        }
    }

    public void Logout() => _session.Clear();


    private ClientConnection _connection;
    private ClientSession _session;
}