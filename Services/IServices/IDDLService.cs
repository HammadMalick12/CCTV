using DTO.Core;
using Entities.Core;

namespace Services.IServices
{
    public interface IDDLService
    {
        IEnumerable<List_item> LoadData(DDLItemsDTO ddlDTO);
    }
}
