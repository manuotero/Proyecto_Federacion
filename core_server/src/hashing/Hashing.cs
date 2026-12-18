

using System.Security.Cryptography;

public static class Hashing
{
        public static string GenerateHashPassword(string password)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(_saltSize);
        byte[] pass = Rfc2898DeriveBytes.Pbkdf2(password,
                                            salt,
                                            _iterations,
                                            HashAlgorithmName.SHA256,
                                            _kSize);

        return $"{_iterations}:{Convert.ToBase64String(salt)}:{Convert.ToBase64String(pass)}";
    }

    public static bool ValidateHashPasswd(string pass1, string pass2)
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
}