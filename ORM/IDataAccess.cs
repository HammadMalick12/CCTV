using Common;
using System.Data.SqlClient;

namespace ORM
{
    public interface IDataAccess
    {
        SqlConnection GetActiveConnection(Database database);
        SqlTransaction GetActiveTransaction(SqlConnection connection);
        bool BeginTransaction();
        bool CommitTransaction();
        bool RollbackTransaction();
        void Close();

    }
}
