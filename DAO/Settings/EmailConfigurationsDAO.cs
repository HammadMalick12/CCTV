using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAO.Settings
{
    public class EmailConfigurationsDAO : IDAO
    {
        public string GetAllQuery => throw new NotImplementedException();

        public string GetSingleQuery => throw new NotImplementedException();

        public string GridDataQuery => throw new NotImplementedException();

        public string DoArchiveQuery => throw new NotImplementedException();

        public string LazyLoadQuery => throw new NotImplementedException();
        public static string GetAllEmailConfigurations => "SELECT * FROM cs_email_configurations WHERE ISNULL(is_deleted, 0) = 0 ORDER BY config_id DESC";

        public const string GetEmailConfigurationById = @"SELECT * FROM cs_email_configurations WHERE config_id = @ConfigId  AND ISNULL(is_deleted,0) = 0";
        public static string GetDefaultEmailConfiguration => "SELECT TOP 1 * FROM cs_email_configurations WHERE ISNULL(is_default,0) = 1 AND ISNULL(is_active,0) = 1 AND ISNULL(is_deleted,0) = 0 ORDER BY config_id DESC;";
        public static string DeleteEmailConfigurationQuery => @"UPDATE cs_email_configurations SET is_deleted = 1, is_active = 0, updated_by = {1}, update_date = GETDATE() WHERE config_id = {0}";
    }
}
