using Avalia.Urdal.API.Filters;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class BoligmappaFileUploadHistoryController : ControllerBase
    {

        private readonly IDBRepository<BoligmappaFileUploadHistory> _commonManipulations;
        public BoligmappaFileUploadHistoryController(IDBRepository<BoligmappaFileUploadHistory> commonManipulations)
        {
            _commonManipulations = commonManipulations;
        }



        [HttpGet]
        [Route("check_file_exists_on_boligmappa")]
        public async Task<ActionResult<bool>> Get(int orderId, string filePath, string boligmappaNumber)
        {
            var obj = await _commonManipulations.GetSingle(x => x.OrderId == orderId && x.FilePath == filePath && x.BoligmappaNumber == boligmappaNumber);
            if (obj != null)
            {
                return true;
            }
            return false;
        }
    }
}
