using DAO.User;
using DTO.DTOs.Events;
using DTO.DTOs.NVR;
using DTO.DTOs.Response;
using DTO.DTOs.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.IServices.Dashboard
{
    public interface IDashboardService
    {
        public DashboardResponse GetDashboardSummary();
        public IEnumerable<EventsDTO> GetDashboardTopEvents();
        public IEnumerable<EventsDTO> GetDashboardTopAlerts();
        public IEnumerable<UserDTO> GetActiveSurveillanceStaff(long userId);
        public Task<InputProxyChannelStatusListDTO> GetNVRCamerasStatuses();
        public Task<CamerasStatusCountResponseDTO> getNVRCamerasStatusesCount();
        public Task<InputProxyChannelList> GetNvrChannelsAsync();
        public object GetEventsGraphRecord();
        public object GetEventSummaryChartRecord(int days);
        public bool CheckDriveCapacity();

    }
}
