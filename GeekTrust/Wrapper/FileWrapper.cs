using System;
using System.IO;

namespace GeekTrust.Wrapper
{
    public class FileWrapper: IFileWrapper
    {
        public string ReadAllText(string path)
        {
            try
            {
                if (File.Exists(path))
                {
                    return File.ReadAllText(path);
                }

                return "";
            }
            catch (Exception e)
            {
                return "";
            }
        }
    }
}