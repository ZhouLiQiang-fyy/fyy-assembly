using FyyAssembly.DataConverterExt;
using System.ComponentModel;
using System.Reflection;

namespace FyyAssembly.EnumExt
{
    /// <summary>
    /// 枚举操作扩展类
    /// </summary>
    public static class EnumExtension
    {
        #region 获取枚举的描述
        /// <summary>
        /// 根据Enum枚举成员获取Description描述
        /// </summary>
        /// <param name="value">枚举对象</param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        public static string GetDescription(this Enum value)
        {
            if (value == null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            FieldInfo fi = value.GetType().GetField(value.ToString());

            DescriptionAttribute[] attributes = (DescriptionAttribute[])fi.GetCustomAttributes(typeof(DescriptionAttribute), false);

            if (attributes != null && attributes.Length > 0)
            {
                return attributes[0].Description;
            }
            else
            {
                return value.ToString();
            }
        }

        /// <summary>
        /// 根据数值获取枚举的描述
        /// </summary>
        /// <typeparam name="T">Enum类</typeparam>
        /// <param name="eValue">枚举的数值</param>
        /// <returns></returns>
        public static string GetDescription<T>(this int eValue)
        {
            var tEnum = Enum.Parse(typeof(T), eValue.ParseToString()) as Enum;
            var description = tEnum.GetDescription();
            return description;
        }
        #endregion

        #region Enum转成Dictionary类型
        /// <summary>
        /// 枚举成员转成dictionary类型
        /// </summary>
        /// <param name="enumType"></param>
        /// <param name="valueIsDesc">Value是否为描述：true-是（成员描述）；false-否（成员名称）</param>
        /// <returns></returns>
        public static Dictionary<int, string> EnumToDictionary(this Type enumType, bool valueIsDesc = true)
        {
            Dictionary<int, string> dictionary = new Dictionary<int, string>();
            Type typeDescription = typeof(DescriptionAttribute);
            FieldInfo[] fields = enumType.GetFields();
            int sValue = 0;
            string sText = string.Empty;

            foreach (FieldInfo field in fields)
            {
                if (field.FieldType.IsEnum)
                {
                    sValue = (int)enumType.InvokeMember(field.Name, BindingFlags.GetField, null, null, null);

                    sText = field.Name;
                    if (valueIsDesc)
                    {
                        object[] arr = field.GetCustomAttributes(typeDescription, true);
                        if (arr.Length > 0)
                        {
                            DescriptionAttribute da = (DescriptionAttribute)arr[0];
                            sText = da.Description;
                        }
                    }
                    
                    dictionary.Add(sValue, sText);
                }
            }
            return dictionary;
        }
        #endregion
    }
}
