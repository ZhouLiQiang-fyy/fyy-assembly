using Aliyun.OSS;

namespace FyyAssembly.FileExt
{
    /// <summary>
    /// OSS文件帮助类
    /// </summary>
    public class FileToOSS
    {
        private OssSettings ossSettings = new OssSettings();
        private static OssClient ossClient = null;

        public FileToOSS(OssSettings ossSettings)
        {
            this.ossSettings = ossSettings;

            GetOssClient();
        }

        public FileToOSS(string EndPoint, string AccessKey_ID, string Access_Key_Secret, string BucketUrl, string BucketName, string DirName)
        {
            ossSettings.EndPoint = EndPoint;
            ossSettings.AccessKey_ID = AccessKey_ID;
            ossSettings.Access_Key_Secret = Access_Key_Secret;
            ossSettings.BucketUrl = BucketUrl;
            ossSettings.BucketName = BucketName;
            ossSettings.DirName = DirName;

            GetOssClient();
        }

        /// <summary>
        /// 获取OSS客户端对象
        /// </summary>
        /// <returns></returns>
        private void GetOssClient()
        {
            if (ossSettings == null || string.IsNullOrWhiteSpace(ossSettings.EndPoint) || string.IsNullOrWhiteSpace(ossSettings.AccessKey_ID) || string.IsNullOrWhiteSpace(ossSettings.Access_Key_Secret) || string.IsNullOrWhiteSpace(ossSettings.BucketUrl) || string.IsNullOrWhiteSpace(ossSettings.BucketName) || string.IsNullOrWhiteSpace(ossSettings.DirName))
            {
                throw new Exception("传入的OSS配置【对象或字段】存在空值，无法创建OSS客户端对象，请检查！");
            }

            if (ossClient == null)
            {
                ossClient = new OssClient(ossSettings.EndPoint, ossSettings.AccessKey_ID, ossSettings.Access_Key_Secret);
            }
        }

        /// <summary>
        /// 单个文件，上传文件流到OSS服务器
        /// </summary>
        /// <param name="stream">文件流</param>
        /// <param name="oldFileName">旧文件名</param>
        /// <param name="isCover">是否覆盖文件：true-是；false-否</param>
        /// <param name="isCompletePath">是否返回完整路径：true-是（返回带http或https的地址）；false-否（返回ObjectName）</param>
        /// <param name="ext">新的文件名后缀</param>
        public async Task<(string, string)> UploadFileStreamToOSS(Stream stream, string ext = "", bool isCover = false, string oldFileName = "", bool isCompletePath = true)
        {
            //扩展：可增加文件流大小校验
            if (stream == null)
            {
                throw new ArgumentNullException("上传的文件流为空！");
            }
            if (isCover && string.IsNullOrWhiteSpace(oldFileName))
            {
                throw new ArgumentNullException("启用文件覆盖，但是上传的旧文件名为空！");
            }

            //扩展：可增加文件名后缀校验、过滤
            ext = string.IsNullOrWhiteSpace(ext) ? Path.GetExtension(oldFileName) : ext;
            if (string.IsNullOrWhiteSpace(ext))
            {
                throw new ArgumentNullException("文件名后缀为空！");
            }
            if (ext.StartsWith(".") == false || ext.Length <= 1)
            {
                throw new Exception("文件名后缀格式错误，必须已'.'开头！");
            }

            string objectName = string.Empty;
            if (isCover == true)
            {
                objectName = Path.Combine(ossSettings.DirName, Path.GetFileNameWithoutExtension(oldFileName) + ext);
            }
            else
            {
                //不覆盖时，生成guid文件名
                objectName = Path.Combine(ossSettings.DirName, Guid.NewGuid().ToString("N") + ext);
            }

            using (var ms = new MemoryStream())
            {
                await stream.CopyToAsync(ms);
                ms.Position = 0;

                ossClient.PutObject(ossSettings.BucketName, objectName, ms);
            }

            string path = string.Empty;
            if (isCompletePath)
            {
                path = Path.Combine(ossSettings.BucketUrl, objectName);
            }
            else
            {
                path = objectName;
            }

            return (path, objectName);
        }

        /// <summary>
        /// 判断OSS中文件是否存在
        /// </summary>
        /// <param name="objectName">文件相对路径，由文件夹拼文件名组成</param>
        /// <returns></returns>
        public bool DoesObjectExist(string objectName)
        {
            if (string.IsNullOrEmpty(objectName))
            {
                throw new ArgumentNullException("传入的文件相对路径为空！");
            }

            return ossClient.DoesObjectExist(ossSettings.BucketName, objectName);
        }

        /// <summary>
        /// 删除OSS中的单个文件
        /// </summary>
        /// <param name="objectName"></param>
        /// <returns></returns>
        public bool DeleteObject(string objectName)
        {
            if (string.IsNullOrEmpty(objectName))
            {
                throw new ArgumentNullException("传入的文件相对路径为空！");
            }

            var res = ossClient.DeleteObject(ossSettings.BucketName, objectName);

            return (res.HttpStatusCode == System.Net.HttpStatusCode.NoContent || res.HttpStatusCode == System.Net.HttpStatusCode.OK);
        }

        /// <summary>
        /// 批量删除OSS中的多个文件
        /// </summary>
        /// <param name="objectNames"></param>
        /// <returns></returns>
        public bool DeleteObjects(List<string> objectNames)
        {
            if (objectNames == null || objectNames.Count() <= 0)
            {
                throw new ArgumentNullException("传入的文件相对路径集合为空！");
            }

            // 设置为详细模式，返回所有删除的文件列表。
            var quietMode = false;
            var request = new DeleteObjectsRequest(ossSettings.BucketName, objectNames, quietMode);
            // 删除多个文件。
            var result = ossClient.DeleteObjects(request);

            return (result.HttpStatusCode == System.Net.HttpStatusCode.NoContent || result.HttpStatusCode == System.Net.HttpStatusCode.OK);
        }

        /// <summary>
        /// 获取文件流
        /// </summary>
        /// <param name="objectName"></param>
        /// <returns></returns>
        public Stream GetObjectStream(string objectName)
        {
            if (string.IsNullOrWhiteSpace(objectName))
            {
                throw new ArgumentNullException("传入的文件相对路径为空！");
            }

            var obj = ossClient.GetObject(ossSettings.BucketName, objectName);

            return obj.Content;
        }
    }
}
