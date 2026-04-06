using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAO.Settings
{
    public class SMSConfigurationsDAO :IDAO
    {
        public string GetAllQuery => throw new NotImplementedException();

        public string GetSingleQuery => throw new NotImplementedException();

        public string GridDataQuery => throw new NotImplementedException();

        public string DoArchiveQuery => throw new NotImplementedException();

        public string LazyLoadQuery => throw new NotImplementedException();
        public static string GetAllSMSConfigurations => "SELECT * FROM cs_sms_configurations WHERE ISNULL(is_deleted, 0) = 0 ORDER BY config_id DESC";

        public const string GetSMSConfigurationById = @"SELECT * FROM cs_sms_configurations WHERE config_id = @ConfigId  AND ISNULL(is_deleted,0) = 0";
        public static string GetDefaultSMSConfiguration => "SELECT TOP 1 * FROM cs_sms_configurations WHERE ISNULL(is_default,0) = 1 AND ISNULL(is_active,0) = 1 AND ISNULL(is_deleted,0) = 0 ORDER BY config_id DESC;";
        public static string DeleteSMSConfigurationQuery => @"UPDATE cs_sms_configurations SET is_deleted = 1, is_active = 0, updated_by = {1}, update_date = GETDATE() WHERE config_id = {0}";

    }
}
