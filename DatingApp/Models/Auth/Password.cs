using System;
using System.Collections.Generic;
using System.Text;
using System.Security.Cryptography;

namespace DatingApp.Models.Auth
{
    internal class Password
    {
        /// <summary>
        /// salt + hashed password
        /// </summary>
        internal string m_password_salt_hash { get; private set; } = string.Empty;


        #region CONSTRUCTORS
        internal Password(string password, bool isHash = false)
        {
            if (!isHash)
            {
                m_password_salt_hash = Hash(password);
            } else
            {
                m_password_salt_hash = password;
            }
        }
        #endregion

        #region FUNCTIONS
        internal void Save()
        {
            // Save password in database
        }

        internal void Sync()
        {
            // Get Password from database
        }
        #endregion

        #region STATIC
        // Password Hashing and verification -------------
        static readonly int SALT_SIZE = 16; // in bytes
        static readonly int HASH_SIZE = 32; // in bytes
        static readonly int ITERATIONS = 600_000;

        /// <summary>
        /// Returns your password in hashed format
        /// </summary>
        internal static string Hash(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(SALT_SIZE);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, ITERATIONS, HashAlgorithmName.SHA256, HASH_SIZE);
            return Convert.ToBase64String(salt) + "." + Convert.ToBase64String(hash);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="password">input password (not hashed (just the password))</param>
        /// <param name="stored">stored user password (salt + hashed password)</param>
        /// <returns></returns>
        internal static bool Verify(string password, string stored)
        {
            string[] stored_parts = stored.Split('.');
            byte[] salt = Convert.FromBase64String(stored_parts[0]);
            byte[] stored_hash = Convert.FromBase64String(stored_parts[1]);
            byte[] password_hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, ITERATIONS, HashAlgorithmName.SHA256, 32);
            return CryptographicOperations.FixedTimeEquals(password_hash, stored_hash);
        }
        // -------------

        /*
        static bool EqualPasswords(string[] passwords)
        {
            if (passwords.Length < 1)
                return false;

            for (int i = 0; i < passwords.Length - 1; i++)
            {
                if (passwords[i] != passwords[i + 1])
                    return false;
            }

            return true;
        }
        */
        #endregion
    }
}
