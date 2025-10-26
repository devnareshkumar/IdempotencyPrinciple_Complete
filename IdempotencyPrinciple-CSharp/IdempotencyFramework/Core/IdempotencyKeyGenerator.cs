using System;
using System.Security.Cryptography;
using System.Text;

namespace IdempotencyFramework.Core
{
    /// <summary>
    /// Generates and validates idempotency keys.
    /// </summary>
    public static class IdempotencyKeyGenerator
    {
        /// <summary>
        /// Generates a new GUID-based idempotency key.
        /// Recommended for client-generated keys.
        /// </summary>
        public static string Generate()
        {
            return Guid.NewGuid().ToString();
        }

        /// <summary>
        /// Generates a deterministic key from request data.
        /// Useful when client doesn't provide a key.
        /// </summary>
        public static string GenerateFromContent(string method, string path, string body)
        {
            var content = $"{method}|{path}|{body}";
            using var sha256 = SHA256.Create();
            var hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(content));
            return Convert.ToBase64String(hash);
        }

        /// <summary>
        /// Validates if a key is in the correct format.
        /// </summary>
        public static bool IsValid(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
                return false;

            // Check if it's a valid GUID or base64 string
            return Guid.TryParse(key, out _) || IsBase64String(key);
        }

        private static bool IsBase64String(string s)
        {
            if (string.IsNullOrWhiteSpace(s))
                return false;

            try
            {
                Convert.FromBase64String(s);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
