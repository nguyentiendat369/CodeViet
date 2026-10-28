using System;
using System.Security.Cryptography;

namespace CodeViet.Services
{
    public static class PasswordService
    {
        const int Iterations = 150000;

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
