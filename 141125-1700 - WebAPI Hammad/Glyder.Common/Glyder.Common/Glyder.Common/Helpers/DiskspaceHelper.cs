using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Glyder.Common.Helpers
{
    public class DiskspaceHelper
    {
        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetDiskFreeSpaceEx(string lpDirectoryName,
           out ulong lpFreeBytesAvailable,
           out ulong lpTotalNumberOfBytes,
           out ulong lpTotalNumberOfFreeBytes);

        public Exception Exception { get; set; }

        /// <summary>
        /// Returns the free space in a drive or UNC path. Examples:
        /// <para>double freeSpaceCDrive1 = GetFreeSpaceInGB("C")</para>
        /// <para>double freeSpaceCDrive2 = GetFreeSpaceInGB("C:")</para>
        /// <para>double freeSpaceUNCPath = GetFreeSpaceInGB("\\srv-12-SSS\KCN-Share")</para>
        /// </summary>
        /// <param name="Path"></param>
        /// <returns></returns>
        public double GetFreeSpaceInGB(string Path)
        {
            Exception = null;

            ulong FreeBytesAvailable;
            ulong TotalNumberOfBytes;
            ulong TotalNumberOfFreeBytes;

            bool success = GetDiskFreeSpaceEx(Path, out FreeBytesAvailable, out TotalNumberOfBytes, out TotalNumberOfFreeBytes);
            if (!success)
            {
                Exception = new System.ComponentModel.Win32Exception();
            }

            double GB = Math.Round(FreeBytesAvailable / 1000000000.0, 3);

            return GB;
        }
    }
}
