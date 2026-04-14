using System.IO;
using System.Text;

namespace Glyder.Common.Helpers
{
    public static class XmlHelper
    {
        // By default,  StringWriter returns UTF-16. By subclassing StringWriter, we can make it UTF-8.
        public class Utf8StringWriter : StringWriter
        {
            public override Encoding Encoding
            {
                get { return Encoding.UTF8; }
            }
        }
    }
}
