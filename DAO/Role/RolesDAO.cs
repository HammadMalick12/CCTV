using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAO.Role
{
    public class RolesDAO : IDAO
    {
        public string GetAllQuery => throw new NotImplementedException();

        public string GetSingleQuery => throw new NotImplementedException();

        public string GridDataQuery => throw new NotImplementedException();

        public string DoArchiveQuery => throw new NotImplementedException();

        public string LazyLoadQuery => throw new NotImplementedException();
        public static string GetAllRolesQuery => "SELECT Role_id, Role_name,Role_description,Landing_page FROM cs_roles " +
            " WHERE ISNULL(is_deleted,0) = 0 ORDER BY ISNULL(update_date, create_date) DESC";
        public static string GetRoleById => "SELECT r.*,cr.right_name as landing_page_path " +
            " FROM cs_roles r" +
            " JOIN cs_rights cr ON cr.right_id = r.landing_page" +
            " WHERE ISNULL(r.is_deleted, 0) = 0 " +
            " AND r.role_id = @RoleId";
        public static string DeleteRolePermissionsByRoleId => @"UPDATE cs_role_right_permission
                                    SET is_deleted = 1,
                                    updated_by = @UpdatedBy,
                                    update_date = GetDate()
                                    WHERE role_id = @RoleId AND ISNULL(is_deleted, 0) = 0";

    }
}
