using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO.DTOs.Common
{
    public class DetectionSettings
    {
        public bool IsEventServiceEnabled { get; set; }
        public bool IsWeaponDetectionEnabled { get; set; }
        public bool IsCrowdDetectionEnabled { get; set; }
        public bool IsFireDetectionEnabled { get; set; }
        public DetectionModule Weapon { get; set; }
        public DetectionModule Fire { get; set; }
        public DetectionModule PeopleCount { get; set; }
        public DetectionModule PredictObject { get; set; }
        public string OutputDirectory { get; set; }
        public string PythonExePath { get; set; }
    }

    public class DetectionModule
    {
        public string Script { get; set; }
        public string Model { get; set; }
        public double Confidence { get; set; }
        public int Count { get; set; }
    }

}
