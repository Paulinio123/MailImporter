using System;
using System.IO;
using System.Security.Cryptography;

namespace Glyder.Common.Extensions
{
    public static class ByteArrayExtensions
    {
        public static string GetFileHash(this byte[] Bytes)
        {
            // Calculate the file hash
            string fileHash = "";
            try
            {
                using (MD5 md5 = MD5.Create())
                {
                    using (MemoryStream stream = new MemoryStream(Bytes))
                    {
                        byte[] hash = md5.ComputeHash(stream);
                        fileHash = BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
                    }
                }
            }
            catch (Exception)
            {
            }

            return fileHash;
        }
    }
}
