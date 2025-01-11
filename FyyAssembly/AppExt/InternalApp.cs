using Microsoft.Extensions.Configuration;

namespace FyyAssembly.AppExt
{
    /// <summary>
    /// 内置App的属性
    /// </summary>
    public static class InternalApp
    {
        /// <summary>
        /// 应用服务
        /// </summary>
        public static IServiceProvider ServiceProvider;

        /// <summary>
        /// 全局配置构建器
        /// </summary>
        public static IConfiguration Configuration;
    }
}
