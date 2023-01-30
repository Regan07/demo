using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using ProcessDrive.Libs.PDOData.Models;
using Dapper;
using Avalia.Urdal.DAL.ViewModels;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class ContactsController : ControllerBase
    {
        private readonly IDBRepository<Contact> _dBRepository;
        private readonly ISyncForIntegrations _syncForIntegrations;
        public ContactsController(IDBRepository<Contact> dBRepository,
            ISyncForIntegrations syncForIntegrations)
        {
            _dBRepository = dBRepository;
            _syncForIntegrations = syncForIntegrations;
        }

        [HttpGet]
        public async Task<IEnumerable<Contact>> Get()
        {
            var result = await _dBRepository.GetAll();
            return result.OrderBy(x =>x.FirstName).ToList();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Contact>> Get(int id)
        {
            var obj = await _dBRepository.GetById(id);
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
        [Route("get_by_customers")]
        public async Task<IEnumerable<Contact>> GetByCustomers(
            [FromBody] List<int> customer_ids)
        {
            var result = await _dBRepository.GetMultiple(x => customer_ids.Contains(x.Customer_Id));
            return result.OrderBy(x => x.FirstName).ToList();
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<Contact> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), query));
            return result;
        }

        [HttpPost]
        [Route("paginate_filter")]
        public async Task<PaginationResponse<ContactPaginationModel>> PaginateAndFilter(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            PaginationRequest paginationRequest)
        {
            int start = paginationRequest.page;
            int length = paginationRequest.rowsPerPage;
            int offset = (start * length) - length;
            if (offset < 0)
            {
                offset = 0;
            }

            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@search", paginationRequest.search);
            parameters.Add("@offset", offset);
            parameters.Add("@limit", paginationRequest.rowsPerPage);

            parameters.Add("@sortcolumn", paginationRequest.sortBy);
            parameters.Add("@order", paginationRequest.descending);

            PaginationResponse<ContactPaginationModel> contactPaginationResult = new PaginationResponse<ContactPaginationModel>();
            contactPaginationResult.items = await dBProcedureRepository.PaginateContacts(parameters);
            contactPaginationResult.total = contactPaginationResult.items != null && contactPaginationResult.items.Count() > 0 ? (int)contactPaginationResult.items.FirstOrDefault().Total : 0;
            return contactPaginationResult;
        }

        [HttpPost]
        public async Task<ActionResult<Contact>> Post(Contact obj)
        {
            var newObj = await _dBRepository.Add(obj);
            // for uni integration,doing save and update will change later - Akash
            newObj = await _syncForIntegrations.On_ContactCreate(newObj);
            // newObj = await _dBRepository.Update(newObj); // * Commented,We already update conacttable in syncCustomer, (#again if we do this, its set the unimicroID to 0)

            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Contact>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                var newObj = await _dBRepository.Update(obj, parameters);

                //sync to tripletex
                newObj = await _syncForIntegrations.On_ContactUpdate(newObj);
                
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                await _dBRepository.Delete(obj);

                await _syncForIntegrations.On_ContactDelete(obj);

                return true;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public async Task<ActionResult<bool>> DeleteMultiple(MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                var contacts = await _dBRepository.GetMultiple(x => ids.ids.Contains(x.Id));
                if (contacts != null && contacts.Count() > 0)
                {
                    foreach (var contact in contacts)
                    {
                        await _dBRepository.Delete(contact);
                        await _syncForIntegrations.On_ContactDelete(contact);
                    }
                   
                    return true;
                }   
                else
                {
                    return NotFound();
                }
            }
            else
            {
                return NotFound();
            }
        }
    }
}
