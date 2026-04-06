using System.IO;
using System.Xml;

namespace DTO.DTOs.Common
{
    public class NoNamespaceXmlReader : XmlTextReader
    {
        public NoNamespaceXmlReader(TextReader reader) : base(reader) { }

        public override string NamespaceURI => "";
    }
}
