using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace DTO.DTOs.NVR
{
    public class SourceInputPortDescriptor
    {
        [XmlElement(ElementName = "proxyProtocol")]
        public string ProxyProtocol { get; set; }

        [XmlElement(ElementName = "addressingFormatType")]
        public string AddressingFormatType { get; set; }

        [XmlElement(ElementName = "ipAddress")]
        public string IpAddress { get; set; }

        [XmlElement(ElementName = "managePortNo")]
        public int ManagePortNo { get; set; }

        [XmlElement(ElementName = "srcInputPort")]
        public int SrcInputPort { get; set; }

        [XmlElement(ElementName = "userName")]
        public string UserName { get; set; }

        [XmlElement(ElementName = "streamType")]
        public string StreamType { get; set; }

        [XmlElement(ElementName = "deviceID")]
        public string DeviceID { get; set; }
    }
}
