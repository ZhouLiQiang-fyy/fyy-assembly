using static FyyAssembly.JsonExt.JsonConverterExtension;

namespace UnitTest.JsonTest
{
    /// <summary>
    /// JsonConverterExtension类的单元测试
    /// </summary>
    [TestClass]
    public class JsonConverterExtensionTest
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
