using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models.WebPage;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Net;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    public class MenusController : Controller
    {
        private readonly IDBRepository<WebPage> _webPageDb;
        private readonly IAuthServices _authServices;
        public MenusController(IDBRepository<WebPage> webPageDb, IAuthServices authServices)
        {
            _authServices = authServices;
            _webPageDb = webPageDb;
        }
        [HttpPost]
        public async Task<ActionResult<ResultBase>> Post(WebPageModel request)
        {
            try
            {
                if (request.WebPageId != 0)
                {
                    var _existingRecord = await _webPageDb.GetById(request.WebPageId);

                    if (!string.IsNullOrEmpty(request.Name_EN))
                    {
                        _existingRecord.Name_EN = request.Name_EN;
                    }
                    if (!string.IsNullOrEmpty(request.Name_NO))
                    {
                        _existingRecord.Name_NO = request.Name_NO;
                    }
                    if (!string.IsNullOrEmpty(request.Name_PO))
                    {
                        _existingRecord.Name_PO = request.Name_PO;
                    }
                    if (!string.IsNullOrEmpty(request.Name_SW))
                    {
                        _existingRecord.Name_SW = request.Name_SW;
                    }
                    if (_existingRecord.Order_No != request.Order_No)
                    {
                        _existingRecord.Order_No = request.Order_No;
                    }
                    //if (!string.IsNullOrEmpty(request.Icon))
                    //{
                    //    _existingRecord.Icon = request.Icon;
                    //}
                    await _webPageDb.Update(_existingRecord);
                }

                return new ResultBase { status = true, errorCode = (int)HttpStatusCode.OK };
            }
            catch (Exception ex)
            {

                return new ResultBase { status = false, errorCode = (int)HttpStatusCode.BadRequest, errorMessage = ex.Message };
            }
        }
    }
}
