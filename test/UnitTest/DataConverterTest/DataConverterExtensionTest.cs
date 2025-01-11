using FyyAssembly.DataConverterExt;

namespace UnitTest.DataConverterTest
{
    [TestClass]
    public class DataConverterExtensionTest
    {
        [TestMethod]
        public void ParseToShortTest1()
        {
            string str = "1";
            short v = str.ParseToShort();
        }

        [TestMethod]
        public void ParseToShortTest2()
        {
            string str = "2";
            short? v = str.ParseToShort(0);

            object obj = "abc";
            short? v2 = obj.ParseToShort(null);
        }

        [TestMethod]
        public void ParseToIntTest1()
        {
            string str = "1";
            int v = str.ParseToInt();
        }

        [TestMethod]
        public void ParseToIntTest2()
        {
            string str = "2";
            int? v = str.ParseToInt(0);

            object obj = "abc";
            int? v2 = obj.ParseToInt(null);
        }

        [TestMethod]
        public void ParseToLongTest1()
        {
            string str = "1";
            long v = str.ParseToLong();
        }

        [TestMethod]
        public void ParseToLongTest2()
        {
            string str = "2";
            long? v = str.ParseToLong(0);

            object obj = "abc";
            long? v2 = obj.ParseToLong(null);
        }

        [TestMethod]
        public void ParseToFloatTest1()
        {
            string str = "1.1";
            float v = str.ParseToFloat();
        }

        [TestMethod]
        public void ParseToFloatTest2()
        {
            string str = "2.2";
            float? v = str.ParseToFloat(0);

            object obj = "abc";
            float? v2 = obj.ParseToFloat(null);
        }

        [TestMethod]
        public void ParseToDoubleTest1()
        {
            string str = "1.1";
            double v = str.ParseToDouble();
        }

        [TestMethod]
        public void ParseToDoubleTest2()
        {
            string str = "2.2";
            double? v = str.ParseToDouble(0);

            object obj = "abc";
            double? v2 = obj.ParseToDouble(null);
        }

        [TestMethod]
        public void ParseToDecimalTest1()
        {
            string str = "1.11";
            decimal v = str.ParseToDecimal();
        }

        [TestMethod]
        public void ParseToDecimalTest2()
        {
            string str = "2.22";
            decimal? v = str.ParseToDecimal(0);

            object obj = "abc";
            decimal? v2 = obj.ParseToDecimal(null);
        }

        [TestMethod]
        public void ParseToBoolTest1()
        {
            string str = "false";
            bool v = str.ParseToBool();
        }

        [TestMethod]
        public void ParseToBoolTest2()
        {
            string str = "true";
            bool? v = str.ParseToBool(false);

            object obj = "abc";
            bool? v2 = obj.ParseToBool(null);
        }

        [TestMethod]
        public void ParseToStringTest1()
        {
            object obj = null;
            string v = obj.ParseToString();

            object obj2 = "obj2";
            string v2 = obj2.ParseToString();
        }

        [TestMethod]
        public void ParseToStringsTest1()
        {
            List<int> ints = null;
            string v = ints.ParseToStrings<int>();

            List<int> ints2 = new List<int>() { 1,2,3,4,5 };
            string v2 = ints2.ParseToStrings<int>();
        }

        [TestMethod]
        public void ParseToDateTimeTest1()
        {
            string str = "2024-01-11 11:17:01";
            DateTime d = str.ParseToDateTime();
        }

        [TestMethod]
        public void ParseToDateTimeTest2()
        {
            string str = "2024-01-11 11:18:02";
            DateTime? d = str.ParseToDateTime(null);

            string str2 = "qwerdf";
            DateTime? d2 = str2.ParseToDateTime(null);
        }

        [TestMethod]
        public void ParseToGuidTest1()
        {
            string str = Guid.NewGuid().ToString();

            Guid guid = str.ParseToGuid();
        }

        [TestMethod]
        public void CastSuperTest1()
        {
            List<int> ints = new List<int>() { 1, 2, 3, 4, 5 };

            List<decimal> decimals = ints.CastSuper<decimal>().ToList();
        }
    }
}
