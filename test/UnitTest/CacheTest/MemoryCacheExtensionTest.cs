using FyyAssembly.CacheExt;

namespace UnitTest.CacheTest
{
    /// <summary>
    /// MemoryCacheExtension类的单元测试
    /// </summary>
    [TestClass]
    public sealed class MemoryCacheExtensionTest
    {
        [TestMethod]
        public void GetCacheTest_1()
        {
            MemoryCacheExtension.SetCache("key1", true);

            bool key1 = MemoryCacheExtension.GetCache<bool>("key1");
        }

        [TestMethod]
        public void GetCacheTest_2()
        {
            MemoryCacheExtension.SetCache("key2", true);

            var key2 = MemoryCacheExtension.GetCache("key2");
        }

        [TestMethod]
        public void SetCacheTest_1()
        {
            MemoryCacheExtension.SetCache("key3", true);

            bool key3 = MemoryCacheExtension.GetCache<bool>("key3");
        }

        [TestMethod]
        public void SetCacheTest_2()
        {
            MemoryCacheExtension.SetCache("key4", true, DateTime.Now.AddMinutes(1));

            bool key4 = MemoryCacheExtension.GetCache<bool>("key4");
        }

        [TestMethod]
        public void SetCacheWithSecondTest()
        {
            MemoryCacheExtension.SetCacheWithSecond("key5", 5, 10);

            int key5 = MemoryCacheExtension.GetCache<int>("key5");
        }

        [TestMethod]
        public void SetCacheWithMinuteTest()
        {
            MemoryCacheExtension.SetCacheWithMinute("key6", 6, 2);

            int key6 = MemoryCacheExtension.GetCache<int>("key6");
        }

        [TestMethod]
        public void RemoveCacheTest()
        {
            MemoryCacheExtension.SetCache("key7", 7);

            MemoryCacheExtension.RemoveCache("key7");
        }

        [TestMethod]
        public void ExistCacheTest()
        {
            MemoryCacheExtension.SetCache("key8", 8);

            bool exist = MemoryCacheExtension.ExistCache("key8");
        }

        [TestMethod]
        public void GetCacheKeysTest()
        {
            MemoryCacheExtension.SetCache("key9", 9);

            List<string> keyList = MemoryCacheExtension.GetCacheKeys();
        }
    }
}
