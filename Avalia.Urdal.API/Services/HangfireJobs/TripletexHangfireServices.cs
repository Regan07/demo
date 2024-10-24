using AutoMapper;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DTO.Projections;
using Hangfire;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Threading.Tasks;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.DAL.AdminModels;
using System.Globalization;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;

namespace Avalia.Urdal.API.Services.HangfireJobs
{
    public class TripletexHangfireServices : ITripletexHangfireServices
    {

        private readonly ILoggerManager _logger;
        private readonly IConfiguration _configuration;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly IMapper _mapper;
        private readonly IAdminDBRepository<Tenant> _adminRepository;

        private readonly string _tripletexDateFormat = "yyyy-MM-dd";

        public TripletexHangfireServices(ILoggerManager logger,
            IConfiguration configuration,
            IConnectionStringProvider connectionStringProvider,
            IDBBackgroundActionsManager backgroundActionsManager,
            IMapper mapper,
            IAdminDBRepository<Tenant> adminRepository)
        {
            _logger = logger;
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
            _mapper = mapper;
            _adminRepository = adminRepository;
        }


        [AutomaticRetry(Attempts = 0)]
        public async Task SyncProductFromTripletexWithHangfire(
            string domain,
            TripletexEventResponse model)
        {
            try
            {
                var strVal = model.value.ToString();
                if (!string.IsNullOrEmpty(strVal))
                {
                    var tenant = await _adminRepository.GetSingle(x => x.Domain.ToLower() == domain.ToLower());
                    if (tenant != null)
                    {
                        string dbName = tenant.DBName;
                        TripletexServices tripletexServices = new TripletexServices(_configuration, _connectionStringProvider, _backgroundActionsManager, _mapper, _logger, tenant);
                        IDBRepository<Customer> _customerRepository = new DBRepository<Customer>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                        var allCustomers = await _customerRepository.GetAllWithProjection<DTO_CustomerSimplifiedModelWithTripletexId>();
                        await tripletexServices.SyncProductFromTripletex(JsonConvert.DeserializeObject<TripletexSupplierProductWithAccount>(strVal), allCustomers);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("SyncProductFromTripletexWithHangfire() - " + ex.ToString());
            }
        }

        [AutomaticRetry(Attempts = 0)]
        public async Task SyncCustomerFromTripletexWithHangfire(
            string domain,
            TripletexEventResponse model)
        {
            try
            {
                var strVal = model.value.ToString();
                if (!string.IsNullOrEmpty(strVal))
                {
                    var tenant = await _adminRepository.GetSingle(x => x.Domain.ToLower() == domain.ToLower());
                    if (tenant != null)
                    {
                        ITripletexServices tripletexServices = new TripletexServices(_configuration, _connectionStringProvider, _backgroundActionsManager, _mapper, _logger, tenant);
                        await tripletexServices.SyncCustomerFromTripletex(JsonConvert.DeserializeObject<TripletexCustomer>(strVal));
                    }
                }
            } 
            catch (Exception ex)
            {
                _logger.LogError("SyncCustomerFromTripletexWithHangfire() - " + ex.ToString());
            }
        }

        public async Task SyncProjectFromTripletex(string domain, TripletexEventResponse model)
        {
            var tenant = await _adminRepository.GetSingle(x => x.Domain.ToLower() == domain.ToLower());
            if (tenant != null)
            {
                _logger.LogInfo("Response :" + JsonConvert.SerializeObject(model));
                if (model != null && model.value != null)
                {
                    var strVal = model.value.ToString();
                    if (!string.IsNullOrEmpty(strVal))
                    {
                        var item = JsonConvert.DeserializeObject<TripletexProjectWithContact>(strVal);
                        string dbName = tenant.DBName;
                        IDBRepository<Project> _projectsRepository = new DBRepository<Project>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                        IDBRepository<Customer> _customerRepository = new DBRepository<Customer>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                        IDBRepository<Contact> _contactRepository = new DBRepository<Contact>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                        IDBRepository<User> _usersRepository = new DBRepository<User>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                        var project = await _projectsRepository.GetSingle(x => x.Tripletex_Id != null && x.Tripletex_Id == item.id.ToString());
                        if (project == null)
                        {
                            project = new Project();
                        }
                        int number = 0;
                        if (int.TryParse(item.number, out number))
                        {
                            project.Number = number;
                        }
                        project.Name = item.name;
                        DateTime startDate;
                        if (!string.IsNullOrEmpty(item.startDate)
                            && DateTime.TryParseExact(item.startDate, _tripletexDateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out startDate))
                        {
                            project.StartDate = startDate;
                        }
                        DateTime endDate;
                        if (!string.IsNullOrEmpty(item.endDate)
                            && DateTime.TryParseExact(item.endDate, _tripletexDateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out endDate))
                        {
                            project.EndDate = endDate;
                        }

                        if (item.customer != null)
                        {
                            var customerObj = await _customerRepository.GetSingle(x => x.Tripletex_Id != null && x.Tripletex_Id == item.customer.id.ToString());
                            if (customerObj != null)
                            {
                                project.Customer_Id = customerObj.Id;
                            }
                        }

                        project.Tripletex_Id = item.id.ToString();
                        project.Tripletex_Url = item.url;

                        project.Status = 2;
                        if(item.isClosed)
                        {
                            project.Status = 3;
                        }
                        project.Description = item.description;

                        if (item.contact != null)
                        {
                            var contactObj = await _contactRepository.GetSingle(x => x.Tripletex_Id != null && x.Tripletex_Id == item.contact.id.ToString());
                            if (contactObj != null)
                            {
                                project.Contact_Id = contactObj.Id;
                            }
                        }

                        if (item.projectManager != null)
                        {
                            var userObj = await _usersRepository.GetSingle(x => x.Tripletex_Id != null && x.Tripletex_Id == item.projectManager.id.ToString());
                            if (userObj != null)
                            {
                                project.ProjectLead_Id = userObj.Id;

                            }
                        }

                        project.Updated_On = DateTime.Now;
                        if (project.Id == 0)
                        {
                            project.Created_On = DateTime.Now;
                            await _projectsRepository.Add(project);
                        }
                        else
                        {
                            await _projectsRepository.Update(project);
                        }
                    }
                }
            }
        }

    }
}
