using System;
using System.Collections.Concurrent;
using System.Threading.Tasks;
using IdempotencyFramework.Core;

namespace IdempotencyFramework.Storage
{
    /// <summary>
    /// In-memory implementation of idempotency storage.
    /// Suitable for single-instance applications or development.
    /// For production multi-instance deployments, use Redis or SQL Server.
    /// </summary>
    public class InMemoryIdempotencyStorage : IIdempotencyStorage
    {
        private readonly ConcurrentDictionary<string, IdempotencyResult> _cache;

        public InMemoryIdempotencyStorage()
        {
            _cache = new ConcurrentDictionary<string, IdempotencyResult>();
        }

        public Task<IdempotencyResult> GetAsync(string key)
        {
            _cache.TryGetValue(key, out var result);
            return Task.FromResult(result);
        }

        public Task SetAsync(string key, IdempotencyResult result, TimeSpan expiration)
        {
            result.CreatedAt = DateTime.UtcNow;
            _cache[key] = result;

            // Schedule cleanup (in production, use a background service)
            _ = Task.Delay(expiration).ContinueWith(_ => _cache.TryRemove(key, out _));

            return Task.CompletedTask;
        }

        public Task<bool> ExistsAsync(string key)
        {
            return Task.FromResult(_cache.ContainsKey(key));
        }

        public Task RemoveAsync(string key)
        {
            _cache.TryRemove(key, out _);
            return Task.CompletedTask;
        }

        public int Count => _cache.Count;

        public void Clear()
        {
            _cache.Clear();
        }
    }
}
