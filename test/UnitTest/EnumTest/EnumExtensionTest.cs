using FyyAssembly.EnumExt;
using FyyAssembly.HttpExt;

namespace UnitTest.EnumTest
{
    /// <summary>
    /// EnumExtension类的单元测试
    /// </summary>
    [TestClass]
    public class EnumExtensionTest
    {
        [TestMethod]
        public void GetDescriptionTest1()
        {
            string desc = ResultCode.SUCCESS.GetDescription();
        }

        [TestMethod]
        public void GetDescriptionTest2()
        {
            string desc = 200.GetDescription<ResultCode>();
        }

        [TestMethod]
        public void EnumToDictionaryTest()
        {
            Dictionary<int, string> descDic = typeof(ResultCode).EnumToDictionary();
            Dictionary<int, string> nameDic = typeof(ResultCode).EnumToDictionary(false);
        }
    }
}
