using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace DTO.DTOs.NVR
{
    [XmlRoot(ElementName = "InputProxyChannelStatusList")]
    public class InputProxyChannelStatusListDTO
    {
        [XmlElement(ElementName = "InputProxyChannelStatus")]
        public List<InputProxyChannelStatus> InputProxyChannelStatuses { get; set; }
    }

    public class InputProxyChannelStatus
    {
        [XmlElement(ElementName = "id")]
        public int Id { get; set; }

        [XmlElement(ElementName = "sourceInputPortDescriptor")]
        public SourceInputPortDescriptor SourceInputPortDescriptor { get; set; }

        [XmlElement(ElementName = "online")]
        public bool Online { get; set; }

        [XmlElement(ElementName = "streamingProxyChannelIdList")]
        public StreamingProxyChannelIdList StreamingProxyChannelIdList { get; set; }

        [XmlElement(ElementName = "relatedIOProxy")]
        public RelatedIOProxy RelatedIOProxy { get; set; }

        [XmlElement(ElementName = "chanDetectResult")]
        public string ChanDetectResult { get; set; }

        [XmlElement(ElementName = "SecurityStatus")]
        public SecurityStatus SecurityStatus { get; set; }
    }

    public class StreamingProxyChannelIdList
    {
        [XmlElement(ElementName = "streamingProxyChannelId")]
        public List<int> StreamingProxyChannelIds { get; set; }
    }

    public class RelatedIOProxy
    {
        [XmlElement(ElementName = "inputProxyPortIdList")]
        public InputProxyPortIdList InputProxyPortIdList { get; set; }

        [XmlElement(ElementName = "outputProxyPortIdList")]
        public OutputProxyPortIdList OutputProxyPortIdList { get; set; }
    }

    public class InputProxyPortIdList
    {
        [XmlElement(ElementName = "inputProxyPortId")]
        public List<string> InputProxyPortIds { get; set; }
    }

    public class OutputProxyPortIdList
    {
        [XmlElement(ElementName = "outputProxyPortId")]
        public List<string> OutputProxyPortIds { get; set; }
    }

    public class SecurityStatus
    {
        [XmlElement(ElementName = "PasswordStatus")]
        public string PasswordStatus { get; set; }
    }
}
