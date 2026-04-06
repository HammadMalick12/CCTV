using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAO.User
{
    public class UserDAO : IDAO
    {
        public string GetAllQuery => @"SELECT * FROM Cs_user WHERE ISNULL(is_deleted,0) = 0";

        public string GetSingleQuery => throw new NotImplementedException();

        public string GridDataQuery => throw new NotImplementedException();

        public string DoArchiveQuery => throw new NotImplementedException();

        public string LazyLoadQuery => throw new NotImplementedException();

        public static string LoadAllUsers = @"SELECT * FROM Cs_user WHERE ISNULL(is_deleted,0) = 0";
        public static string LoadActiveInactiveUsers = @"SELECT is_active FROM Cs_user WHERE ISNULL(is_deleted,0) = 0 and user_type != 'Executive'";

        public static string GetAllUsersQuery
        {
            get
            {
                return @"select * From Cs_user where ISNULL(is_deleted,0) = 0 
                                AND user_type != 'Executive'";
            }
        }
        public static string GetUserByEmailQuery
        {
            get
            {
                return @"select *  from [Cs_user] u where u.email_address = @Email AND ISNULL(u.is_deleted,0)=0";
            }
        }

        public static string IsEmailExistQuery
        {
            get
            {
                return @"select *  from [Cs_user] u where u.email_address = @Email 
                            --AND u.user_type = @UserType 
                            AND ISNULL(u.is_deleted,0) = 0";
            }
        }

        public static string LogInQuery
        {
            get
            {
                return @"SELECT 
    u.*,
    (SELECT MAX(usl.login_time) 
     FROM cs_user_session_log usl 
     WHERE usl.user_id = u.user_id) AS Last_login_time
FROM 
    cs_user u
WHERE 
    u.email_address = @Email
    AND u.password = @Password
    AND ISNULL(u.is_deleted, 0) = 0;
";
            }
        }

        public static string DeleteUserQuery
        {
            get
            {
                return @"Update Cs_user set is_deleted = '1',updated_by = {1},update_date = GetDate() where user_id = '{0}'";
            }
        }

        public static string GetUserSessionLogByUserIdQuery => @"select * from Cs_user_session_log
                                                                where user_id = @userId and logout_time is null and ISNULL(is_deleted,0) = 0";

        public static string UpdateUserStatusQuery
        {
            get
            {
                
                return @"Update Cs_user set is_active = '{1}', update_date = GetDate() where user_id = '{0}'";
            }
        }

        public static string UpdateUserPasswordQuery => @"Update Cs_user set password = '{1}',updated_by = '{2}',update_date = GetDate() where user_id = '{0}'";

        public static string GetActiveUsersQuery
        {
            get
            {
                return @"Select * from Cs_user where ISNULL(is_active,0) = 1 AND ISNULL(is_deleted,0) = 0";
            }
        }

        public static string GetUsersSessionLogsQuery => @"SELECT 
    u.user_id,
    u.first_name,
    u.last_name,
    u.email_address,
    u.is_active,
    us.session_id,
    us.ip_address,
    us.login_time,
    us.logout_time
FROM 
    cs_user u
JOIN 
    cs_user_session_log us
ON 
    u.user_id = us.user_id
WHERE
    u.user_id != @LoggedInUserId
    AND ISNULL(u.is_deleted,0) = 0
ORDER BY 
    us.login_time DESC;
";

        public static string GetActiveSurveillanceStaffQuery => @"select * From cs_user 
where ISNULL(is_active,0) = 1 AND ISNULL(is_deleted,0) = 0 and user_type != 'Executive'
AND @loginUserId != user_id";

        public static string GetIsAlertUsers => @"select * from Cs_user where ISNULL(is_deleted,0)=0 and isnull(is_notification_enable,0) =1";
        public static string GetUsersGridQuery
        {
            get
            {
                return @"SELECT 
                        u.*, 
                        r.role_name
                    FROM 
                        Cs_user u
                    LEFT JOIN 
                        Cs_roles r ON u.role_id = r.role_id
                    WHERE 
                        ISNULL(u.is_deleted, 0) = 0 
                        AND u.user_type != 'Executive' 
                        --AND @LoginUserId != u.user_id
                    ORDER BY 
                        CASE 
                            WHEN u.update_date IS NOT NULL THEN u.update_date
                            ELSE u.create_date
                        END DESC
                    ";
            }
        }

        public static string GetUserByIdQuery
        {
            get
            {
                return @"select * From Cs_user where ISNULL(is_deleted,0) = 0 and user_id = @UserId";
            }
        }

        public static string GetUserByRoleIdQuery => @"SELECT * FROM Cs_user WHERE role_id = @RoleId AND isnull(is_deleted,0) = 0";

    }
}
