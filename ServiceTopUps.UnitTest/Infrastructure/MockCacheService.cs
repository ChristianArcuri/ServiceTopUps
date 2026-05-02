using Intermex.Online.Common.Services.Definitions.Contracts;
using ServiceTopUps.Core.Application.Extensions;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceTopUps.UnitTest.Infrastructure
{
    public class MockCacheService : ICacheService
    {
        public ConcurrentDictionary<string, object> cache;
        public MockCacheService()
        {
            cache = new ConcurrentDictionary<string, object>();
        }

        public MockCacheService(ConcurrentDictionary<string, object> cache)
        {
            if (cache != null)
                this.cache = cache;
            else
                this.cache = new ConcurrentDictionary<string, object>();
        }

        public string FormatKey<T>(object instanceId)
        {
            return $"{FormatKey<T>()}-{instanceId.ToString()}";
        }

        public string FormatKey<T>()
        {
            return typeof(T).GetFriendlyName();
        }

        public async Task<T> Get<T>(object instanceId, Func<Task<T>> func)
        {
            return await Get(FormatKey<T>(instanceId), func);
        }

        private async Task<T> Get<T>(string key, Func<Task<T>> func)
        {
            object result;
            if (!cache.TryGetValue(key, out result))
            {
                T data = await func();
                Set<T>(data, key);
                result = data;
            }
            return (T)result;
        }

        public Task<T> Get<T>(object instanceId)
        {
            return GetByKey<T>(FormatKey<T>(instanceId));
        }

        private Task<T> GetByKey<T>(string key)
        {
            object result = null;
            var found = cache.TryGetValue(key, out result);
            return Task.FromResult(found ? (T)result : default);
        }

        public async Task<T> Get<T>(Func<Task<T>> func)
        {
            return await Get(FormatKey<T>(), func);
        }

        public Task<T> Get<T>()
        {
            return GetByKey<T>(FormatKey<T>());
        }

        public Task<bool> Remove<T>()
        {
            return Remove(FormatKey<T>());
        }

        private Task<bool> Remove(string key)
        {
            object value;
            if (cache.ContainsKey(key))
                cache.Remove(key, out value);
            return Task.FromResult(true);
        }

        public Task<bool> Remove<T>(object instanceId)
        {
            return Remove(FormatKey<T>(instanceId));
        }

        public Task RemoveAllOfType<T>()
        {
            var key = FormatKey<T>();
            var keys = cache.Keys.Where(k => k.Contains(key));
            if (keys.Any())
            {
                object value;
                foreach (var k in keys)
                    cache.Remove(k, out value);
            }
            return Task.FromResult(0);
        }

        public Task RemoveAllOfTypeKeyContantains<T>(string startsWith)
        {
            var key = FormatKey<T>();
            var starts = startsWith.Contains("*") ? startsWith.Split("*")[0] : startsWith;
            var keys = cache.Keys.Where(k => k.Contains(key) && k.Contains(starts));
            if (keys.Any())
            {
                object value;
                foreach (var k in keys)
                    cache.Remove(k, out value);
            }
            return Task.FromResult(0);
        }

        public Task Set<T>(T value, DateTime? expiresOn = null)
        {
            Set(value, FormatKey<T>());
            return Task.FromResult(0);
        }

        private void Set<T>(T value, string key, DateTime? expiresOn = null)
        {
            if (cache.ContainsKey(key))
                cache[key] = value;
            else
                cache.TryAdd(key, value);
        }

        public Task Set<T>(object instanceId, T value, DateTime? expiresOn = null)
        {
            Set(value, FormatKey<T>(instanceId));
            return Task.FromResult(0);
        }
    }
}
