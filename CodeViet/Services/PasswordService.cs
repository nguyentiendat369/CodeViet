using System;
using System.Linq;
using System.Security.Cryptography;

namespace CodeViet.Services
{
    public static class PasswordService
    {
        const int Iterations = 150000;

        // Temporary passwords leave out look-alikes such as 0 and O, since people copy them by hand.
        const string TemporaryCharacters = "abcdefghjkmnpqrstuvwxyzABCDEFGHJKLMNPQRSTUVWXYZ23456789";

        public static string Hash(string password)
        {
            var salt = new byte[16];
            using (var rng = RandomNumberGenerator.Create())
                rng.GetBytes(salt);
            using (
                var kdf = new Rfc2898DeriveBytes(
                    password,
                    salt,
                    Iterations,
                    HashAlgorithmName.SHA256
                )
            )
                return Iterations
                    + ":"
                    + Convert.ToBase64String(salt)
                    + ":"
                    + Convert.ToBase64String(kdf.GetBytes(32));
        }

        // Twelve random characters with a letter and a digit, like the rule for a password a person chooses.
        public static string GenerateTemporary()
        {
            var password = new char[12];
            var random = new byte[1];
            // Bytes past the last whole multiple are dropped, so every character is equally likely.
            int limit = 256 - 256 % TemporaryCharacters.Length;
            using (var rng = RandomNumberGenerator.Create())
            {
                do
                {
                    for (int i = 0; i < password.Length; )
                    {
                        rng.GetBytes(random);
                        if (random[0] < limit)
                            password[i++] = TemporaryCharacters[random[0] % TemporaryCharacters.Length];
                    }
                } while (!password.Any(char.IsDigit) || !password.Any(char.IsLetter));
            }
            return new string(password);
        }

        public static bool Verify(string password, string hash)
        {
            try
            {
                var p = hash.Split(':');
                int count = int.Parse(p[0]);
                if (count < 100000 || count > 1000000)
                    return false;
                var expected = Convert.FromBase64String(p[2]);
                using (
                    var kdf = new Rfc2898DeriveBytes(
                        password,
                        Convert.FromBase64String(p[1]),
                        count,
                        HashAlgorithmName.SHA256
                    )
                )
                {
                    var actual = kdf.GetBytes(32);
                    if (expected.Length != actual.Length)
                        return false;
                    int difference = 0;
                    for (int i = 0; i < actual.Length; i++)
                        difference |= actual[i] ^ expected[i];
                    return difference == 0;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}
