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

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class BudgetsController : ControllerBase
    {
        private readonly IDBRepository<Budget> _budgetsRepository;

        public BudgetsController(IDBRepository<Budget> budgetsRepository)
        {
            _budgetsRepository = budgetsRepository;
        }

        [HttpGet]
        [Route("get_view/{module}/{id}/{year}")]
        public async Task<BudgetViewModel> GetView(int module, int id, int year)
        {

            BudgetViewModel viewModel = new BudgetViewModel();

            if(module == (int)ModuleIdConstants.PROJECT)
            {
                var obj = await _budgetsRepository.GetSingle(x => x.ProjectId != null && x.ProjectId == id && x.Year == year);
                if(obj != null)
                {

                }
            }

            return viewModel;
        }
    }
}
