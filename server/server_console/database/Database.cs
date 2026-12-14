

using System.Security.Cryptography;
using MySqlConnector;

public class Database
{
    public Database(string server,
        string database,
        string id,
        string passwd)
    {
        _builder = new MySqlConnectionStringBuilder
        {
            Server = server,
            Database = database,
            UserID = id,
            Password = passwd,
            SslMode = MySqlSslMode.Required
        };
    }

    public async Task<int> ValidateConnectionParameters(string username,
                                                    string passwd)
    {
        string query = @"SELECT username, password, new_user
                        FROM users
                        WHERE username = @username;";

        using (var connection = new MySqlConnection(_builder.ConnectionString))
        {
            await connection.OpenAsync();
            await using (var command = new MySqlCommand(query, connection))
            {
                command.Parameters.Add("@username", MySqlDbType.VarChar, 20).Value = username;

                await using var reader = await command.ExecuteReaderAsync();
                if (!await reader.ReadAsync()) return 0;

                var lPassword = reader.GetString("password");
                var isNewUser = reader.GetBoolean("new_user");

                //0 -> Datos incorrectos
                //1 -> Datos correctos, conexión normal
                //2 -> Nuevo Usuario

                if (ValidateHashPasswd(passwd, lPassword)){ 
                    
                    if (isNewUser) return 2;
                    return 1;
                } else return 0;
            }            
        }
    }

    public async Task InsertNewUser(string username)
    {
        string query = @"INSERT INTO users (username, password)
            VALUES (@username, @password);";

        using (var connection = new MySqlConnection(_builder.ConnectionString))
        {
            await connection.OpenAsync();
            await using (var command = new MySqlCommand(query, connection))
            {
                var pass = RandomNumberGenerator.GetString(new ReadOnlySpan<char>(_validChars), 10);
                (byte[], byte[]) saltPass = GenerateHashPassword(pass);
                string password = $"{_iterations}:{Convert.ToBase64String(saltPass.Item1)}:{Convert.ToBase64String(saltPass.Item2)}";

                command.Parameters.Add("@username", MySqlDbType.VarChar, 20).Value = username;
                command.Parameters.Add("@password", MySqlDbType.VarChar, 255).Value = password;
                    
                command.ExecuteNonQuery();
            }            
        }
    }

    public async Task NewPassword(string username, string password)
    {
        string query = @"UPDATE users
                        SET password = @nPassword
                        WHERE username = @username;";

        using (var connection = new MySqlConnection(_builder.ConnectionString))
        {
            await connection.OpenAsync();
            await using (var command = new MySqlCommand(query, connection))
            {
                (byte[], byte[]) saltPass = GenerateHashPassword(password);
                string hPassword = $"{_iterations}:{Convert.ToBase64String(saltPass.Item1)}:{Convert.ToBase64String(saltPass.Item2)}";

                command.Parameters.Add("@username", MySqlDbType.VarChar, 20).Value = username;
                command.Parameters.Add("@password", MySqlDbType.VarChar, 255).Value = password;
                    
                command.ExecuteNonQuery();
            }            
        }
    }

    private (byte[] salt, byte[] password) GenerateHashPassword(string password)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(_saltSize);
        return (salt, Rfc2898DeriveBytes.Pbkdf2(password,
                                            salt,
                                            _iterations,
                                            HashAlgorithmName.SHA256,
                                            _kSize));
    }

    private bool ValidateHashPasswd(string pass1, string pass2)
    {
        var parts = pass2.Split(':');

        if (parts.Length != 3 || !int.TryParse(parts[0], out int iterations)) return false;

        byte[] passSalt = Convert.FromBase64String(parts[1]);
        byte[] expected = Convert.FromBase64String(parts[2]);

        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(pass1,
                                            passSalt,
                                            iterations,
                                            HashAlgorithmName.SHA256,
                                            expected.Length);

        return CryptographicOperations.FixedTimeEquals(hash, expected);
    }
    
    private const int _saltSize = 16;
    private const int _kSize = 32;
    private const int _iterations = 600_000;
    private char[] _validChars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnopqrstuvwxyz23456789!@#$%".ToCharArray();
    private MySqlConnectionStringBuilder _builder;
}