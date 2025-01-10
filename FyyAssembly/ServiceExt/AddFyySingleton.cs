using FyyAssembly.AppSettingExt;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FyyAssembly.ServiceExt
{
    /// <summary>
    /// 注册单例
    /// </summary>
    public static class AddFyySingleton
    {
        /// <summary>
        /// 注册ConfigurationExtension单例
        /// </summary>
        /// <param name="services"></param>
        /// <param name="configuration"></param>
        public static void AddConfigurationExtensionSingleton(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddSingleton(new ConfigurationExtension(configuration));
        }
    }
}
