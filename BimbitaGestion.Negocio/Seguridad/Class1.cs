using System;
using System.Collections.Generic;
using System.Text;

using System.Security.Cryptography;

namespace BimbitaGestion.Negocio.Seguridad
{
    /// <summary>
    /// Gestiona el hash y la verificación de contraseñas.
    /// </summary>
    public static class PasswordHasher
    {
        private const int Iteraciones = 600000;
        private const int TamanoHash = 32;

        /// <summary>
        /// Genera un hash seguro para una contraseña.
        /// </summary>
        public static string HashPassword(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(16);

            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                Iteraciones,
                HashAlgorithmName.SHA256,
                TamanoHash
            );

            return $"PBKDF2${Iteraciones}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
        }

        /// <summary>
        /// Comprueba si una contraseña coincide con su hash.
        /// </summary>
        public static bool VerifyPassword(
            string password,
            string storedHash)
        {
            try
            {
                string[] partes = storedHash.Split('$');

                if (partes.Length != 4 || partes[0] != "PBKDF2")
                    return false;

                int iteraciones = int.Parse(partes[1]);

                if (iteraciones < 100000 || iteraciones > 2000000)
                    return false;

                byte[] salt = Convert.FromBase64String(partes[2]);
                byte[] hashOriginal = Convert.FromBase64String(partes[3]);

                if (salt.Length != 16 || hashOriginal.Length != TamanoHash)
                    return false;

                byte[] hashCalculado = Rfc2898DeriveBytes.Pbkdf2(
                    password,
                    salt,
                    iteraciones,
                    HashAlgorithmName.SHA256,
                    TamanoHash
                );

                return CryptographicOperations.FixedTimeEquals(
                    hashOriginal,
                    hashCalculado
                );
            }
            catch
            {
                return false;
            }
        }
    }
}