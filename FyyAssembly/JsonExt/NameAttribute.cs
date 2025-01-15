namespace FyyAssembly.JsonExt
{
    /// <summary>
    /// 属性中文名称的特性
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public class NameAttribute : Attribute
    {
        public string FieldName { get; }
        public bool IsEnum { get; }

        public NameAttribute(string fieldName)
        {
            FieldName = fieldName;
        }

        public NameAttribute(string fieldName, bool isEnum)
        {
            FieldName = fieldName;
            IsEnum = isEnum;
        }
    }
}
