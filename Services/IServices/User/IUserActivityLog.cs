using DTO.DTOs.Common;
using DTO.DTOs.Response;
using DTO.DTOs.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.IServices.User
{
    public interface IUserActivityLog
    {
        UserActivityLogDTO Add(UserActivityLogDTO obj);
        List<UserActivityLogDTO> GetList();
        bool Delete(UserActivityLogDTO obj);
        bool Update(UserActivityLogDTO obj);
        IEnumerable<UserActivityLogDTO> loadGrid(string[] parameters);
        UserActivityLogDTO Get(long id);
        void AddActivityLog(string Activity, string Area,string Details, string userId);
        PaginationActivityLogDTO GetActivityLogHistory(PaginationParamsDTO obj);
        string ExportActivityLogs(List<UserActivityLogDTO> events);
    }
}
