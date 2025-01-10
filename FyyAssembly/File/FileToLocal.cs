using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FyyAssembly.File
{
    public static class FileToLocal
    {
        /// <summary>
        /// 单个文件，上传文件流到本地
        /// </summary>
        /// <param name="stream">文件流</param>
        /// <param name="rootPath">存放的本地根路径</param>
        /// <param name="ext">文件扩展名</param>
        /// <param name="folder">存放在哪个文件夹</param>
        /// <param name="isCover">是否覆盖文件：true-是；false-否</param>
        /// <param name="oldFileName">旧文件名</param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        public static async Task<(string, string)> UploadFileStreamToLocal(Stream stream, string rootPath, string ext = null, string folder = "", bool isCover = false, string oldFileName = "")
        {
            if (stream == null)
            {
                throw new ArgumentNullException("上传的文件流为空！");
            }
            if (string.IsNullOrWhiteSpace(rootPath))
            {
                throw new ArgumentNullException("根路径为空！");
            }
            if (isCover && string.IsNullOrWhiteSpace(oldFileName))
            {
                throw new ArgumentNullException("启用文件覆盖，但是上传的旧文件名为空！");
            }

            //扩展：可增加文件名后缀校验、过滤
            ext = ext ?? Path.GetExtension(oldFileName);
            if (string.IsNullOrWhiteSpace(ext))
            {
                throw new ArgumentNullException("文件名后缀为空！");
            }
            if (ext.StartsWith(".") == false || ext.Length <= 1)
            {
                throw new Exception("文件名后缀格式错误，必须已'.'开头！");
            }

            string fileName = string.Empty;
            if (isCover == true)
            {
                fileName = Path.GetFileNameWithoutExtension(oldFileName) + ext;
            }
            else
            {
                //不覆盖时，生成guid文件名
                fileName = $"{Guid.NewGuid().ToString("N")}{ext}";
            }

            string filePath = Path.Combine(rootPath, folder, fileName);

            var directory = Path.GetDirectoryName(filePath);
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await stream.CopyToAsync(fileStream);
            }

            return (folder + "/" + fileName, fileName);
        }

        /// <summary>
        /// 判断文件是否存在
        /// </summary>
        /// <param name="rootPath">根路径</param>
        /// <param name="filePath">文件相对路径</param>
        /// <returns></returns>
        public static bool DoseFileExist(string rootPath, string filePath)
        {
            return System.IO.File.Exists(Path.Combine(rootPath, filePath));
        }

        /// <summary>
        /// 删除文件
        /// </summary>
        /// <param name="rootPath">根路径</param>
        /// <param name="filePath">文件相对路径</param>
        public static void DeleteFile(string rootPath, string filePath)
        {
            System.IO.File.Delete(Path.Combine(rootPath, filePath));
        }

        /// <summary>
        /// 批量删除文件
        /// </summary>
        /// <param name="rootPath">根路径</param>
        /// <param name="filePaths">文件相对路径集合</param>
        public static void DeleteFiles(string rootPath, List<string> filePaths)
        {
            foreach (string fp in filePaths)
            {
                DeleteFile(rootPath, fp);
            }
        }

        /// <summary>
        /// 获取文件流
        /// </summary>
        /// <param name="rootPath">根路径</param>
        /// <param name="filePath"></param>
        /// <returns></returns>
        public static Stream GetFileStream(string rootPath, string filePath)
        {
            string path = Path.Combine(rootPath, filePath);

            return System.IO.File.OpenRead(path);
        }
    }
}
