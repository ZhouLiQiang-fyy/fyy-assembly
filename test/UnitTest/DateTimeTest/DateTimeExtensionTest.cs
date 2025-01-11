using FyyAssembly.DataConverterExt;

namespace UnitTest.DateTimeTest
{
    /// <summary>
    /// DateTimeExtension类的单元测试
    /// </summary>
    [TestClass]
    public class DateTimeExtensionTest
    {
        [TestMethod]
        public void ParseDateTimeTest()
        {
            DateTime? dateTime = DateTimeExtension.ParseDateTime("2024-01-11 09:40:00");
        }
    }
}
