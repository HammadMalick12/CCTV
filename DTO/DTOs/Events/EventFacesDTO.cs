using DTO.DTOs.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO.DTOs.Events
{
    public class EventFacesDTO : BaseDTO
    {
        public long EventFaceId { get; set; }
        public long EventResultId { get; set; }
        public  string URL { get; set; }
        public string Prompt { get; set; }
        public bool ContrastStatus { get; set; }
        public bool RealTimeContrast { get; set; }
        public int RemainReportNum { get; set; }
        public string UID { get; set; }
        public string LivenessDetectionStatus { get; set; }
        public FaceExpression FaceExpression { get; set; }
        public Age Age { get; set; }
        public Gender Gender { get; set; }
    }

    public class Age
    {
        public string AgeGroup { get; set; }
    }
    public class FaceExpression
    {
        public string Value { get; set; }
    }
    public class Gender
    {
        public string Value { get; set; }
    }

}
