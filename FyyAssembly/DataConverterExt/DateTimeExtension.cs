namespace FyyAssembly.DataConverterExt
{
    /// <summary>
    /// DateTime帮助扩展类
    /// </summary>
    public static class DateTimeExtension
    {
        /// <summary>
        /// 解析字符串，能否转为DateTime
        /// </summary>
        /// <param name="dateStr"></param>
        /// <returns></returns>
        public static DateTime? ParseDateTime(string dateStr)
        {
            if (System.Text.RegularExpressions.Regex.IsMatch(dateStr, @"^\d{4}[/-]") && DateTime.TryParse(dateStr, null, System.Globalization.DateTimeStyles.AssumeLocal, out var dateVal))
                return dateVal;
            return null;
        }
    }
}
