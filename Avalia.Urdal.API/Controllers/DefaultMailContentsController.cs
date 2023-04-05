using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class DefaultMailContentsController : ControllerBase
    {

        private readonly IDBRepository<DefaultMailContent> _commonManipulations;
        private readonly IDBRepository<Offer> _offerRepository;
        private readonly IDBRepository<Order> _orderRepository;
        private readonly IDBRepository<Customer> _customerRepository;
        private readonly IDBRepository<WarehouseOrder> _warehouseOrderRepository;
        private readonly IDBRepository<Invoice> _invoiceRepository;

        private readonly IModuleFolderServices _moduleFolderServices;
        public DefaultMailContentsController(IDBRepository<DefaultMailContent> commonManipulations,
            IDBRepository<Offer> offerRepository,
            IDBRepository<Order> orderRepository,
            IDBRepository<Customer> customerRepository,
            IDBRepository<WarehouseOrder> warehouseOrderRepository,
            IDBRepository<Invoice> invoiceRepository,
            IModuleFolderServices moduleFolderServices
            )
        {
            _commonManipulations = commonManipulations;
            _offerRepository = offerRepository;
            _orderRepository = orderRepository;
            _customerRepository = customerRepository;
            _warehouseOrderRepository = warehouseOrderRepository;
            _invoiceRepository = invoiceRepository;
            _moduleFolderServices = moduleFolderServices;
        }

        [HttpGet]
        public async Task<IEnumerable<DefaultMailContent>> Get()
        {
            var result = await _commonManipulations.GetAll();
            return result;
        }

        [HttpGet("{action}")]
        public async Task<ActionResult<DefaultMailContent>> Get(string action)
        {
            var obj = await _commonManipulations.GetSingle(x => x.Action.Equals(action));
            if (obj != null)
            {
                return obj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<DefaultMailContent> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<DefaultMailContent>> Post(DefaultMailContent obj)
        {
            var existingObj = await _commonManipulations.GetSingle(x => x.Action.Equals(obj.Action));
            if(existingObj != null)
            {
                obj.Id = existingObj.Id;
                return await _commonManipulations.Update(obj);
            }
            else
            {
                var newObj = await _commonManipulations.Add(obj);
                return newObj;
            }   
        }

        [HttpPost]
        [Route("bulk_update")]
        public async Task<ActionResult<bool>> BulkUpdate(List<DefaultMailContent> defaultMailContents)
        {
            var updated = false;
            if(defaultMailContents != null && defaultMailContents.Count > 0)
            {
                foreach(var obj in defaultMailContents)
                {
                    var existingObj = await _commonManipulations.GetSingle(x => x.Action.Equals(obj.Action));
                    if (existingObj != null)
                    {
                        obj.Id = existingObj.Id;
                        await _commonManipulations.Update(obj);
                    }
                    else
                    {
                        var newObj = await _commonManipulations.Add(obj);
                    }
                }
                updated= true;
            }
            return updated;
        }

        [HttpPost]
        [Route("get_body_content")]
        public async Task<ActionResult<string>> GetBodyContent(MailContentGetModel obj)
        {
            var body = string.Empty;
            if (obj != null) {
                var defaultMailContent = await _commonManipulations.GetSingle(x => x.Action.Equals(obj.Action));
                var standardFooter = await _commonManipulations.GetSingle(x => x.Action.Equals(Constants.STANDARD_FOOTER));
                var standardFooterContent = standardFooter != null ? standardFooter.Content : string.Empty;
                if (defaultMailContent != null)
                {
                    body = defaultMailContent.Content;
                    var moduleFields = _moduleFolderServices.GetModuleFieldsByModule(obj.Module);
                    if (moduleFields != null && moduleFields.Count > 0)
                    {
                        /*Replace placeholders by values for modules*/
                        Dictionary<string, object> moduleFieldValues = new Dictionary<string, object>();
                        switch (obj.Module)
                        {
                            case 1:
                                moduleFieldValues = await _moduleFolderServices.GetSharepointModuleFieldValues(obj.Module, obj.RecordId, new Dictionary<string, string>());
                                break;
                            case 4:
                                moduleFieldValues = await _moduleFolderServices.GetSharepointModuleFieldValues(obj.Module, obj.RecordId, new Dictionary<string, string>());
                                break;
                            case 16:
                                var invoiceObj = await _invoiceRepository.GetSingle(x => x.Id == obj.RecordId);
                                if (invoiceObj != null)
                                { }
                                break;
                            case 17:
                                var warehouseOrderObj = await _warehouseOrderRepository.GetSingle(x => x.Id == obj.RecordId);
                                if (warehouseOrderObj != null)
                                { }
                                break;
                        }
                        foreach(var moduleField in moduleFields)
                        {
                            string placeholder = "{" + moduleField.Name + "}";
                            if (body.Contains(placeholder))
                            {
                                var keyValuePair = moduleFieldValues.FirstOrDefault(x => x.Key == moduleField.Name);
                                body = body.Replace(placeholder, keyValuePair.Value != null ? keyValuePair.Value.ToString() : "");
                            }
                        }
                    }
                    string footerPlaceholder = "{" + Constants.STANDARD_FOOTER + "}";
                    if (body.Contains(footerPlaceholder))
                    {
                        body = body.Replace(footerPlaceholder, standardFooterContent);
                    }

                }
                else return NotFound();
            }
            return body;
        }

    }
}
