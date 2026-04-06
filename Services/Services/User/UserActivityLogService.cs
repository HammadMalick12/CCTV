using AutoMapper;
using ClosedXML.Excel;
using Common;
using Common.Helper;
using DAO;
using DAO.User;
using DTO.DTOs.Common;
using DTO.DTOs.Response;
using DTO.DTOs.User;
using Entities.User;
using Logging;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Services.IServices.User;

namespace Services.Services.User
{
    public class UserActivityLogService : IUserActivityLog
    {
        private readonly IRepository<Cs_user_activity_log> _CsUserActivityLogRepository;
        IConfiguration _configuration;
        private readonly IMapper _mapper;
        private readonly ILogging _logging;
        private readonly WebSettings _webSettings;

        public UserActivityLogService(IRepository<Cs_user_activity_log> FwUserActivityLogRepository,
            IMapper mapper, IConfiguration configuration,
            IOptions<WebSettings> webSettings,
            ILogging logging)
        {
            _CsUserActivityLogRepository = FwUserActivityLogRepository;
            _configuration = configuration;
            _webSettings = webSettings.Value;
            _mapper = mapper;
            _logging = logging;
        }

        public UserActivityLogDTO Add(UserActivityLogDTO obj)
        {
            try
            {
                string isActivityLoggingEnabled = _configuration["GeneralSettings:ActivityLogEnable"];
                if (isActivityLoggingEnabled == "True")
                {
                    if (!string.IsNullOrEmpty(obj.EncUserID))
                    {
                        var userId = long.Parse(obj.EncUserID); //long.Parse(CryptoEngine.Decrypt(obj.EncUserID));
                        obj.CreatedBy = userId;
                        obj.EntityId = userId;
                        //Get logged in user session id
                        //Cs_user_session_log objSessionLog = _userLogRepository.GetList(Database.MAIN, UserDAO.GetUserSessionLogByUserQuery, new { userId = userId }).FirstOrDefault();
                        //if (objSessionLog != null)
                        //    obj.SessionId = objSessionLog.session_id;
                    }
                    Cs_user_activity_log data = _mapper.Map<UserActivityLogDTO, Cs_user_activity_log>(obj);

                    data.Activity_log_id = _CsUserActivityLogRepository.Insert(data);
                    return _mapper.Map<Cs_user_activity_log, UserActivityLogDTO>(data);
                }
                return null;
            }
            catch (Exception ex)
            {
                _logging.Error($"An error occurred while adding user activity log. {ex.Message}");
                return null;
            }
        }

        public void AddActivityLog(string Activity, string Area,string Details, string userId)
        {
            UserActivityLogDTO objLog = new UserActivityLogDTO();
            objLog.Activity = Activity;
            objLog.Area = Area;
            objLog.Details = Details;
            objLog.EncUserID = userId;
            if (!string.IsNullOrEmpty(userId))
                Add(objLog);

        }

        public bool Delete(UserActivityLogDTO obj)
        {
            if (!string.IsNullOrWhiteSpace(obj.EncUserID))
            {
                obj.UpdatedBy = long.Parse(CryptoEngine.Decrypt(obj.EncUserID));
            }
            Cs_user_activity_log data = _CsUserActivityLogRepository.Get(Database.MAIN, obj.ActivityLogId);
            data.Is_deleted = true;
            data.Updated_by = obj.UpdatedBy;
            return _CsUserActivityLogRepository.Update(data);

        }

        public UserActivityLogDTO Get(long id)
        {
            throw new NotImplementedException();
        }

        public List<UserActivityLogDTO> GetList()
        {
            string query = string.Format(UserActivityLogDAO.GetActivityLogsQuery);
            var result = _CsUserActivityLogRepository.GetList(Database.MAIN, query).ToList();
            return _mapper.Map<List<Cs_user_activity_log>, List<UserActivityLogDTO>>(result);
        }

        public IEnumerable<UserActivityLogDTO> loadGrid(string[] parameters)
        {
            string query = string.Format(UserActivityLogDAO.GetActivityLogByUser, parameters[0]);
            return _mapper.Map<IEnumerable<Cs_user_activity_log>, IEnumerable<UserActivityLogDTO>>(_CsUserActivityLogRepository.GetList(Database.MAIN, query));
        }

        public bool Update(UserActivityLogDTO obj)
        {
            Cs_user_activity_log data = _mapper.Map<UserActivityLogDTO, Cs_user_activity_log>(obj);
            bool Succes = false;
            data.Updated_by = Convert.ToInt64(CryptoEngine.Decrypt(obj.EncUserID));
            Succes = _CsUserActivityLogRepository.Update(data);
            return Succes;
        }

