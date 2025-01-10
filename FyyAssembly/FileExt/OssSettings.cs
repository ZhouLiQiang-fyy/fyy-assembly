using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FyyAssembly.FileExt
{
    /// <summary>
    /// OSS的配置
    /// </summary>
    public class OssSettings
    {
        /// <summary>
        /// 端点
        /// </summary>
        public string EndPoint { get; set; }
        /// <summary>
        /// AccessKeyId
        /// </summary>
        public string AccessKey_ID { get; set; }
        /// <summary>
        /// AccessKeySecret
        /// </summary>
        public string Access_Key_Secret { get; set; }
        /// <summary>
        /// BucketUrl
        /// </summary>
        public string BucketUrl { get; set; }
        /// <summary>
        /// BucketName
        /// </summary>
        public string BucketName { get; set; }
        /// <summary>
        /// 文件夹路径
        /// </summary>
        public string DirName { get; set; }
    }
}
