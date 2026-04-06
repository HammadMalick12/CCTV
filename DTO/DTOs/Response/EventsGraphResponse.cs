using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO.DTOs.Response
{
    public class EventsGraphResponse
    {
        public List<string> Labels { get; set; } = new List<string>();
        public List<EventDataset> Datasets { get; set; } = new List<EventDataset>();
    }

    public class EventDataset
    {
        public string Label { get; set; } = string.Empty;
        public List<int> Data { get; set; } = new List<int>();
        public string BackgroundColor { get; set; } = string.Empty;
    }
}
