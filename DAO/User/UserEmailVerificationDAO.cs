using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAO.User
{
    public class UserEmailVerificationDAO : IDAO
    {
        public string GetAllQuery => throw new NotImplementedException();

        public string GetSingleQuery => throw new NotImplementedException();

        public string GridDataQuery => throw new NotImplementedException();

        public string DoArchiveQuery => throw new NotImplementedException();

        public string LazyLoadQuery => throw new NotImplementedException();
        public static string GetVerificaitionByToken => @"SELECT * FROM cs_user_email_verification WHERE Token = @Token";
        public static string MarkTokenUsedQuery = @"UPDATE cs_user_email_verification SET is_used = 1 WHERE token = @Token
";
    }
}