        public PaginationActivityLogDTO GetActivityLogHistory(PaginationParamsDTO obj)
        {
            string baseQuery = @"
        SELECT 
            u.first_name + ' ' + u.last_name AS entity_name, 
            al.* 
        FROM 
            cs_user_activity_log al
        LEFT JOIN 
            cs_user u ON u.user_id = al.entity_id
        WHERE 
            ISNULL(al.is_deleted, 0) = 0
            AND (
                @searchText IS NULL OR @searchText = '' OR
                (u.first_name + ' ' + u.last_name) LIKE '%' + @searchText + '%' OR
                al.area LIKE '%' + @searchText + '%' OR
                al.activity LIKE '%' + @searchText + '%' OR
                al.details LIKE '%' + @searchText + '%'
            )
    ";

            // Replace ORDER BY with proper sorting
            string sortClause = !string.IsNullOrEmpty(obj.SortColumn) && !string.IsNullOrEmpty(obj.SortOrder)
                ? UserActivityLogSortMap.GetSortClause(obj.SortColumn, obj.SortOrder)
                : "ORDER BY al.create_date DESC";

            baseQuery += $"\n{sortClause}";
            baseQuery = baseQuery.AppendPagination();

            string searchText = obj.ExtraParams.Length > 0 ? obj.ExtraParams[0] : "";

            var activityLogs = _CsUserActivityLogRepository.GetList(Database.MAIN, baseQuery, new
            {
                searchText = searchText,
                offset = (obj.PageNumber - 1) * obj.PageSize,
                pageSize = obj.PageSize
            });

            var mappedResult = _mapper.Map<IEnumerable<Cs_user_activity_log>, List<UserActivityLogDTO>>(activityLogs);

            // Count query
            string countQuery = @"
        SELECT * 
        FROM cs_user_activity_log al
        LEFT JOIN cs_user u ON u.user_id = al.entity_id
        WHERE 
            ISNULL(al.is_deleted, 0) = 0
            AND (
                @searchText IS NULL OR @searchText = '' OR
                (u.first_name + ' ' + u.last_name) LIKE '%' + @searchText + '%' OR
                al.area LIKE '%' + @searchText + '%' OR
                al.activity LIKE '%' + @searchText + '%' OR
                al.details LIKE '%' + @searchText + '%'
            )
    ";

            var totalCount = _CsUserActivityLogRepository.GetList(Database.MAIN, countQuery, new { searchText });

            return new PaginationActivityLogDTO
            {
                ActivityLogs = mappedResult,
                TotalCount = totalCount.Count(),
                PageNumber = obj.PageNumber,
                PageSize = obj.PageSize,
                TotalPages = (int)Math.Ceiling((double)totalCount.Count() / obj.PageSize)
            };
        }

        public string ExportActivityLogs(List<UserActivityLogDTO> events)
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Users Activity Logs");

                // === 1. Header Titles ===
                var headers = new[]
                {
                    "User Name",
                    "Area",
                    "Activity",
                    "Details",
                    "Date On"
            // Add back more fields if you uncomment data below
        };

                int headerCount = headers.Length;

                // === 2. Title Row (Merged across the number of columns) ===
                worksheet.Cell("A1").Value = "Acitivity Log Report";
                worksheet.Range(1, 1, 1, headerCount).Merge(); // Dynamically merge title row
                worksheet.Cell("A1").Style.Font.Bold = true;
                worksheet.Cell("A1").Style.Font.FontSize = 16;
                worksheet.Cell("A1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                // === 3. Header Row ===
                for (int i = 0; i < headerCount; i++)
                {
                    var cell = worksheet.Cell(2, i + 1);
                    cell.Value = headers[i];

                    // Header Styling
                    cell.Style.Font.Bold = true;
                    cell.Style.Font.FontColor = XLColor.White;
                    cell.Style.Fill.BackgroundColor = XLColor.BlueGreen;
                    cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                }

                // === 4. Data Rows ===
                int row = 3;
                foreach (var e in events)
                {
                    worksheet.Cell(row, 1).Value = e.EntityName;
                    worksheet.Cell(row, 2).Value = e.Area;
                    worksheet.Cell(row, 3).Value = e.Activity;
                    worksheet.Cell(row, 4).Value = e.Details;
                    worksheet.Cell(row, 5).Value = e.CreateDate;
                    row++;
                }

                // === 5. Auto-Fit Columns ===
                worksheet.Columns().AdjustToContents();

                // === 6. Export as Base64 or Save to Disk ===
                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var fileBytes = stream.ToArray();

                    var fileName = $"Activity_Log_{DateTime.Now:yyyyMMdd_HHmmss}";
                    var fileUrl = SaveExportFile(fileBytes, "ActivityLogReports", fileName, ".xlsx");

                    return fileUrl;
                }
            }
        }


        private string SaveExportFile(byte[] fileBytes, string documentName, string fileName, string extension)
        {
            string relativePath = Path.Combine("Documents", "ActivityLogsExportFiles", documentName, DateTime.Now.ToString("yyyy-MM-dd"));
            string fullDirPath = Path.Combine(_webSettings.BasePath, relativePath);

            if (!Directory.Exists(fullDirPath))
                Directory.CreateDirectory(fullDirPath);

            string finalFileName = $"{fileName}{extension}";
            string fullFilePath = Path.Combine(fullDirPath, finalFileName);

            File.WriteAllBytes(fullFilePath, fileBytes);

            return $"{_webSettings.websiteUrl}/Documents/ActivityLogsExportFiles/{documentName}/{DateTime.Now:yyyy-MM-dd}/{finalFileName}";
        }

    }
}
