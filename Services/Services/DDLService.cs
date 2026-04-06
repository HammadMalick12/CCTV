using DAO;
using DAO.Core;
using DTO.Core;
using Entities.Core;
using Services.IServices;

namespace Services.Services
{
    public class DDLService : IDDLService
    {
        private readonly IRepository<List_item> _repDDLlist;
        public DDLService(IRepository<List_item> repDDLlist)
        {
            _repDDLlist = repDDLlist;
        }

        public IEnumerable<List_item> LoadData(DDLItemsDTO ddlDTO)
        {
            string query = string.Empty;

            object parameters = null;


            switch (ddlDTO.Code)
            {

                case "get_settings":
                    query = DDLlistDAO.GetUserTypesQuery;

                    parameters = new
                    {
                        @name = ddlDTO.Parameters[0].ToString(),
                    };
                    break;
                case "get_user_types":
                    query = DDLlistDAO.GetUserTypesQuery;

                    parameters = new
                    {
                    };
                    break;

            }
            query = string.Format(query, ddlDTO.Parameters);
            return _repDDLlist.GetList(Common.Database.MAIN, query, parameters);
        }
    }
}
