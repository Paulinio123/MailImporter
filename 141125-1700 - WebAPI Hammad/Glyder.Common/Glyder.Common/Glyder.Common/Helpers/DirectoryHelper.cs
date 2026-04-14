using System.IO;
using System.Linq;

namespace Glyder.Common.Helpers
{
    public static class DirectoryHelper
    {
        public static bool IsDirectoryEmpty(string path)
        {
            return !Directory.EnumerateFileSystemEntries(path).Any();
        }
    }
}
