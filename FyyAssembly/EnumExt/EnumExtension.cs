using System.ComponentModel;
using System.Reflection;

namespace FyyAssembly.EnumExt
{
    /// <summary>
    /// 枚举操作扩展类
    /// </summary>
    public static class EnumExtension
    {
        /// <summary>
        /// 获取Enum枚举的Description描述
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
    }
}
