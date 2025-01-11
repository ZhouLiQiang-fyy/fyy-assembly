using static FyyAssembly.JsonExt.DateTimeJsonConverterExtension;

namespace UnitTest.JsonTest
{
    /// <summary>
    /// DateTimeJsonConverterExtension类的单元测试
    /// </summary>
    [TestClass]
    public class DateTimeJsonConverterExtensionTest
    {
        [TestMethod]
        public void DateTimeNullConverterTest()
        {
            DateTimeNullConverter dateTimeNullConverter1 = new DateTimeNullConverter();
            DateTimeNullConverter dateTimeNullConverter2 = new DateTimeNullConverter("yyyy/MM/dd HH:mm:ss");
        }

        [TestMethod]
        public void DateTimeConverterTest()
        {
            DateTimeConverter dateTimeConverter1 = new DateTimeConverter();
            DateTimeConverter dateTimeConverter2 = new DateTimeConverter("yyyy/MM/dd HH:mm:ss");
        }
    }
}
