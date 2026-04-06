using AutoMapper;
using DTO.DTOs.Events;
using Entities.Events;
using System;

namespace DTO.Mappers.NotificationAlerts
{
    public class EventFacesDTOMapper
    {
        public static void Mapping(IMapperConfigurationExpression cfg)
        {
            cfg.CreateMap<Cs_event_faces, EventFacesDTO>()
                .ForMember(dest => dest.EventFaceId, opt => opt.MapFrom(src => src.event_face_id))
                .ForMember(dest => dest.EventResultId, opt => opt.MapFrom(src => src.event_result_id))
                .ForMember(dest => dest.URL, opt => opt.MapFrom(src => src.face_url))
                .ForMember(dest => dest.Prompt, opt => opt.MapFrom(src => src.prompt))
                .ForMember(dest => dest.ContrastStatus, opt => opt.MapFrom(src => src.contrast_status))
                .ForMember(dest => dest.RealTimeContrast, opt => opt.MapFrom(src => src.realTime_contrast))
                .ForMember(dest => dest.RemainReportNum, opt => opt.MapFrom(src => src.remain_report_num))
                .ForMember(dest => dest.UID, opt => opt.MapFrom(src => src.uid))
                .ForMember(dest => dest.LivenessDetectionStatus, opt => opt.MapFrom(src => src.liveness_detection_status))
                // Mapping complex objects
                .ForMember(dest => dest.FaceExpression, opt => opt.MapFrom(src => new FaceExpression { Value = src.face_expression }))
                .ForMember(dest => dest.Age, opt => opt.MapFrom(src => new Age { AgeGroup = src.age }))
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => new Gender { Value = src.gender }))
                .ForMember(dest => dest.IsDeleted, opt => opt.MapFrom(src => src.is_deleted))
                .ForMember(dest => dest.CreatedBy, opt => opt.MapFrom(src => src.Created_by))
                .ForMember(dest => dest.CreateDate, opt => opt.MapFrom(src => src.Create_date))
                .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => src.Updated_by))
                .ForMember(dest => dest.UpdateDate, opt => opt.MapFrom(src => src.Update_date))
                .ReverseMap()
                // Reverse mapping complex objects back to strings
                .ForMember(dest => dest.face_expression, opt => opt.MapFrom(src => src.FaceExpression.Value))  // Map back to string
                .ForMember(dest => dest.age, opt => opt.MapFrom(src => src.Age.AgeGroup)) // Map back to string
                .ForMember(dest => dest.gender, opt => opt.MapFrom(src => src.Gender.Value)) // Map back to string
                ;
        }
    }
}
