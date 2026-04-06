using AutoMapper;
using DTO.DTOs.Events;
using Entities.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO.Mappers.NotificationAlerts
{
    public class CsEventsNotesDTOMapper
    {
        public static void Mapping(IMapperConfigurationExpression cfg)
        {
            cfg.CreateMap<Cs_events_notes, CsEventsNotesDTO>()
            .ForMember(dest => dest.NoteId, opt => opt.MapFrom(src => src.Note_id))
            .ForMember(dest => dest.EventId, opt => opt.MapFrom(src => src.Event_id))
            .ForMember(dest => dest.EventNotes, opt => opt.MapFrom(src => src.Event_notes))
            .ForMember(dest => dest.IsDeleted, opt => opt.MapFrom(src => src.Is_deleted))
            .ForMember(dest => dest.CreatedBy, opt => opt.MapFrom(src => src.Created_by))
            .ForMember(dest => dest.CreateDate, opt => opt.MapFrom(src => src.Create_date))
            .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => src.Updated_by))
            .ForMember(dest => dest.UpdateDate, opt => opt.MapFrom(src => src.Update_date))
            .ReverseMap();
        }
    }
}

