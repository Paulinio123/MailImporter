using System;

namespace Glyder.Common.Extensions
{
    public static class DatabaseTextExtensions
    {
        public static string ToSQLString(this string source, bool surroundWithQuotes = true, int? maximumLength = null)
        {
            if (string.IsNullOrWhiteSpace(source)) { source = ""; } // To avoid NullReference errors for source.Replace

            if (maximumLength != null)
            {
                source = source.Substring(0, Math.Min(source.Length, (int)maximumLength)); // Shorten the length up to the maximum length set
            }

            string surroundingQuote = "";
            if (surroundWithQuotes) surroundingQuote = "'";
            string result = surroundingQuote + source.Replace("'", "''") + surroundingQuote;
            return result;
        }

        public static string ToSQLString(this bool source, bool surroundWithQuotes = true)
        {
            string surroundingQuote = "";
            if (surroundWithQuotes) surroundingQuote = "'";
            string result = surroundingQuote + source.ToString().Replace("'", "''") + surroundingQuote;
            return result;
        }

        public static string ToSQLString(this int? source)
        {
            if (source == null)
            {
                return "NULL";
            }
            else
            {
                return $"'{(int)source}'";
            }
        }

        public static string ToSQLString(this int source)
        {
            return $"'{source}'";
        }
    }
}
