using System;
using System.Text;

namespace GIP.Core.Services.DBConfig.Extensions
{
    public static class StringExtensions
    {
        public static string ReplaceString(this string stringToReplace, string oldValue, string newValue, StringComparison comparison)
        {
            StringBuilder sb = new();

            int previousIndex = 0;
            int index = stringToReplace.IndexOf(oldValue, comparison);
            while (index != -1)
            {
                sb.Append(stringToReplace[previousIndex..index]);
                sb.Append(newValue);
                index += oldValue.Length;

                previousIndex = index;
                index = stringToReplace.IndexOf(oldValue, index, comparison);
            }
            sb.Append(stringToReplace[previousIndex..]);

            return sb.ToString();
        }
    }
}
