using AutoMapper;
using DTO.DTOs.Events;
using Entities.NotificationAlerts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO.Mappers.NotificationAlerts
{
    public class EventsDTOMapper
    {

        public static void Mapping(IMapperConfigurationExpression cfg)
        {
            cfg.CreateMap<Cs_Events, EventsDTO>()
            .ForMember(dest => dest.EventId, opt => opt.MapFrom(src => src.Event_id))
            .ForMember(dest => dest.IpAddress, opt => opt.MapFrom(src => src.Ip_address))
            .ForMember(dest => dest.PortNo, opt => opt.MapFrom(src => src.Port_no))
            .ForMember(dest => dest.Protocol, opt => opt.MapFrom(src => src.Protocol))
            .ForMember(dest => dest.MacAddress, opt => opt.MapFrom(src => src.Mac_address))
            .ForMember(dest => dest.ChannelID, opt => opt.MapFrom(src => src.Channel_id))
            .ForMember(dest => dest.DynChannelID, opt => opt.MapFrom(src => src.Dyn_channel_id))
            .ForMember(dest => dest.DateTime, opt => opt.MapFrom(src => src.Event_date))
            .ForMember(dest => dest.ActivePostCount, opt => opt.MapFrom(src => src.Active_post_count))
            .ForMember(dest => dest.EventType, opt => opt.MapFrom(src => src.Event_type))
            .ForMember(dest => dest.EventState, opt => opt.MapFrom(src => src.Event_state))
            .ForMember(dest => dest.EventDescription, opt => opt.MapFrom(src => src.Event_description))
            .ForMember(dest => dest.DetectionPictureTransType, opt => opt.MapFrom(src => src.Detection_picture_trans_type))
            .ForMember(dest => dest.BkgUrl, opt => opt.MapFrom(src => src.Bkg_url))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
            .ForMember(dest => dest.ChannelName, opt => opt.MapFrom(src => src.Channel_name))
            .ForMember(dest => dest.DetectionPictureCount, opt => opt.MapFrom(src => src.Detection_picture_count))
            .ForMember(dest => dest.BackgroundUrl, opt => opt.MapFrom(src => src.Background_url))
            .ForMember(dest => dest.TargetType, opt => opt.MapFrom(src => src.Target_type))
            .ForMember(dest => dest.Ipv6Address, opt => opt.MapFrom(src => src.Ipv6_address))
            .ForMember(dest => dest.ProtocolType, opt => opt.MapFrom(src => src.Protocol_type))
            .ForMember(dest => dest.URLCertificationType, opt => opt.MapFrom(src => src.URL_certification_type))
            .ForMember(dest => dest.IsDeleted, opt => opt.MapFrom(src => src.Is_deleted))
            .ForMember(dest => dest.IsAlert, opt => opt.MapFrom(src => src.Is_alert))
            .ForMember(dest => dest.AlertType, opt => opt.MapFrom(src => src.Alert_type))
            .ForMember(dest => dest.AlertImgPath, opt => opt.MapFrom(src => src.Alert_img_path))
            .ForMember(dest => dest.EventNotes, opt => opt.MapFrom(src => src.Event_notes))
            .ForMember(dest => dest.CreatedBy, opt => opt.MapFrom(src => src.Created_by))
            .ForMember(dest => dest.CreateDate, opt => opt.MapFrom(src => src.Create_date))
            .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => src.Updated_by))
            .ForMember(dest => dest.UpdateDate, opt => opt.MapFrom(src => src.Update_date))
            .ReverseMap();

            cfg.CreateMap<Cs_Events, EventHistoryGraphDTO>()
            .ForMember(dest => dest.DayOfWeek, opt => opt.MapFrom(src => src.Day_of_week))
            .ForMember(dest => dest.EventCount, opt => opt.MapFrom(src => src.Event_count))
            .ForMember(dest => dest.EventType, opt => opt.MapFrom(src => src.Event_type))
            .ReverseMap();
        }
    }
}
