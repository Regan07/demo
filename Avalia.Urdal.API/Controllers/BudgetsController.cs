using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Avalia.Urdal.API.Filters;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Avalia.Urdal.DAL.ViewModels;
using Microsoft.AspNetCore.Http;
using System.Net.Http.Headers;
using AutoMapper;
using Avalia.Urdal.DTO.Charts;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class BudgetsController : ControllerBase
    {
        private readonly IDBRepository<Budget> _budgetsRepository;
        private readonly IBudgetServices _budgetServices;

        public BudgetsController(IDBRepository<Budget> budgetsRepository,
            IBudgetServices budgetServices)
        {
            _budgetsRepository = budgetsRepository;
            _budgetServices = budgetServices;
    }

        [HttpGet]
        [Route("get_view/{module}/{id}/{year}")]
        public async Task<BudgetViewModel> GetView(
            [FromServices] IDBRepository<Invoice> invoicesRepository,
            [FromServices] IDBRepository<Order> ordersRepository,
            [FromServices] IDBRepository<User> usersRepository,
            int module, int id, int year)
        {
            return await _budgetServices.GetView(module, id, year);
        }

        [HttpPost]
        [Route("save/{module}/{id}/{year}")]
        public async Task<Budget> Save(
            [FromServices] IAuthServices authServices,
            int module, int id, int year, Budget model)
        {
            model.UpdatedBy = authServices.GetUserId();
            model.UpdatedOn = DateTime.Now;
            if (module == (int)ModuleIdConstants.PROJECT)
            {
                var obj = await _budgetsRepository.GetSingle(x => x.ProjectId != null && x.ProjectId == id && x.Year == year);
                if (obj != null)
                {
                    
                    model.Id = obj.Id;
                    return await _budgetsRepository.Update(model);
                }
                else
                {
                    model.ProjectId = id;
                    model.Year = year;
                    return await _budgetsRepository.Add(model);
                }
            }
            return null;
        }

        [HttpGet]
        [Route("get_dashboard_data/{module}/{id}/{year}")]
        public async Task<Budget_ChartJsonData> GetDashboardData(int module, int id, int year)
        {
            return await _budgetServices.GetDashboardData(module, id, year);
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
           [FromServices] ITenantProvider tenantProvider,
           [FromServices] IPDOData<Budget> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), query));
            return result;
        }
    }
}
