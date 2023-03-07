using Microsoft.AspNetCore.Authentication.JwtBearer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class OrderPriceRequestsController : ControllerBase
    {

        private readonly IDBRepository<OrderPriceRequest> _orderPriceRequestsRepository;
        private readonly IMapper _mapper;

        public OrderPriceRequestsController(IDBRepository<OrderPriceRequest> orderPriceRequestsRepository,
            IMapper mapper)
        {
            _orderPriceRequestsRepository = orderPriceRequestsRepository;
            _mapper = mapper;
        }

        [HttpGet]
        [Route("get_price_requests/{order_id}/{orderline_id}")]
        public async Task<List<OrderPriceRequestViewModel>> GetPriceRequests(
            [FromServices] IDBRepository<Customer> _customersRepository,
            [FromServices] IDBRepository<Contact> _contactsRepository,
            int order_id, int orderline_id)
        {
            var requests = await _orderPriceRequestsRepository.GetMultiple(x => x.OrderId == order_id);
            List<OrderPriceRequestViewModel> result = new List<OrderPriceRequestViewModel>();
            var allCustomers = await _customersRepository.GetAll();
            var allContacts = await _contactsRepository.GetAll();

            foreach (var item in requests)
            {
                if(!string.IsNullOrEmpty(item.SelectedOrderlineIds))
                {
                    var orderLineIds = JsonConvert.DeserializeObject<List<int>>(item.SelectedOrderlineIds);
                    if(orderLineIds.Contains(orderline_id))
                    {
                        var viewModel = _mapper.Map<OrderPriceRequestViewModel>(item);

                        var customerObj = allCustomers.FirstOrDefault(x => x.Id == viewModel.SupplierId);
                        if(customerObj != null)
                        {
                            viewModel.SupplierName = customerObj.Name;
                            viewModel.SupplierLanguage = customerObj.Language;
                        }

                        if(!string.IsNullOrEmpty(item.ContactIds))
                        {
                            var contactIds = JsonConvert.DeserializeObject<List<int>>(item.ContactIds);
                            if(contactIds != null && contactIds.Count > 0)
                            {
                                var contacts = allContacts.Where(x => contactIds.Contains(x.Id));
                                viewModel.SupplierContacts = contacts;
                            }
                        }
                        result.Add(viewModel);
                    }
                }
            }
            return result;
        }
    }
}
