using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwUtil.File
{
    public static class DirectoryHelper
    {
        /// <summary>
        /// 디렉토리 복사
        /// </summary>
        /// <param name="srcDir"></param>
        /// <param name="dstDir"></param>
        /// <param name="copySubDirs"></param>
        public static void CopyDirectory(string srcDir, string dstDir, bool copySubDirs = true)
        {
            DirectoryInfo dir = new DirectoryInfo(srcDir);

            if (!dir.Exists)
                throw new DirectoryNotFoundException($"Source directory not found: {srcDir}");

            DirectoryInfo[] dirs = dir.GetDirectories();

            // 대상 디렉토리 생성
            Directory.CreateDirectory(dstDir);

            // 파일 복사
            foreach (FileInfo file in dir.GetFiles())
            {
                string targetFilePath = Path.Combine(dstDir, file.Name);
                file.CopyTo(targetFilePath, overwrite: true);
            }

            // 하위 디렉토리도 복사
            if (copySubDirs)
            {
                foreach (DirectoryInfo subdir in dirs)
                {
                    string newDestinationDir = Path.Combine(dstDir, subdir.Name);
                    CopyDirectory(subdir.FullName, newDestinationDir, copySubDirs);
                }
            }
        }
    }
}
