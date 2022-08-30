using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class InvoiceHistoriesController : ControllerBase
    {
        private readonly IDBRepository<InvoiceHistory> _dBRepository;
        private readonly IDBRepository<Customer> _companyRepository;
        private readonly IMapper _mapper;
        public InvoiceHistoriesController(IDBRepository<InvoiceHistory> dBRepository,
            IDBRepository<Customer> companyRepository,
            IMapper mapper)
        {
            _dBRepository = dBRepository;
            _companyRepository = companyRepository;
            _mapper = mapper;
        }

        [HttpGet]
        [Route("get_histories/{invoice_id}")]
        public ActionResult<List<InvoiceHistoryView>> GetHistories(int invoice_id)
        {
            List<InvoiceHistoryView> result = new List<InvoiceHistoryView>();
            var records = _dBRepository.GetMultiple(x => x.Invoice_Id == invoice_id).OrderByDescending(x => x.Modified_On).ToList();
            var customers = _companyRepository.GetAll();
            foreach (var item in records)
            {
                InvoiceHistoryView view = new InvoiceHistoryView();
                view = _mapper.Map<InvoiceHistoryView>(item);

                var customerObj = customers.FirstOrDefault(x => x.Id == item.Customer_Id);
                if (customerObj != null)
                {
                    view.Customer_Name = customerObj.Name;
                }
                result.Add(view);
            }
            return result;
        }

        [HttpGet]
        [Route("get_view/{id}")]
        public ActionResult<InvoiceHistoryViewWrapper> GetView(
            [FromServices] IDBRepository<InvoiceItemHistory> itemsRepository,
            [FromServices] IDBRepository<User> usersRepository,
            [FromServices] IDBRepository<Product> productsRepository,
            int id)
        {
            var invoice = _dBRepository.GetSingle(x => x.Id == id);
            if (invoice != null)
            {
                InvoiceHistoryViewWrapper view = new InvoiceHistoryViewWrapper();
                view.Invoice = _mapper.Map<InvoiceHistoryView>(invoice);
                var customerObj = _companyRepository.GetSingle(x => x.Id == invoice.Customer_Id);
                if (customerObj != null)
                {
                    view.Invoice.Customer_Name = customerObj.Name;
                }
                var userObj = usersRepository.GetSingle(x => x.Id == invoice.Our_Reference);
                if (userObj != null)
                {
                    view.Invoice.Our_Refrence_Name = userObj.Name;
                }
                var items = itemsRepository.GetMultiple(x => x.InvoiceHistory_Id == id);
                view.Items = new List<InvoiceItemHistoryView>();
                var products = productsRepository.GetAll();
                foreach (var item in items)
                {
                    var itemView = _mapper.Map<InvoiceItemHistoryView>(item);
                    var productObj = products.FirstOrDefault(x => x.Id == item.Product_Id);
                    if (productObj != null)
                    {
                        itemView.Product_Number = productObj.Number;
                        itemView.Product_Name = productObj.Name;
                    }
                    view.Items.Add(itemView);
                }

                return view;
            }
            else
            {
                return NotFound();
            }
        }
    }
}