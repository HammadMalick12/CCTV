using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace DTO.DTOs.NVR
{
    //exclude namespace
    [XmlRoot(ElementName = "InputProxyChannelList")]
    public class InputProxyChannelList
    {
        [XmlElement(ElementName = "InputProxyChannel")]
        public List<InputProxyChannel> InputProxyChannel { get; set; }

        [XmlAttribute(AttributeName = "version")]
        public double Version { get; set; }

        [XmlIgnore] // No need to serialize 'xmlns'
        public string Xmlns { get; set; }

        [XmlAttribute(AttributeName = "size")]
        public int Size { get; set; }
    }

    [XmlRoot(ElementName = "InputProxyChannel")]
    public class InputProxyChannel
    {
        [XmlElement(ElementName = "id")]
        public int Id { get; set; }

        [XmlElement(ElementName = "name")]
        public string Name { get; set; }

        [XmlElement(ElementName = "sourceInputPortDescriptor")]
        public SourceInputPortDescriptor SourceInputPortDescriptor { get; set; }

        [XmlElement(ElementName = "certificateValidationEnabled")]
        public bool CertificateValidationEnabled { get; set; }

        [XmlElement(ElementName = "defaultAdminPortEnabled")]
        public bool DefaultAdminPortEnabled { get; set; }

        [XmlElement(ElementName = "enableAnr")]
        public bool EnableAnr { get; set; }

        [XmlElement(ElementName = "enableTiming")]
        public bool EnableTiming { get; set; }

        [XmlElement(ElementName = "devIndex")]
        public string DevIndex { get; set; }

        public bool Online { get; set; }

        [XmlElement(ElementName = "twoWayAudioChannelIDList")]
        public TwoWayAudioChannelIDList TwoWayAudioChannelIDList { get; set; }
    }

    public class TwoWayAudioChannelIDList
    {
        [XmlElement(ElementName = "twoWayAudioChannelID")]
        public List<int> TwoWayAudioChannelID { get; set; } // Changed to List<int> to handle multiple IDs
    }

}
