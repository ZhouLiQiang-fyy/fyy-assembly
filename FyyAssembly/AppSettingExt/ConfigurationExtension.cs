using Microsoft.Extensions.Configuration;

namespace FyyAssembly.AppSettingExt
{
    /// <summary>
    /// appsettings.json配置操作类
    /// </summary>
    public class ConfigurationExtension
    {
        private static IConfiguration Configuration { get; set; }

        internal ConfigurationExtension(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        /// <summary>
        /// 获取某个节点路径下的配置
        /// </summary>
        /// <param name="key">节点路径</param>
        /// <returns></returns>
        public static string GetConfig(string key)
        {
            return Configuration[key];
        }

        /// <summary>
        /// 获取配置节点并转换成指定类型
        /// </summary>
        /// <typeparam name="T">节点类型</typeparam>
        /// <param name="key">节点路径</param>
        /// <returns>节点类型实例</returns>
        public static T Get<T>(string key)
        {
            return Configuration.GetSection(key).Get<T>();
        }
    }
}
