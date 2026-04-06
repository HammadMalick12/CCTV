using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAO.Role
{
    public class RoleRightsPermissionsDAO : IDAO
    {
        public string GetAllQuery => throw new NotImplementedException();

        public string GetSingleQuery => throw new NotImplementedException();

        public string GridDataQuery => throw new NotImplementedException();

        public string DoArchiveQuery => throw new NotImplementedException();

        public string LazyLoadQuery => throw new NotImplementedException();
        public static string GetRoleRightPermissionsQuery => @"SELECT rrp.*, cr.right_label
                                FROM cs_role_right_permission rrp
                                JOIN cs_rights cr ON rrp.right_id = cr.right_id
                                WHERE rrp.role_id = @RoleId AND ISNULL(rrp.is_deleted, 0) = 0";

        public static string GetRoleRightPermissionsByRoleIdQuery => @"SELECT rrp.*, cr.right_name, cr.right_label,cr.sort_order
FROM cs_role_right_permission rrp
JOIN cs_rights cr ON rrp.right_id = cr.right_id
WHERE rrp.role_id = @RoleId AND ISNULL(rrp.is_deleted, 0) = 0";

        public static string GetRoleRightPermissionsByIdQuery => @"SELECT * FROM cs_role_right_permission 
                WHERE role_id = @RoleId AND ISNULL(is_deleted,0) = 0";
    }
}
