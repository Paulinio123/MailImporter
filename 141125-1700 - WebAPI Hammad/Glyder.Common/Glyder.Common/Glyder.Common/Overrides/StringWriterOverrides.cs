using System.IO;
using System.Text;

namespace Glyder.Common.Overrides
{
    /// <summary>
    /// Overrides the StringWriter with UTF8 encoding (UTF7 is obsolete and insecure)
    /// </summary>
    [Obsolete("UTF7 encoding is insecure. Use Utf8StringWriter instead.")]
    public sealed class Utf7StringWriter : StringWriter
    {
        public override Encoding Encoding => Encoding.UTF8;
    }

    /// <summary>
    /// Overrides the StringWriter with UTF8 encoding. Most used.
    /// </summary>
    public sealed class Utf8StringWriter : StringWriter
    {
        public override Encoding Encoding => Encoding.UTF8;
    }

    /// <summary>
    /// Overrides the StringWriter with UTF16 (Unicode) encoding (equivalent to UnicodeStringWriter)
    /// </summary>
    public sealed class Utf16StringWriter : StringWriter
    {
        public override Encoding Encoding => Encoding.Unicode;
    }

    /// <summary>
    /// Overrides the StringWriter with UTF16 (Unicode) encoding (equivalent to Utf16StringWriter)
    /// </summary>
    public sealed class UnicodeStringWriter : StringWriter
    {
        public override Encoding Encoding => Encoding.Unicode;
    }

    /// <summary>
    /// Overrides the StringWriter with UTF32 encoding.
    /// </summary>
    public sealed class Utf32StringWriter : StringWriter
    {
        public override Encoding Encoding => Encoding.UTF32;
    }
}
