using Microsoft.Extensions.Caching.Memory;
using System.Collections;
using System.Reflection;

namespace FyyAssembly.CacheExt
{
    /// <summary>
    /// MemoryCache操作类
    /// </summary>
    public static class MemoryCacheExtension
    {
        private static MemoryCache Cache { get; set; }
        static MemoryCacheExtension()
        {
            Cache = new MemoryCache(new MemoryCacheOptions
            {
                //SizeLimit = 1024
            });
        }

        /// <summary>
        /// 获取缓存
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key"></param>
        /// <returns></returns>
        public static T GetCache<T>(string key) where T : class
        {
            if (key == null)
                throw new ArgumentNullException(nameof(key));

            return Cache.Get<T>(key);
        }

        /// <summary>
        /// 获取缓存
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public static object GetCache(string key)
        {
            return Cache.Get<object>(key);
        }

        /// <summary>
        /// 设置缓存，永久缓存
        /// </summary>
        /// <param name="key">key</param>
        /// <param name="value">值</param>
        public static object SetCache(string key, object value)
        {
            return Cache.Set(key, value);
        }

        /// <summary>
        /// 设置缓存
        /// </summary>
        /// <param name="key">key</param>
        /// <param name="value">值</param>
        /// <param name="absoluteExpiration">过期时间</param>
        public static object SetCache(string key, object value, DateTime absoluteExpiration)
        {
            return Cache.Set(key, value, absoluteExpiration);
        }

        /// <summary>
        /// 设置缓存(秒)
        /// </summary>
        /// <param name="key">key</param>
        /// <param name="value">值</param>
        /// <param name="timeout">过期时间（秒）</param>
        public static void SetCacheWithSecond(string key, object value, long timeout)
        {
            Cache.Set(key, value, DateTime.Now.AddSeconds(timeout));
        }

        /// <summary>
        /// 设置缓存(分)
        /// </summary>
        /// <param name="key">key</param>
        /// <param name="value">值</param>
        /// <param name="timeout">过期时间（分钟）</param>
        public static object SetCacheWithMinute(string key, object value, long timeout)
        {
            return Cache.Set(key, value, DateTime.Now.AddMinutes(timeout));
        }

        /// <summary>
        /// 删除缓存
        /// </summary>
        /// <param name="key">key</param>
        public static void Remove(string key)
        {
            Cache.Remove(key);
        }

        /// <summary>
        /// 验证缓存项是否存在
        /// </summary>
        /// <param name="key">缓存Key</param>
        /// <returns></returns>
        public static bool Exists(string key)
        {
            if (key == null)
                throw new ArgumentNullException(nameof(key));

            return Cache.TryGetValue(key, out _);
        }

        /// <summary>
        /// 获取所有缓存键
        /// </summary>
        /// <returns></returns>
        public static List<string> GetCacheKeys()
        {
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;

            //.net7需要这样写 
            var coherentState = Cache.GetType().GetField("_coherentState", flags).GetValue(Cache);
            var entries = coherentState.GetType().GetField("_entries", flags).GetValue(coherentState);

            var keys = new List<string>();
            if (entries is not IDictionary cacheItems) return keys;
            foreach (DictionaryEntry cacheItem in cacheItems)
            {
                keys.Add(cacheItem.Key.ToString());
            }
            return keys;
        }
    }
}
