using DTO.DTOs.Base;
using DTO.DTOs.Common;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace DTO.DTOs.Events
{
    [XmlRoot("EventNotificationAlert")]
    public class EventsDTO : BaseDTO
    {
        public long EventId { get; set; }


        [XmlElement("ipAddress")]
        public string? IpAddress { get; set; }

        [XmlElement("portNo")]
        public int PortNo { get; set; }

        [XmlElement("protocolType")]
        public string? ProtocolType { get; set; }

        [XmlElement("macAddress")]
        public string? MacAddress { get; set; }

        [XmlElement("dynChannelID")]
        public string? DynChannelID { get; set; }  // Nullable, to handle empty tags

        [XmlElement("channelID")]
        [JsonConverter(typeof(JsonConvertorHelper))]  // Apply the custom converter
        public string? ChannelID { get; set; }  // Nullable, to handle empty tags

        [XmlElement("dateTime")]
        public string? DateTime { get; set; }

        [XmlElement("activePostCount")]
        public int ActivePostCount { get; set; }

        [XmlElement("eventType")]
        public string? EventType { get; set; }
        [XmlElement("originalEventType")]
        public string? OriginalEventType { get; set; }
        [XmlElement("eventState")]
        public string? EventState { get; set; }

        [XmlElement("eventDescription")]
        public string? EventDescription { get; set; }

        [XmlElement("channelName")]
        public string? ChannelName { get; set; }  // Nullable, to handle empty tags

        [XmlElement("protocol")]
        public string? Protocol { get; set; }

        [XmlElement("detectionPictureTransType")]
        public string? DetectionPictureTransType { get; set; }

        [XmlElement("detectionPicturesNumber")]
        public int DetectionPicturesNumber { get; set; }

        [XmlElement("bkgUrl")]
        public string? BkgUrl { get; set; }

        [XmlElement("URLCertificationType")]
        public string? URLCertificationType { get; set; }

        [XmlElement("targetType")]
        public string? TargetType { get; set; }

        [XmlElement("description")]
        public string? Description { get; set; }
        [XmlElement("detectionPictureCount")]
        public int DetectionPictureCount { get; set; }
        [XmlElement("backgroundUrl")]
        public string? BackgroundUrl { get; set; }
        [XmlElement("ipv6Address")]
        public string? Ipv6Address { get; set; }

        public override string ToString()
        {
            return $"IP Address: {IpAddress}, " +
                   $"Port No: {PortNo}, " +
                   $"Protocol: {ProtocolType}, " +
                   $"MAC Address: {MacAddress}, " +
                   $"Channel ID: {ChannelID}, " +
                   $"Date: {DateTime}, " +
                   $"Event Type: {EventType}, " +
                   $"Event State: {EventState}, " +
                   $"Description: {EventDescription}, " +
                   $"Location: {ChannelName}, " +
                   $"Detection Picture Count: {DetectionPicturesNumber}, " +
                   $"Background URL: {BkgUrl}, " +
                   $"Target Type: {TargetType}";
        }

        public bool IsAlert { get; set; }
        public string? AlertType { get; set; }
        public string? AlertImgPath { get; set; }
        public List<AlarmResultDTO>? alarmResult { get; set; }
        public List<CsEventsNotesDTO>? csEventsNotes { get; set; }
        public string? EventNotes { get; set; }
    }

    public static class CsEventsSortMap
    {
        public static string GetSortClause(string propertyName, string sortOrder) //Store values create-date, DESC
        {
            // Define valid property mappings
            Dictionary<string, string> _propertyMappings = new Dictionary<string, string>
            {
                { "channelName", "channel_name" }, //First one are the actual names converted to the database column names.
                { "eventType", "event_type" },
                { "eventDescription", "CAST(event_description AS NVARCHAR(MAX))" },
                { "eventNotes", "event_notes" },
                { "isAlert", "is_alert" },
                { "dateTime", "create_date" },
                { "createDate", "create_date" },
            };
            // Normalize sorting direction
            string orderDirection = sortOrder?.ToLower() switch
            {
                "descend" => "DESC",
                "desc" => "DESC",
                "ascend" => "ASC",
                "asc" => "ASC",
                _ => "DESC" // Default to DESC if sortOrder is invalid
            };
            // Validate property name and return the corresponding sort clause
            if (_propertyMappings.TryGetValue(propertyName, out string sortColumn))
            {
                return $"ORDER BY {sortColumn} {orderDirection}";
            }
            // Default sorting if no valid column is provided.
            return "ORDER BY create_date DESC";
        }
    }
}
