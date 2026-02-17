using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO;
using Dapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.API.Helpers;
using Newtonsoft.Json;
using System.IO;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.Interface;
using Avalia.Urdal.DTO.Projections;
using System.Net.Http.Headers;
using OfficeOpenXml;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class ContactsController : ControllerBase
    {
        private readonly IDBRepository<Contact> _dBRepository;
        private readonly IDBRepository<Customer> _customerRepo;
        private readonly IDBRepository<DAL.Models.Translation> _translationRepository;
        private readonly ISyncForIntegrations _syncForIntegrations;
        private readonly IContactServices _contactServices;
        private readonly IAuthServices _authServices;
        public ContactsController(IDBRepository<Contact> dBRepository,
            IDBRepository<Customer> customerRepo,
            IDBRepository<DAL.Models.Translation> translationRepository,
            ISyncForIntegrations syncForIntegrations,
            IAuthServices authServices,
            IContactServices contactServices)
        {
            _dBRepository = dBRepository;
            _customerRepo = customerRepo;
            _syncForIntegrations = syncForIntegrations;
            _contactServices = contactServices;
            _authServices = authServices;
            _translationRepository = translationRepository;
        }


        [PublicEndpoint]
        [HttpGet]
        public async Task<IEnumerable<Contact>> Get()
        {
            var result = await _dBRepository.GetAll();
            return result.OrderBy(x => x.FirstName).ToList();
        }

        [PublicEndpoint]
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

        [PublicEndpoint]
        [HttpPost]
        [Route("get_by_customers")]
        public async Task<IEnumerable<Contact>> GetByCustomers(
            [FromBody] List<int> customer_ids)
        {
            var result = await _dBRepository.GetMultiple(x => customer_ids.Contains(x.Customer_Id));
            return result.OrderBy(x => x.FirstName).ToList();
        }

        [PublicEndpoint]
        [HttpGet]
        [Route("get_by_equipment_building/{equipment_id}")]
        public async Task<IEnumerable<Contact>> GetByEquipmentBuilding(
            [FromServices] IDBRepository<Equipment> equipmentRepo, int equipment_id)
        {
            var equipmentObj = await equipmentRepo.GetById(equipment_id);
            var contacts = new List<Contact>();
            if (equipmentObj != null && equipmentObj.Customer_Id != null && equipmentObj.Customer_Id > 0)
            {
                var allContacts = await _dBRepository.GetMultiple(x => x.Customer_Id == equipmentObj.Customer_Id);
                if (equipmentObj.Building_Id != null && equipmentObj.Building_Id > 0)
                {
                    contacts = allContacts.Where(x => !string.IsNullOrEmpty(x.Building_Ids) && JsonConvert.DeserializeObject<List<int>>(x.Building_Ids).Contains(equipmentObj.Building_Id ?? 0)).ToList();
                }

                if (!contacts.Any())
                {
                    contacts = allContacts.ToList();
                }
            }

            return contacts;
        }

        [PublicEndpoint]
        [HttpPost]
        [Route("copy_contacts_another_customer/{customer_id}")]
        public async Task<ActionResult<bool>> CopyContactsToAnotherCustomer(
            [FromServices] IDBRepository<Customer> customerRepo,
            [FromBody] List<int> contact_ids, int customer_id)
        {
            var customerObj = await customerRepo.GetById(customer_id);
            if (customerObj == null)
            {
                throw new Exception("Customer not found...");
            }

            if (contact_ids != null && contact_ids.Any())
            {
                var contacts = await _dBRepository.GetMultiple(x => contact_ids.Contains(x.Id));
                if (contacts != null && contacts.Any())
                {
                    var existingContacts = await _dBRepository.GetMultiple(x => x.Customer_Id == customerObj.Id);
                    foreach (var contact in contacts) 
                    {
                        var sameEmailContactAlreadyExists = false;
                        if (!string.IsNullOrEmpty(contact.Email) && existingContacts != null && existingContacts.Any())
                        {
                            sameEmailContactAlreadyExists = existingContacts.Any(x => !string.IsNullOrEmpty(x.Email) && x.Email == contact.Email);
                        }

                        if (contact.Customer_Id != customer_id && !sameEmailContactAlreadyExists) // avoid duplications
                        {
                            var clonedContact = CommonHelper.Clone(contact);
                            clonedContact.Id = 0;
                            clonedContact.Customer_Id = customer_id;

                            clonedContact = await _dBRepository.Add(clonedContact);
                        }
                    }
                }
            }


            return true;
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<Contact> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        [Route("paginate_filter")]
        public async Task<PaginationResponse<ContactPaginationModel>> PaginateAndFilter(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            ContactPaginationRequest paginationRequest)
        {
            DynamicParameters parameters = constructPaginationParams(paginationRequest);

            PaginationResponse<ContactPaginationModel> contactPaginationResult = new PaginationResponse<ContactPaginationModel>();
            contactPaginationResult.items = await dBProcedureRepository.PaginateContacts(parameters);
            contactPaginationResult.total = contactPaginationResult.items != null && contactPaginationResult.items.Count() > 0 ? (int)contactPaginationResult.items.FirstOrDefault().Total : 0;
            return contactPaginationResult;
        }

        private DynamicParameters constructPaginationParams(ContactPaginationRequest paginationRequest)
        {
            int start = paginationRequest.page;

            int rowsPerPage = paginationRequest.rowsPerPage;

            if (rowsPerPage <= 0) rowsPerPage = Int32.MaxValue - 1;

            int offset = (start * rowsPerPage) - rowsPerPage;
            if (offset < 0)
            {
                offset = 0;
            }

            if (paginationRequest.SyncStatus == null)
            {
                paginationRequest.SyncStatus = string.Empty;
            }

            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@search", paginationRequest.search);
            parameters.Add("@offset", offset);
            parameters.Add("@limit", rowsPerPage + 1);

            parameters.Add("@sortcolumn", paginationRequest.sortBy);
            parameters.Add("@order", paginationRequest.descending);
            parameters.Add("@syncStatus", paginationRequest.SyncStatus);

            var ids = string.Empty;
            if (paginationRequest.Ids != null && paginationRequest.Ids.Count > 0)
            {
                ids = JsonConvert.SerializeObject(paginationRequest.Ids);
            }
            parameters.Add("@ids", ids);


            return parameters;
        }


        [PublicEndpoint]
        [HttpPost]
        public async Task<ActionResult<Contact>> Post(Contact obj, [FromServices] IDBRepository<Customer> customerRepo)
        {
            if (obj.IsMain == true)
            {
                var currentCustomerContacts = await _dBRepository.GetMultiple(x => x.Customer_Id == obj.Customer_Id);
                if (currentCustomerContacts != null && currentCustomerContacts.Any())
                {
                    foreach (var contact in currentCustomerContacts)
                    {
                        if (contact.IsMain == true)
                        {
                            contact.IsMain = false;
                            await _dBRepository.Update(contact);
                        }
                    }
                }
                var customerDetail = await customerRepo.GetSingle(x => x.Name == obj.FirstName);
                if (customerDetail != null)
                {
                    customerDetail.Email = obj.Email;
                    customerDetail.Name = obj.FirstName;
                    customerDetail.Phone = obj.MobilePhone;
                    customerDetail.Phone_Dialcode = obj.Phone_Dialcode;
                    var newCustomerDetail = await customerRepo.Update(customerDetail);
                }
            }
            var newObj = await _dBRepository.Add(obj);
            newObj = await _syncForIntegrations.On_ContactCreate(newObj);

            newObj.MobilePhone = CommonHelper.RemoveEmptySpacesFromPhone(newObj.MobilePhone);
            newObj.Telephone = CommonHelper.RemoveEmptySpacesFromPhone(newObj.Telephone);

            newObj = await _dBRepository.Update(newObj);

            if (newObj.AllowCustomerPortalAccess != null && (bool)newObj.AllowCustomerPortalAccess)
            {
                await _contactServices.CreateOrUpdateCustomerPortalUser(newObj);
            }

            await _contactServices.UpdateDefaultListItem(newObj);

            return newObj;
        }

        [PublicEndpoint]
        [HttpPut("{id}")]
        public async Task<ActionResult<Contact>> Put(int id, Contact contactObj, [FromServices] IDBRepository<Customer> customerRepo)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {

                contactObj.MobilePhone = CommonHelper.RemoveEmptySpacesFromPhone(contactObj.MobilePhone);
                contactObj.Telephone = CommonHelper.RemoveEmptySpacesFromPhone(contactObj.Telephone);

                var newObj = await _dBRepository.Update(contactObj);

                await _contactServices.UpdateDefaultListItem(newObj);

                var customerObj = await customerRepo.GetSingle(x => x.Name == (newObj.FirstName + " " +newObj.LastName));
                if (customerObj != null && customerObj.IsPrivateCustomer == true)
                {
                    customerObj.Email = newObj.Email;
                    customerObj.Name = newObj.FirstName+ " " +newObj.LastName;
                    customerObj.Phone = newObj.MobilePhone;
                    customerObj.Phone_Dialcode = newObj.Phone_Dialcode;
                    await customerRepo.Update(customerObj);
                }
                //sync to tripletex
                newObj = await _syncForIntegrations.On_ContactUpdate(newObj);
                if ((obj.AllowCustomerPortalAccess != null && (bool)obj.AllowCustomerPortalAccess) && (contactObj.AllowCustomerPortalAccess == null || !(bool)contactObj.AllowCustomerPortalAccess))
                {
                    await _contactServices.RemoveCustomerPortalAccess(newObj);
                }
                else if (newObj.AllowCustomerPortalAccess != null && (bool)newObj.AllowCustomerPortalAccess)
                {
                    await _contactServices.CreateOrUpdateCustomerPortalUser(newObj);
                }
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("bulk_sync_for_visma_lakks")]
        public async Task<VismaContactSyncStatus> BulkSyncForVismaLakks(
            [FromServices] ISyncForIntegrations syncForIntegration,
            [FromServices] IVismaLakksServices vismaLakksServices,
            [FromServices] IVismaLakksHangfireServices vismaLakksHangfireServices,
            [FromServices] IAuthServices authServices,
            [FromBody] List<int> contact_ids, string status)
        {
            VismaContactSyncStatus vismaContactSyncStatus = new VismaContactSyncStatus();
            if (contact_ids != null && contact_ids.Any())
            {
                var _enabledIntegrations = await syncForIntegration.GetEnabledIntegrations();
                var contacts = await _dBRepository.GetMultiple(x => contact_ids.Contains(x.Id));
                if(contacts != null && contacts.Count() > 0)
                {
                    if (status == Constants.VISMA_LAKKS_CONTACT_SYNC_STATUS_APPROVED)
                    {
                        if(contacts.Count() <= 10)
                        {   
                            //if only <= 10 records were selected, then sync them directly
                            vismaContactSyncStatus = await vismaLakksServices.SyncContacts(contacts.ToList());
                            vismaContactSyncStatus.Status = "ok";
                        }
                        else
                        {
                            //if more than 10 records were selected then process the sync in background
                            vismaContactSyncStatus.Status = "inprogress";
                            new Hangfire.BackgroundJobClient().Create(
                                Hangfire.Common.Job.FromExpression(() => vismaLakksHangfireServices.SyncContactsFromHangfire(authServices.GetDomain(), authServices.GetUserId(), contact_ids)),
                                new Hangfire.States.EnqueuedState("low")
                            );
                        }
                    }
                    else
                    {
                        vismaContactSyncStatus.Status = "ok";
                        foreach (var item in contacts)
                        {
                            item.SyncStatus = status;
                            await _dBRepository.Update(item);
                        }
                    }
                }
                
            }
            return vismaContactSyncStatus;
        }

        [HttpGet]
        [Route("get_shopify_email_duplicates/{customerId}")]
        public async Task<List<ContactDuplicateEmail>> GetShopifyEmailDuplicates(int customerId)
        {
            return await _contactServices.GetCustomerContactEmailDuplicates(customerId);
        }

        [HttpPost]
        [Route("export")]
        public async Task<string> ExportXlsx(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            ContactPaginationRequest paginationRequest)
        {

            // to get all the records
            paginationRequest.rowsPerPage = 0;
            paginationRequest.page = 1;

            var parameters = constructPaginationParams(paginationRequest);
            var items = await dBProcedureRepository.PaginateContacts(parameters);

            var filePath = await _contactServices.ExportAsXlsx(items);
            return Path.GetFileName(filePath);
        }

        [HttpPost, DisableRequestSizeLimit]
        [Route("import_from_excel")]
        public async Task<ActionResult<bool>> ImportExcel()
        {
            var files = Request.Form.Files;
            if (files != null && files.Count > 0)
            {
                for (int i = 0; i < files.Count; i++)
                {
                    var file = files[i];
                    string storagePath = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
                    if (!Directory.Exists(storagePath))
                    {
                        Directory.CreateDirectory(storagePath);
                    }
                    if (file.Length > 0)
                    {
                        string fileName = ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Trim('"');
                        string newFileName = Guid.NewGuid() + Path.GetExtension(fileName);
                        string fullPath = Path.Combine(storagePath, newFileName);
                        using (var stream = new FileStream(fullPath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }

                        await _contactServices.ImportContactsFromExcel(fullPath);
                    }
                }
            }
            return true;
        }

        [PublicEndpoint]
        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                await deleteContactAndReladRecords(obj);

                return true;
            }
            else
            {
                return NotFound();
            }
        }

        [PublicEndpoint]
        [HttpDelete]
        [Route("delete_multiple")]
        public async Task<ActionResult<bool>> DeleteMultiple(MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                var contacts = await _dBRepository.GetMultiple(x => ids.ids.Contains(x.Id));
                if (contacts != null && contacts.Any())
                {
                    foreach (var contact in contacts)
                    {
                        await deleteContactAndReladRecords(contact);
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

        private async Task<bool> deleteContactAndReladRecords(Contact contact) 
        {
            var customer = await _customerRepo.GetById(contact.Customer_Id);
            if (customer != null && customer.IsPrivateCustomer == true && (customer.PrivateContactId ?? 0) == contact.Id)
            {
                throw new Exception("Cannot delete this contact linked to a private customer!");
            };
            
            await _dBRepository.Delete(contact);
            await _contactServices.RemoveCustomerPortalAccess(contact);
            await _syncForIntegrations.On_ContactDelete(contact);

            return true;
        }

        [HttpPut]
        [Route("update_specific_properties/{id}")]
        public async Task<ActionResult<Contact>> UpdateSpecific(int id, Dictionary<string, object> parameters)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                var newObj = await _dBRepository.Update(obj, parameters);
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }
    }
}
