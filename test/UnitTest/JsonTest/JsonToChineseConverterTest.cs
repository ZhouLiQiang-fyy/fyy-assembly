using FyyAssembly.JsonExt;
using Newtonsoft.Json;

namespace UnitTest.JsonTest
{
    [TestClass]
    public class JsonToChineseConverterTest
    {
        [TestMethod]
        public void WriteJsonTest1()
        {
            TestModel model = new TestModel()
            {
                Id = 1,
                Name = "张楚岚",
                Sex = 1,
                Arg = 22,
                Teacher = new List<int>() { 1, 2 },
                IsGraduation = true
            };

            Dictionary<string, List<KeyValue>> kvDic = new Dictionary<string, List<KeyValue>>();
            kvDic.Add("Sex", new List<KeyValue>() { new KeyValue(0, "未知"), new KeyValue(1, "男"), new KeyValue(2, "女") });
            kvDic.Add("Teacher", new List<KeyValue>() { new KeyValue(1, "张怀义"), new KeyValue(2, "张之维") });

            string joStr = JsonConvert.SerializeObject(model, new JsonSerializerSettings
            {
                Converters = new List<JsonConverter>() { new JsonToChineseConverter<TestModel>(kvDic) },
            });

            int i = 0;
        }

        private class TestModel()
        {
            [Name("ID")]
            public int Id { get; set; }

            [Name("姓名")]
            public string Name { get; set; }

            [Name("性别", true)]
            public int Sex { get; set; }

            [Name("年龄")]
            public int Arg { get; set; }

            [Name("老师")]
            public List<int> Teacher { get; set; }

            [Name("是否毕业")]
            public bool IsGraduation { get; set; }

            public int? Field1 { get; set; } = null;
            public string Field2 { get; set; } = "  ";
            public DateTime Field3 { get; set; } = DateTime.MinValue;
            public DateTime Field4 { get; set; } = DateTime.MaxValue;
            public bool Field5 { get; set; } = false;
        }
    }
}
