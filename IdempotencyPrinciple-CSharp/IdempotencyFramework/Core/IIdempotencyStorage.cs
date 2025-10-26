using System;
using System.Threading.Tasks;

namespace IdempotencyFramework.Core
{
    /// <summary>
    /// Abstraction for idempotency storage mechanisms.
    /// Implementations can use in-memory cache, Redis, SQL Server, etc.
    /// </summary>
    public interface IIdempotencyStorage
    {
        /// <summary>
        /// Tries to get a cached response for the given idempotency key.
        /// </summary>
        Task<IdempotencyResult> GetAsync(string key);

        /// <summary>
        /// Stores a response for the given idempotency key with expiration.
        /// </summary>
        Task SetAsync(string key, IdempotencyResult result, TimeSpan expiration);

        /// <summary>
        /// Checks if a key exists without retrieving the value.
        /// </summary>
        Task<bool> ExistsAsync(string key);

        /// <summary>
        /// Removes an entry (useful for testing or manual cleanup).
        /// </summary>
        Task RemoveAsync(string key);
    }

    /// <summary>
    /// Represents a cached idempotent response.
    /// </summary>
    public class IdempotencyResult
    {
        public int StatusCode { get; set; }
        public string ContentType { get; set; }
        public byte[] ResponseBody { get; set; }
        public DateTime CreatedAt { get; set; }
        public string RequestHash { get; set; }

        public bool IsExpired(TimeSpan expiration)
        {
            return DateTime.UtcNow - CreatedAt > expiration;
        }
    }
}
