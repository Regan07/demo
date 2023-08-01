using AutoMapper;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Projections;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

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
        public async Task<IEnumerable<InvoiceHistoryView>> GetHistories(int invoice_id)
        {
            List<InvoiceHistoryView> result = new List<InvoiceHistoryView>();
            var records = await _dBRepository.GetMultiple(x => x.Invoice_Id == invoice_id);
            var descendingRecords = records.OrderByDescending(x => x.Modified_On).ToList();
            var customers = await _companyRepository.GetAllWithProjection<DTO_CustomerSimplifiedModel>();
            foreach (var item in descendingRecords)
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
        public async Task<ActionResult<InvoiceHistoryViewWrapper>> GetView(
            [FromServices] IDBRepository<InvoiceItemHistory> itemsRepository,
            [FromServices] IDBRepository<User> usersRepository,
            [FromServices] IDBRepository<Product> productsRepository,
            int id)
        {
            var invoice = await _dBRepository.GetById(id);
            if (invoice != null)
            {
                InvoiceHistoryViewWrapper view = new InvoiceHistoryViewWrapper();
                view.Invoice = _mapper.Map<InvoiceHistoryView>(invoice);
                if (invoice.Customer_Id != null)
                {
                    var customerObj = await _companyRepository.GetById(invoice.Customer_Id ?? 0);
                    if (customerObj != null)
                    {
                        view.Invoice.Customer_Name = customerObj.Name;
                    }
                }
                var userObj = await usersRepository.GetById(invoice.Our_Reference ?? 0);
                if (userObj != null)
                {
                    view.Invoice.Our_Refrence_Name = userObj.Name;
                }
                var items = await itemsRepository.GetMultiple(x => x.InvoiceHistory_Id == id);
                view.Items = new List<InvoiceItemHistoryView>();
                var products = await productsRepository.GetAllWithProjection<DTO_ProductSimplifiedModelWithName>();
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