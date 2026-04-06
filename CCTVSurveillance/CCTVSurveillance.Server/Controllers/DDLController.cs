using Common.Helper;
using DTO.Core;
using Microsoft.AspNetCore.Mvc;
using Services.IServices;

namespace CCTVSurveillance.Server.Controllers
{
    [Route("api/ddl/")]
    [ApiController]
    public class DDLController : Controller
    {
        private IDDLService _ddlService;
        public DDLController(IDDLService ddlService)
        {
            _ddlService = ddlService;
        }

        [HttpPost("loadItems")]
        public IActionResult GetDDLItems(DDLItemsDTO ddlDTO)
        {
            Result result = new Result(true);
            try
            {
                result.Data = _ddlService.LoadData(ddlDTO);
            }
            catch (Exception exc)
            {
                result.Success = false;
                result.Message = exc.Message;
            }
            return Json(result);
        }
    }
}
