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

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class BudgetsController : ControllerBase
    {
        private readonly IDBRepository<Budget> _budgetsRepository;
        private readonly IMapper _mapper;

        public BudgetsController(IDBRepository<Budget> budgetsRepository,
            IMapper mapper)
        {
            _budgetsRepository = budgetsRepository;
            _mapper = mapper;
    }

        [HttpGet]
        [Route("get_view/{module}/{id}/{year}")]
        public async Task<BudgetViewModel> GetView(
            [FromServices] IDBRepository<Invoice> invoicesRepository,
            [FromServices] IDBRepository<Order> ordersRepository,
            [FromServices] IDBRepository<User> usersRepository,
            int module, int id, int year)
        {

            BudgetViewModel viewModel = new BudgetViewModel();

            if(module == (int)ModuleIdConstants.PROJECT)
            {
                var obj = await _budgetsRepository.GetSingle(x => x.ProjectId != null && x.ProjectId == id && x.Year == year);
                if(obj != null)
                {
                    viewModel = _mapper.Map<BudgetViewModel>(obj);

                    var orders = await ordersRepository.GetMultiple(x =>x.Project_Id != null && x.Project_Id == id);
                    if(orders != null && orders.Count() > 0)
                    {
                        var orderIds = orders.Select(x => x.Id);
                        var invoices = await invoicesRepository.GetMultiple(x => orderIds.Contains(x.Order_Id));
                        if(invoices != null && invoices.Count() > 0)
                        {
                            DateTime startDate = DateTime.Now;
                            DateTime endDate = DateTime.Now;
                            //calculate Q1 invoices 
                            {
                                CommonHelper.SetQuarterDates("Q1", year, out startDate, out endDate);
                                var currentQuarterInvoices = invoices.Where(x => x.Invoice_Date != null && x.Invoice_Date >= startDate && x.Invoice_Date <= endDate);
                                if(currentQuarterInvoices != null && currentQuarterInvoices.Count() > 0)
                                {
                                    viewModel.Quarter1_TotalInvoiceExVat = currentQuarterInvoices.Sum(x => x.Total_Sum ?? 0);
                                }
                            }
                            //calculate Q2 invoices 
                            {
                                CommonHelper.SetQuarterDates("Q2", year, out startDate, out endDate);
                                var currentQuarterInvoices = invoices.Where(x => x.Invoice_Date != null && x.Invoice_Date >= startDate && x.Invoice_Date <= endDate);
                                if (currentQuarterInvoices != null && currentQuarterInvoices.Count() > 0)
                                {
                                    viewModel.Quarter2_TotalInvoiceExVat = currentQuarterInvoices.Sum(x => x.Total_Sum ?? 0);
                                }
                            }
                            //calculate Q3 invoices 
                            {
                                CommonHelper.SetQuarterDates("Q3", year, out startDate, out endDate);
                                var currentQuarterInvoices = invoices.Where(x => x.Invoice_Date != null && x.Invoice_Date >= startDate && x.Invoice_Date <= endDate);
                                if (currentQuarterInvoices != null && currentQuarterInvoices.Count() > 0)
                                {
                                    viewModel.Quarter3_TotalInvoiceExVat = currentQuarterInvoices.Sum(x => x.Total_Sum ?? 0);
                                }
                            }
                            //calculate Q4 invoices 
                            {
                                CommonHelper.SetQuarterDates("Q4", year, out startDate, out endDate);
                                var currentQuarterInvoices = invoices.Where(x => x.Invoice_Date != null && x.Invoice_Date >= startDate && x.Invoice_Date <= endDate);
                                if (currentQuarterInvoices != null && currentQuarterInvoices.Count() > 0)
                                {
                                    viewModel.Quarter4_TotalInvoiceExVat = currentQuarterInvoices.Sum(x => x.Total_Sum ?? 0);
                                }
                            }
                        }
                    }
                    
                }
            }

            if(viewModel.UpdatedBy != null)
            {
                var userObj = await usersRepository.GetById((int)viewModel.UpdatedBy);
                if(userObj != null)
                {
                    viewModel.UpdatedBy_Username = userObj.Name;
                }
            }

            return viewModel;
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
    }
}
