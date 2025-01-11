using System.Text.Json.Serialization;
using System.Text.Json;
using FyyAssembly.DataConverterExt;

namespace FyyAssembly.JsonExt
{
    /// <summary>
    /// JsonConverter中DataTime转换扩展
    /// 在MVC中的用法：builder.Services.AddMvc.AddJsonOptions((options => { options.JsonSerializerOptions.Converters.Add(new DateTimeJsonConverterExtension.DateTimeNullConverter()); })
    /// DateTime默认转为"yyyy-MM-dd HH:mm:ss"格式
    /// </summary>
    public class DateTimeJsonConverterExtension
    {
        /// <summary>
        /// 处理DateTime?的情况
        /// </summary>
        public class DateTimeNullConverter : JsonConverter<DateTime?>
        {
            private string dateTimeFormat = "yyyy-MM-dd HH:mm:ss";
            public DateTimeNullConverter() { }
            public DateTimeNullConverter(string dateTimeFormat)
            {
                this.dateTimeFormat = dateTimeFormat;
            }

            public override DateTime? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
                => string.IsNullOrEmpty(reader.GetString()) ? default : DateTimeExtension.ParseDateTime(reader.GetString());

            public override void Write(Utf8JsonWriter writer, DateTime? value, JsonSerializerOptions options)
                => writer.WriteStringValue(value?.ToString(dateTimeFormat));
        }

        /// <summary>
        /// 处理DateTime的情况
        /// </summary>
        public class DateTimeConverter : JsonConverter<DateTime>
        {
            private string dateTimeFormat = "yyyy-MM-dd HH:mm:ss";
            public DateTimeConverter() { }
            public DateTimeConverter(string dateTimeFormat)
            {
                this.dateTimeFormat = dateTimeFormat;
            }

            public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
            {
                var dateTime = DateTimeExtension.ParseDateTime(reader.GetString());
                return dateTime == null ? DateTime.MinValue : dateTime.Value;
            }

            public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
                => writer.WriteStringValue(value.ToString(dateTimeFormat));
        }
    }
}
