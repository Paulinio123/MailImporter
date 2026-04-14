using System;
using System.IO;

namespace Glyder.Common.Helpers
{
    /// <summary>
    /// Helper class with File related functions
    /// </summary>
    public static class FileHelper
    {
        /// <summary>
        /// Tries to open the file. If this succeeds the file is not locked.
        /// </summary>
        /// <param name="FileName">A full path to a file</param>
        /// <returns>False if the file is not locked, true if the file is not locked or if the filename is invalid (ie. a directory or contains invalid characters)</returns>
        public static bool IsFileLocked(string FileName)
        {
            bool locked = false;
            try
            {
                FileStream fs = File.Open(FileName, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
                fs.Close();
                fs.Dispose();
            }
            catch (Exception ex)
            {
                string errorMessage = ex.Message;
                locked = true;
            }
            finally
            {
                GC.Collect();
            }

            return locked;
        }

        /// <summary>
        /// Determines if a file is locked based on the errorcode of an exception
        /// </summary>
        /// <param name="exception"></param>
        /// <returns>False if the file is not locked, true if the file is locked.</returns>
        public static bool IsFileLocked(Exception exception)
        {
            const int ERROR_SHARING_VIOLATION = 32;
            const int ERROR_LOCK_VIOLATION = 33;

            int errorCode = System.Runtime.InteropServices.Marshal.GetHRForException(exception) & ((1 << 16) - 1);

            return errorCode == ERROR_SHARING_VIOLATION || errorCode == ERROR_LOCK_VIOLATION;
        }
    }
}
