using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interface;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Project;
using Avalia.Urdal.DTO.Projections;
using Dapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using Shark.PdfConvert;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using StackExchange.Redis;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectsController : ControllerBase
    {
        private readonly IDBRepository<Project> _dBRepository;
        private readonly IDBRepository<User> _usersRepository;
        private readonly IDBRepository<CustomerEearningAndDiscount> _customerEarningAndDiscountRepository;
        private readonly IDBRepository<ProjectEarningAndDiscount> _projectEarningAndDiscountRepository;
        private readonly IDBRepository<CustomerFixedPricing> _customerFixedPricingRepository;
        private readonly IDBRepository<ProjectFixedPricing> _projectFixedPricingRepository;
        private readonly IModuleFolderServices _sharePointFolderServices;
        private readonly ISyncForIntegrations _syncForIntegrations;
        private readonly IOrderServices _orderServices;
        private readonly IConfiguration _configuration;

        private readonly IAuthServices _authServices;
        private int userId = 0;
        public ProjectsController(
            IDBRepository<Project> project,
            IDBRepository<User> usersRepository,
            IDBRepository<CustomerEearningAndDiscount> customerEarningAndDiscountRepository,
            IDBRepository<ProjectEarningAndDiscount> projectEarningAndDiscountRepository,
            IDBRepository<CustomerFixedPricing> customerFixedPricingRepository,
             IDBRepository<ProjectFixedPricing> projectFixedPricingRepository,
            IAuthServices authServices,
            IModuleFolderServices sharePointFolderServices,
            ISyncForIntegrations syncForIntegrations,
            IOrderServices orderServices,
            IConfiguration configuration
            )
        {
            _dBRepository = project;
            _usersRepository = usersRepository;
            _projectEarningAndDiscountRepository = projectEarningAndDiscountRepository;
            _customerEarningAndDiscountRepository = customerEarningAndDiscountRepository;
            _customerFixedPricingRepository = customerFixedPricingRepository;
            _projectFixedPricingRepository = projectFixedPricingRepository;
            _authServices = authServices;
            _sharePointFolderServices = sharePointFolderServices;
            _syncForIntegrations = syncForIntegrations;
            _orderServices = orderServices;
            userId = _authServices.GetUserId();
            _configuration = configuration;
        }

        [HttpGet]
        public async Task<IEnumerable<Project>> Get()
        {
            var list = await _dBRepository.GetAll();
            return list.OrderBy(x => x.Name);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Project>> Get(int id)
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
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<Project> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        [Route("paginate_filter")]
        public async Task<ActionResult<PaginationResponse<ProjectPaginationModel>>> PaginateAndFilter([FromServices] IDBProcedureRepository dBProcedureRepository,
                                                                                                       ProjectPaginationRequest paginationRequest)
        {
            int start = 0;
            int length = 10;
            string searchTerm = string.Empty;

            int sortOrder = 0;//0 - ASC , 1 - DESC
            if (paginationRequest.descending)
            {
                sortOrder = 1;
            }

            start = paginationRequest.page;
            length = paginationRequest.rowsPerPage;

            if (!string.IsNullOrEmpty(paginationRequest.search))
            {
                searchTerm = paginationRequest.search;
            }

            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@customerid", paginationRequest.CustomerId);
            parameters.Add("@projectleadid", paginationRequest.ProjectLeadId);
            parameters.Add("@search", searchTerm);

            string responsible = string.Empty;
            if (paginationRequest.ResponsibleId != null && paginationRequest.ResponsibleId.Count > 0)
            {
                responsible = string.Join(",", paginationRequest.ResponsibleId);
            }
            parameters.Add("@responsibleid", responsible);
            //   parameters.Add("@typeid", paginationRequest.TypeId);

            //restrict controlled & invoiced status orders to technician
            // var userObj = await _usersRepository.GetById(userId);
            /*if (paginationRequest.CustomerId == 0 &&
                (paginationRequest.Status == null || paginationRequest.Status.Count == 0)
                && userObj != null && userObj.Role_Id == Constants.USER_ROLE_TECHNICIAN)
            {
                if (paginationRequest.Status == null)
                {
                    paginationRequest.Status = new List<int>();
                }
                paginationRequest.Status.Add(Constants.CUSTOMER_ORDER_STATUS_TO_BE_ASSIGNED);
                paginationRequest.Status.Add(Constants.CUSTOMER_ORDER_STATUS_ON_GOING);
                paginationRequest.Status.Add(Constants.CUSTOMER_ORDER_STATUS_COMPLETED);
            }*/

            string status = string.Empty;
            if (paginationRequest.Status != null && paginationRequest.Status.Count > 0)
            {
                status = string.Join(",", paginationRequest.Status.Select(x => x.ToString()));
            }
            parameters.Add("@status", status);

            PaginationResponse<ProjectPaginationModel> orderPaginationResult = new PaginationResponse<ProjectPaginationModel>();

            if (length <= 0) length = Int32.MaxValue;

            int offset = (start * length) - length;
            if (offset < 0)
            {
                offset = 0;
            }

            parameters.Add("@offset", offset);
            parameters.Add("@limit", length);

            parameters.Add("@sortcolumn", paginationRequest.sortBy);
            parameters.Add("@order", sortOrder);

            orderPaginationResult.items = await dBProcedureRepository.PaginateProjects(parameters);
            orderPaginationResult.total = orderPaginationResult.items != null && orderPaginationResult.items.Count() > 0 ? (int)orderPaginationResult.items.FirstOrDefault().Total : 0;
            return orderPaginationResult;
        }

        [HttpPost]
        public async Task<ActionResult<Project>> Post(
            [FromBody] Project obj,
            [FromServices] IOrderServices orderServices,
            [FromServices] IDBRepository<SystemConfiguration> systemConfigRepo,
            [FromServices] IDBRepository<Customer> customerRepository)
        {
            var allExistingObjs = await _dBRepository.GetAllWithProjection<DTO_ProjectSimplifiedModel>();
            if (allExistingObjs.Any(x => x.Number != 0 && x.Number == obj.Number))
            {
                throw new Exception("Prosjekter med samme nummer eksisterer allerede!");
            }
            obj.Updated_By = _authServices.GetUserId();
            obj.Updated_On = DateTime.Now;
            obj.Created_By = _authServices.GetUserId();
            obj.Created_On = DateTime.Now;

            // check if the generate project number is enabled!
            var systemConfig = await systemConfigRepo.GetSingle(x => x.Id > 0);
            if (systemConfig != null && systemConfig.IsGenerateProjectNumber)
            {
                obj.Number = await getNumber(systemConfig);
            }

            if(obj.Customer_Id != null && obj.Customer_Id != 0)
            {
                var customerObj = await customerRepository.GetById((int)obj.Customer_Id);
                if (customerObj != null)
                {
                    obj.IsHourlyBased = customerObj.IsHourlyBased;
                    obj.HasFixedPrice = customerObj.HasFixedPrice;
                }
            }

            //sync for integrations
            obj = await _syncForIntegrations.On_ProjectCreate(obj);

            var newObj = await _dBRepository.Add(obj);
            //SharePoint Folder
            await SyncProjectFolder(newObj);

            // clone the earnings and discounts from custopmer
            cloneEarningAndDiscountsFromCustomer(newObj.Id, newObj.Customer_Id ?? 0);
            //clone fixed pricing
            cloneFixedPricingFromCustomerIntoProject(newObj.Id, newObj.Customer_Id ?? 0);
            
            if (newObj.WillCreateOrder == true)
            {
                var orderObj = await orderServices.CreateOrderFromProject(newObj);
                newObj.OrderId = orderObj.Id;

                newObj = await _dBRepository.Update(obj);
            }

            return newObj;
        }

        [HttpPost]
        [Route("create_orders_from_all_projects")]
        public async Task<ActionResult<bool>> CreateOrdersFromAllProjects(
            [FromServices] IOrderServices orderServices, [FromBody] List<int> specific_project_ids)
        {
            var allProjects = await _dBRepository.GetAll();

            if(specific_project_ids != null && specific_project_ids.Count > 0)
            {
                allProjects = allProjects.Where(x => specific_project_ids.Contains(x.Id));
            }

            foreach (var item in allProjects)
            {
                await orderServices.CreateOrderFromProject(item);
            }
            return true;
        }

        private async void cloneEarningAndDiscountsFromCustomer(int projectId, int customerId)
        {
            if (customerId > 0)
            {
                var customerEarningAndDiscounts = await _customerEarningAndDiscountRepository.GetMultiple(x => x.CustomerId == customerId);
                if (customerEarningAndDiscounts.Count() > 0)
                {
                    var projectEarningAndDiscounts = new List<ProjectEarningAndDiscount>();
                    foreach (var item in customerEarningAndDiscounts)
                    {
                        projectEarningAndDiscounts.Add(new ProjectEarningAndDiscount()
                        {
                            ProjectId = projectId,
                            ModuleType = item.ModuleType,
                            EarningOrDiscountType = item.EarningOrDiscountType,
                            GroupIds = item.GroupIds,
                            PercentageValue = item.PercentageValue
                        });
                    }

                    await _projectEarningAndDiscountRepository.AddMultiple(projectEarningAndDiscounts);
                }
            }
        }

        private async void cloneFixedPricingFromCustomerIntoProject(int projectId, int customerId)
        {
            var customerFixedPricings = await _customerFixedPricingRepository.GetMultiple(x => x.CustomerId == customerId);
            if (customerFixedPricings != null && customerFixedPricings.Any())
            {
                var projectFixedPricings = new List<ProjectFixedPricing>();
                foreach (var offerHourPricing in customerFixedPricings)
                {
                    var projectFixedPricing = new ProjectFixedPricing()
                    {
                        ProjectId =projectId,
                        Type = offerHourPricing.Type,
                        ProductId = offerHourPricing.ProductId,
                        WorkTypeId = offerHourPricing.WorkTypeId,
                        SalePrice = offerHourPricing.SalePrice
                    };
                    projectFixedPricings.Add(projectFixedPricing);
                }

                await _projectFixedPricingRepository.AddMultiple(projectFixedPricings);
            }
        }

        private async Task<int> getNumber(SystemConfiguration systemConfig)
        {
            int numStarts = 1;

            var allRecords = await _dBRepository.GetAllWithProjection<DTO_ProjectSimplifiedModel>();
            if (allRecords != null && allRecords.Any())
            {
                numStarts = (int)allRecords.Max(x => x.Number);
            }
            
            if(systemConfig.ProjectNumberStartsAt != null && systemConfig.ProjectNumberStartsAt > 0)
            {
                int numberToStartFrom = (int)systemConfig.ProjectNumberStartsAt - 1;
                if(numStarts < numberToStartFrom)
                {
                    numStarts = numberToStartFrom;
                }
            }

            numStarts = numStarts + 1;

            return numStarts;
        }
        [HttpPut("update_budget_type/{id}/{budget_type}")]
        public async Task<ActionResult<bool>> Put(int id, string budget_type)
        {
            bool isUpdated = false;
            if (!string.IsNullOrEmpty(budget_type))
            {
                var existingObj = await _dBRepository.GetById(id);
                if (existingObj != null)
                {
                    existingObj.BudgetType = budget_type;
                    await _dBRepository.Update(existingObj);
                    isUpdated = true;
                }
            }
            return isUpdated;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Project>> Put(int id, Project obj)
        {
            var allExistingObjs = await _dBRepository.GetAllWithProjection<DTO_ProjectSimplifiedModel>();
            if (allExistingObjs.Any(x => x.Id != id && x.Number == obj.Number))
            {
                throw new Exception("Prosjekter med samme nummer eksisterer allerede!");
            }
            var existingObj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                obj.Updated_By = _authServices.GetUserId();
                obj.Updated_On = DateTime.Now;
                var newObj = await _dBRepository.Update(obj);
                //SharePoint Folder
                await SyncProjectFolder(newObj);

                //sync for integrations
                newObj = await _syncForIntegrations.On_ProjectUpdate(newObj);

                return newObj;
            }
            else
            {
                return NotFound();
            }
        }
        private async Task<Project> SyncProjectFolder(Project request)
        {
            if (string.IsNullOrEmpty(request.SharePoint_Id))
            {
                request = await _sharePointFolderServices.SyncProjectFolder(request);
                await _dBRepository.Update(request);
            }

            return request;
        }

        [HttpPost]
        [Route("export")]
        public async Task<ActionResult<string>> Export([FromServices] IProjectServices importExportServices, MultipleIntIds ids)
        {
            if (ids != null && ids.ids.Count > 0)
            {
                var projects = await _dBRepository.GetMultiple(x => ids.ids.Contains(x.Id));
                var filePath = await importExportServices.ExportProjectsAsXlsx(projects);
                return Path.GetFileName(filePath);

            }
            else
            {
                var projects = await _dBRepository.GetAll();
                var filePath = await importExportServices.ExportProjectsAsXlsx(projects);
                return Path.GetFileName(filePath);
            }
        }

        [HttpPost, DisableRequestSizeLimit]
        [Route("import_from_excel")]
        public async Task<ActionResult<bool>> ImportExcel([FromServices] IProjectServices importExportServices)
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

                        await importExportServices.ImportProjectFromExcel(fullPath);
                    }
                }
            }
            return true;
        }


        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                await _syncForIntegrations.On_ProjectDelete(obj);
                var result = await _dBRepository.Delete(obj);

                return result;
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
                var objs = await _dBRepository.GetMultiple(x => ids.ids.Contains(x.Id));
                foreach (var obj in objs)
                {
                    await _syncForIntegrations.On_ProjectDelete(obj);
                    await _dBRepository.Delete(obj);
                }
                return true;
            }
            else
            {
                return NotFound();
            }
        }

        //[HttpGet]
        //[Route("get_user_active_projects/{user_id}")]
        //public async Task<IEnumerable<OrderPaginationModel>> GetUserActiveOrders(
        //    [FromServices] IDBProcedureRepository dBProcedureRepository,
        //    int user_id
        //    )
        //{
        //    DynamicParameters parameters = new DynamicParameters();
        //    parameters.Add("@user_id", user_id);
        //    return await dBProcedureRepository.GetMyProjectsWithGlobalState(parameters);
        //}

        [HttpPost]
        [Route("generate_report")]
        public async Task<IEnumerable<OrderReportResult>> GetReports(OrderReportRequestModel request)
        {
            return await _orderServices.GetProjectReportResult(request);
        }

        [HttpPost]
        [Route("generate_xlsx")]
        public async Task<ActionResult<string>> GenerateXlsxReport(OrderReportRequestModel filter)
        {
            var results = await _orderServices.GetProjectReportResult(filter);
            return Path.GetFileName(await _orderServices.GenerateProjectReportExcel("Rapport_Prosjektoversikt_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx", results, filter.Columns));
        }

        [HttpPost]
        [Route("share")]
        public async Task<ActionResult<bool>> ShareReport(
            [FromServices] ISmtpMailboxServices smtpMailboxServices,
            [FromServices] IMailServices mailServices,
            ShareOrderReportModel shareReportModel)
        {
            List<AttachmentModel> attachments = new List<AttachmentModel>();
            if (shareReportModel.FileSendType == 1)//pdf only
            {
                string pdfFile = GeneratePdfReport(shareReportModel.Content, shareReportModel.IsLandscape);
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(pdfFile);
                attachment.PhysicalPath = pdfFile;
                attachments.Add(attachment);
            }
            else if (shareReportModel.FileSendType == 2)//only xlsx
            {
                var results = await _orderServices.GetProjectReportResult(shareReportModel);
                string xlsxFile = await _orderServices.GenerateProjectReportExcel("Rapport_Prosjektoversikt_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx", results, shareReportModel.Columns);
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(xlsxFile);
                attachment.PhysicalPath = xlsxFile;
                attachments.Add(attachment);
            }
            else if (shareReportModel.FileSendType == 3)//both
            {
                string pdfFile = GeneratePdfReport(shareReportModel.Content, shareReportModel.IsLandscape);
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(pdfFile);
                attachment.PhysicalPath = pdfFile;
                attachments.Add(attachment);
                var results = await _orderServices.GetProjectReportResult(shareReportModel);
                string xlsxFile = await _orderServices.GenerateProjectReportExcel("Rapport_Prosjektoversikt_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx", results, shareReportModel.Columns);
                AttachmentModel attachment2 = new AttachmentModel();
                attachment2.OriginalFileName = Path.GetFileName(xlsxFile);
                attachment2.PhysicalPath = xlsxFile;
                attachments.Add(attachment2);
            }
            var _smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();
            await mailServices.SendMail(_smtpConfiguration, _smtpConfiguration.From, shareReportModel.To, null, null, $"{_configuration["SystemName"]} Prosjektoversikt", string.Empty, attachments, false, (int)ModuleIdConstants.PROJECT, (int)shareReportModel.Project_Id);
            return true;
        }

        private string GeneratePdfReport(string content, bool isLandscape)
        {
            isLandscape = true;
            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
            string filePath = tempDir + "Rapport_Prosjektoversikt_" + DateTime.Now.ToString("dd.MM.yyyy.HH.mm.ss") + ".pdf";

            string htmlContent = CommonHelper.Base64Decode(content);

            var settings = new PdfConversionSettings
            {
                Title = $"{_configuration["SystemName"]} Rapport",
                Content = htmlContent,
                OutputPath = filePath,
                PdfToolPath = _configuration["WkHtmlExePath"]
            };
            if (isLandscape)
            {
                settings.Orientation = PdfPageOrientation.Landscape;
            }
            PdfConvert.Convert(settings);

            return filePath;
        }
    }
}
