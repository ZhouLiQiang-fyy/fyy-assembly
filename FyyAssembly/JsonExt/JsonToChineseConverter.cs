using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Reflection;

namespace FyyAssembly.JsonExt
{
    /// <summary>
    /// 用Newtonsoft.Json序列化JSON时的扩展，将key、value转为对应的中文名称
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class JsonToChineseConverter<T> : JsonConverter
    {
        /// <summary>
        /// 传入value为list类型的中文名称
        /// </summary>
        private Dictionary<string, List<KeyValue>> KvDic { get; set; } = new Dictionary<string, List<KeyValue>>();
        public JsonToChineseConverter(Dictionary<string, List<KeyValue>> kvDic)
        {
            KvDic = kvDic;
        }

        /// <summary>
        /// 校验能够转化的类型
        /// </summary>
        /// <param name="objectType"></param>
        /// <returns></returns>
        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(T);
        }

        /// <summary>
        /// 读取JSON，不实现
        /// </summary>
        /// <param name="reader"></param>
        /// <param name="objectType"></param>
        /// <param name="existingValue"></param>
        /// <param name="serializer"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            throw new NotImplementedException("Deserialize is not implemented.");
        }

        /// <summary>
        /// 写入JSON
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="value"></param>
        /// <param name="serializer"></param>
        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            JObject jsonObject = new JObject();
            PropertyInfo[] properties = value.GetType().GetProperties();

            foreach (PropertyInfo property in properties)
            {
                //value为null、空的字符串、DateTime.MinValue、DateTime.MaxValue时，则忽略
                object fieldValue = property.GetValue(value);
                if (fieldValue == null || string.IsNullOrWhiteSpace(fieldValue.ToString()) || (property.PropertyType == typeof(DateTime) && (Convert.ToDateTime(fieldValue) == DateTime.MinValue || Convert.ToDateTime(fieldValue) == DateTime.MaxValue)))
                {
                    continue;
                }

                //key默认字段名，有Name注解时则取中文名
                string fieldName = property.Name;

                //取Name注解
                NameAttribute nameAttribute = property.GetCustomAttribute<NameAttribute>();
                if (nameAttribute != null)
                {
                    fieldName = nameAttribute.FieldName;
                }

                //需校验字典中key是否存在，不然会报错
                bool keyExist = KvDic.ContainsKey(property.Name);

                //字段为List<int>类型时，将int转为对应的对应的中文
                if (property.PropertyType == typeof(List<int>) && keyExist)
                {
                    var kv = KvDic[property.Name];
                    if (kv != null && kv.Count > 0)
                    {
                        var fv = fieldValue as List<int>;
                        fieldValue = kv.Where(d => fv.Contains(d.Key)).Select(d => d.Value).ToList();
                    }
                }
                else if (property.PropertyType == typeof(int) && nameAttribute != null && nameAttribute.IsEnum == true && keyExist)
                {
                    var kv = KvDic[property.Name];
                    if (kv != null && kv.Count > 0)
                    {
                        var fv = fieldValue as int?;
                        fieldValue = (kv.FirstOrDefault(d => d.Key == fv.Value)?.Value) ?? fieldValue;
                    }
                }
                else if (property.PropertyType == typeof(bool))
                {
                    if (Convert.ToBoolean(fieldValue) == true)
                    {
                        fieldValue = "是";
                    }
                    else
                    {
                        fieldValue = "否";
                    }
                }

                jsonObject[fieldName] = JToken.FromObject(fieldValue, serializer);
            }

            jsonObject.WriteTo(writer);
        }
    }
}
