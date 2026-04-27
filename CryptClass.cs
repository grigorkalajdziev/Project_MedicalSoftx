using System;
using System.Security.Cryptography;
using System.Text;

namespace DXApplication1
{
    public class CryptClass
    {
        private const int SaltSize = 16;      // 128 bit
        private const int KeySize = 32;       // 256 bit
        private const int Iterations = 10000; // PBKDF2 iterations

        // HASH PASSWORD (store in DB)
        public static string HashPassword(string password)
        {
            byte[] salt = new byte[SaltSize];
            using (var rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(salt);
            }

            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations))
            {
                byte[] hash = pbkdf2.GetBytes(KeySize);

                // Format: iterations.salt.hash
                return Iterations + "." +
                       Convert.ToBase64String(salt) + "." +
                       Convert.ToBase64String(hash);
            }
        }

        // VERIFY PASSWORD (during login)
        public static bool VerifyPassword(string enteredPassword, string storedHash)
        {
            try
            {
                string[] parts = storedHash.Split('.');
                int iterations = int.Parse(parts[0]);
                byte[] salt = Convert.FromBase64String(parts[1]);
                byte[] hash = Convert.FromBase64String(parts[2]);

                using (var pbkdf2 = new Rfc2898DeriveBytes(enteredPassword, salt, iterations))
                {
                    byte[] enteredHash = pbkdf2.GetBytes(hash.Length);

                    return SlowEquals(hash, enteredHash);
                }
            }
            catch
            {
                return false;
            }
        }

        private static bool SlowEquals(byte[] a, byte[] b)
        {
            uint diff = (uint)a.Length ^ (uint)b.Length;
            for (int i = 0; i < a.Length && i < b.Length; i++)
                diff |= (uint)(a[i] ^ b[i]);
            return diff == 0;
        }
    }
}
