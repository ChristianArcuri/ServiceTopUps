using Intermex.Online.Common.Services.Definitions.Contracts;
using ServiceTopUps.Core.Application.Common;
using ServiceTopUps.Core.Application.Extensions;
using Newtonsoft.Json;
using StackExchange.Redis;

namespace ServiceTopUps.Infrastructure
{
    public class RedisDatabaseInfo
    {
        public int ContentDataBase;
        public RedisDatabaseInfo(int database)
        {
            ContentDataBase = database;
        }
    }

    public class RedisCacheService : ICacheService
    {
        IConnectionMultiplexer connectionMultiplexer;
        IDatabaseAsync cacheDataBaseService;
        RedisDatabaseInfo dataBase;

        public RedisCacheService(IConnectionMultiplexer connectionMultiplexer, RedisDatabaseInfo dataBase)
        {
            this.connectionMultiplexer = connectionMultiplexer;
            cacheDataBaseService = connectionMultiplexer.GetDatabase();
            this.dataBase = dataBase;
        }

        public string FormatKey<T>(object instanceId)
        {
            return $"{FormatKey<T>()}-{instanceId.ToString()}";
        }

        public string FormatKey<T>()
        {
            return typeof(T).GetFriendlyName();
        }

        #region Get Methods

        public async Task<T> Get<T>(object instanceId, Func<Task<T>> func)
        {
            return await Get(FormatKey<T>(instanceId), func);
        }

        public async Task<T> Get<T>(object instanceId)
        {
            return await Get<T>(FormatKey<T>(instanceId));
        }

        public async Task<T> Get<T>(Func<Task<T>> func)
        {
            return await Get<T>(FormatKey<T>(), func);
        }

        public async Task<T> Get<T>()
        {
            return await Get<T>(FormatKey<T>());
        }

        private async Task<T> Get<T>(string key, Func<Task<T>> func = null)
        {
            T item = default(T);
            if (await cacheDataBaseService.KeyExistsAsync(key))
                return JsonConvert.DeserializeObject<T>(await cacheDataBaseService.StringGetAsync(key));
            else if (func != null)
            {
                item = await func();
                if (!object.Equals(item, default(T)))
                    await Set<T>(item, key);
            }
            return item;
        }

        #endregion

        #region Set Methods

        public async Task Set<T>(T value, DateTime? expiresOn = null)
        {
            await Set(value, FormatKey<T>(), expiresOn);
        }

        public async Task Set<T>(object instanceId, T value, DateTime? expiresOn = null)
        {
            await Set(value, FormatKey<T>(instanceId), expiresOn);
        }

        private async Task Set<T>(T value, string key, DateTime? expiresOn = null)
        {
            TimeSpan? expire = null;
            if (expiresOn.HasValue)
                expire = expiresOn.Value.Subtract(DateTime.UtcNow);
            else
                expire = DateTime.UtcNow.AddMinutes(AppConstants.CacheExpirationIn24Hours).Subtract(DateTime.UtcNow);
            var json = SerializeToJson(value);
            await cacheDataBaseService.StringSetAsync(key, json, expire);
        }

        private String SerializeToJson(object value)
        {
            var settings = new JsonSerializerSettings();
            settings.DefaultValueHandling = DefaultValueHandling.Ignore;
            settings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
            return JsonConvert.SerializeObject(value, settings);
        }

        #endregion

        #region Remove Methods

        public async Task<bool> Remove<T>()
        {
            return await RemoveKey<T>(FormatKey<T>());
        }

        public async Task<bool> Remove<T>(object instanceId)
        {
            return await RemoveKey<T>(FormatKey<T>(instanceId));
        }

        private async Task<bool> RemoveKey<T>(string key)
        {
            bool removed = false;
            if (await cacheDataBaseService.KeyExistsAsync(key))
            {
                await cacheDataBaseService.KeyDeleteAsync(key);
                removed = true;
            }
            return removed;
        }

        public async Task RemoveAllOfType<T>()
        {
            var keyPattern = $"*{FormatKey<T>()}*";
            var keys = GetKeys(keyPattern);
            if (keys != null && keys.Any())
                await cacheDataBaseService.KeyDeleteAsync(keys.ToArray());
        }

        public async Task RemoveAllOfTypeKeyContantains<T>(string startsWith)
        {
            var partialKey = FormatKey<T>();
            var keyPattern = $"*{partialKey}*-*{startsWith}*";
            var keys = GetKeys(keyPattern);
            if (keys != null && keys.Any())
                await cacheDataBaseService.KeyDeleteAsync(keys.ToArray());
        }

        private IEnumerable<RedisKey> GetKeys(string keyPattern)
        {
            var endpoints = connectionMultiplexer.GetEndPoints();
            var server = connectionMultiplexer.GetServer(endpoints[0]);
            return server.Keys(dataBase.ContentDataBase, pattern: keyPattern);
        }

        #endregion

    }
}
