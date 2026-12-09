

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
        string query = @"SELECT username, password, active, new_user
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

    private bool ValidateHashPasswd(string pass1, string pass2)
    {
        var parts = pass2.Split('.');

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
    
    private MySqlConnectionStringBuilder _builder;
}