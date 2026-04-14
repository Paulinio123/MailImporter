using System;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace Glyder.Common.Extensions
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
                sb.Append(stringToReplace.Substring(previousIndex, index - previousIndex));
                sb.Append(newValue);
                index += oldValue.Length;

                previousIndex = index;
                index = stringToReplace.IndexOf(oldValue, index, comparison);
            }
            sb.Append(stringToReplace.Substring(previousIndex));

            return sb.ToString();
        }

        public static Guid? ParseToNullableGuid(this string guidString)
        {
            Guid? resultGuid = null;

            Guid tempGuid;
            if (Guid.TryParse(guidString, out tempGuid))
            {
                resultGuid = tempGuid;
            }

            return resultGuid;
        }

        public static byte[] ConvertToByteArray(this string xmlString)
        {
            byte[] resultByteArray = Array.Empty<byte>();
            
            try
            {
                XDocument xdoc = XDocument.Parse(xmlString);
                Encoding encoding = Encoding.GetEncoding(xdoc.Document.Declaration.Encoding);
                resultByteArray = encoding.GetBytes(xmlString);
            }
            catch
            {
                try
                {
                    Encoding encoding = Encoding.UTF8;
                    resultByteArray = encoding.GetBytes(xmlString);
                }
                catch
                {
                    // Nothing to do here
                }
            }

            return resultByteArray;
        }

        /// <summary>
        /// Converts a string into an Int32
        /// </summary>
        /// <param name="intString"></param>
        /// <param name="defaultValue"></param>
        /// <returns></returns>
        public static int ConvertToInt32(this string intString, int defaultValue = 0)
        {
            int intValue = defaultValue;
            int.TryParse(intString, out intValue);

            return intValue;
        }

        public static int? ConvertToNullableInt32(this string intString, int defaultValue = 0)
        {
            if (string.IsNullOrEmpty(intString))
            {
                return null;
            }

            int intValue = defaultValue;
            int.TryParse(intString, out intValue);

            return intValue;
        }

        public static string ConvertToLocal(this string text, string decimalSeparator)
        {
            //string decimalSeparator = System.Globalization.CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator; // System setting
            if (decimalSeparator != ",")
            {
                decimalSeparator = ".";
            }

            int Lastpoint = text.LastIndexOf(".");
            int firstpoint = text.IndexOf(".");
            int lastComma = text.LastIndexOf(",");
            int FirstComma = text.IndexOf(",");
            string result = "";

            try
            {
                if (lastComma > Lastpoint)
                {
                    // Comma used

                    if (decimalSeparator == ",")
                    {
                        // Local separator also a comma
                        // Remove points
                        text = text.Replace(".", "");
                        result = text;
                    }
                    else
                    {
                        // Local separator is a point
                        // Replace points with spaces
                        text = text.Replace(".", " ");
                        // Replace the comma with a point
                        text = text.Replace(",", ".");
                        // Remove spaces
                        text = text.Replace(" ", "");
                        result = text;
                    }

                    // Contains any digit?
                    Match match = Regex.Match(text, @"\d");
                    bool containsDigit = match.Success;
                    if (!containsDigit) result = "";

                    // Note: Parentheses matching validation could be added here if needed
                    // After this, the text might be something like (.0
                    // In other words: contains a digit but still not valid

                    // Check if only . or , remains... if so, set result to ""
                }
                else
                {
                    // Point used

                    if (decimalSeparator == ".")
                    {
                        // local separator also a comma
                        // Remove comma
                        text = text.Replace(",", "");
                        result = text;
                    }
                    else
                    {
                        // Local separator is a point
                        // Replace comma with spaces
                        text = text.Replace(",", " ");
                        // Replace the point with a comma
                        text = text.Replace(".", ",");
                        // Remove spaces
                        text = text.Replace(" ", "");
                        result = text;
                    }

                    // Contains any digit?
                    Match match2 = Regex.Match(text, @"\d");
                    bool containsDigit2 = match2.Success;
                    if (!containsDigit2) result = "";

                    // Note: Parentheses matching validation could be added here if needed
                    // After this, the text might be something like (.0
                    // In other words: contains a digit but still not valid

                    // Check if only . or , remains... if so, set result to ""
                }
            }
            catch (Exception)
            {
                result = "";
            }

            return result;
        }

        public static string ToNumericString(this string text)
        {
            string result = null;
            try
            {
                Regex regexObj = new(@"[^\d.,()\-]");
                result = regexObj.Replace(text, "");
            }
            catch (ArgumentException)
            {
                // Syntax error in the regular expression
            }

            return result;
        }

        /// <summary>
        /// Converts a text value representing a decimal to an actual decimal. Autodetects the format of numberString.
        /// </summary>
        /// <param name="numberString">A text value such as "1,234.56" (EN) or "1.234,56" (DE)</param>
        /// <returns>The decimal value, such as 1234.56, or 9 if conversion failed.</returns>
        public static decimal ToDecimal(this string numberString)
        {
            if (string.IsNullOrWhiteSpace(numberString)) return 0;

            var cultureInfo = CultureInfo.InvariantCulture;

            // Remove potential whitespace and get clean number string
            var cleanNumber = numberString.Trim();

            // If the first RegEx matches, the number string is in US culture
            if (Regex.IsMatch(numberString, @"^-?(:?[\d,]+\.)*\d+$"))
            {
                cultureInfo = new CultureInfo("en-US");
            }
            // If the second RegEx matches, the number string is in DE culture
            else if (Regex.IsMatch(numberString, @"^-?(:?[\d.]+,)*\d+$"))
            {
                cultureInfo = new CultureInfo("de-DE");
            }
            NumberStyles styles = NumberStyles.Number | NumberStyles.AllowLeadingSign;

            decimal decimalValue = 0;
            decimal.TryParse(numberString, styles, cultureInfo, out decimalValue);
            return decimalValue;
        }

        ///// <summary>
        ///// Converts a text value representing a decimal to an actual decimal
        ///// </summary>
        ///// <param name="numberString">A text value such as "1,234.56" (EN) or "1.234,56" (DE)</param>
        ///// <returns>The decimal value, such as 1234.56</returns>
        //public static decimal ToDecimal(this string text)
        //{
        //    //decimal decimalValue = 0;
        //    //decimal.TryParse(text, out decimalValue);
        //    //return decimalValue;
        //}

        /// <summary>
        /// Returns a value as a CDATA block for use in an XML document
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string ToCData(this string value)
        {
            return $"<![CDATA[{value}]]>";
        }

        public static string DefaultIfNullOrEmpty(this string text, string defaultText)
        {
            if (!string.IsNullOrEmpty(text)) return text;
            return defaultText;
        }
    }
}