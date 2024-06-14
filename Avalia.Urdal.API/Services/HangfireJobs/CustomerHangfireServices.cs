using AutoMapper;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Projections;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.HangfireJobs
{
    public class CustomerHangfireServices : ICustomerHangfireServices
    {
        private readonly IConfiguration _configuration;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly IMapper _mapper;
        public CustomerHangfireServices(IConfiguration configuration,
            IConnectionStringProvider connectionStringProvider,
            IDBBackgroundActionsManager backgroundActionsManager,
            IMapper mapper)
        {
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
            _mapper = mapper;
        }

        public async Task UpdateDiscountAndEarningWithHangfire(string dbName, string moduleType)
        {
            IAdminDBRepository<Tenant> adminDBRepository = new AdminDBRepository<Tenant>(_configuration);
            var tenant = await adminDBRepository.GetSingle(x => x.DBName.ToLower().Trim() == dbName.ToLower().Trim());
            if (tenant == null)
            {
                return;
            }

            IDBRepository<DiscountGroup> discountGroupsRepository = new DBRepository<DiscountGroup>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<HourWorktypeDiscountEarning> hourWorkTypeDiscountGroupsRepository = new DBRepository<HourWorktypeDiscountEarning>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<Customer> customerRepository = new DBRepository<Customer>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<CustomerEearningAndDiscount> customerEarningAndDiscountRepository = new DBRepository<CustomerEearningAndDiscount>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            List<ProdcutHourDiscountEarningCommonModel> listOfItems = new List<ProdcutHourDiscountEarningCommonModel>();
            if (moduleType == Constants.PRODUCT)
            {
                var productDiscountGroups = await discountGroupsRepository.GetAll();
                if (productDiscountGroups != null && productDiscountGroups.Any())
                {
                    listOfItems = _mapper.Map<List<ProdcutHourDiscountEarningCommonModel>>(productDiscountGroups);
                }
            }
            if (moduleType == Constants.HOUR)
            {
                var hourDiscountGroups = await hourWorkTypeDiscountGroupsRepository.GetAll();
                if (hourDiscountGroups != null && hourDiscountGroups.Any())
                {
                    listOfItems = _mapper.Map<List<ProdcutHourDiscountEarningCommonModel>>(hourDiscountGroups);
                }
            }
            var allCustomers = await customerRepository.GetMultipleWithProjection<DTO_CustomerSimplifiedModelWithPriority>(x => x.Priority > 0 && x.GlobalSettingForMarginAndDiscount == true);
            var allCustomerEarningAndDiscounts = await customerEarningAndDiscountRepository.GetAll();

            foreach (var item in listOfItems)
            {
                var currentCustomerGroupsCustomers = allCustomers.Where(x => x.Priority == item.CustomerPriority_Id);

                foreach (var customerObj in currentCustomerGroupsCustomers)
                {
                    var currentCustomerEarningAndDiscount = allCustomerEarningAndDiscounts.Where(x => x.CustomerId == customerObj.Id && x.ModuleType == moduleType);
                    if (currentCustomerEarningAndDiscount == null)
                    {
                        currentCustomerEarningAndDiscount = new List<CustomerEearningAndDiscount>();
                    }

                    if (item.Discount != null)
                    {
                        bool addNewRecord = false;
                        var earningAndDiscountObj = currentCustomerEarningAndDiscount.FirstOrDefault(x => x.EarningOrDiscountType == Constants.DISCOUNT
                                                                && !string.IsNullOrEmpty(x.GroupIds) && JsonConvert.DeserializeObject<List<int>>(x.GroupIds).Contains(item.Group_Id));
                        if (earningAndDiscountObj != null)
                        {
                            //this condition should not be added to the above if
                            if (earningAndDiscountObj.PercentageValue != item.Discount)
                            {
                                earningAndDiscountObj.PercentageValue = item.Discount;
                                await customerEarningAndDiscountRepository.Update(earningAndDiscountObj);
                            }
                        }
                        else
                        {
                            //add this as a new record
                            addNewRecord = true;
                        }

                        if (addNewRecord)
                        {
                            CustomerEearningAndDiscount customerEearningAndDiscount = new CustomerEearningAndDiscount();
                            customerEearningAndDiscount.CustomerId = customerObj.Id;
                            customerEearningAndDiscount.ModuleType = moduleType;
                            customerEearningAndDiscount.PercentageValue = item.Discount;
                            customerEearningAndDiscount.GroupIds = JsonConvert.SerializeObject(new List<int> { item.Group_Id });
                            customerEearningAndDiscount.EarningOrDiscountType = Constants.DISCOUNT;
                            await customerEarningAndDiscountRepository.Add(customerEearningAndDiscount);
                        }
                    }

                    if (item.Margin != null)
                    {
                        bool addNewRecord = false;
                        var earningAndDiscountObj = currentCustomerEarningAndDiscount.FirstOrDefault(x => x.EarningOrDiscountType == Constants.PRICING_MARGIN
                                                                            && !string.IsNullOrEmpty(x.GroupIds) && JsonConvert.DeserializeObject<List<int>>(x.GroupIds).Contains(item.Group_Id));
                        if (earningAndDiscountObj != null)
                        { //this condition should not be added to the above if
                            if (earningAndDiscountObj.PercentageValue != item.Margin)
                            {
                                earningAndDiscountObj.PercentageValue = item.Margin;
                                await customerEarningAndDiscountRepository.Update(earningAndDiscountObj);
                            }
                        }
                        else
                        {
                            //add this a a new record
                            addNewRecord = true;
                        }
                        if (addNewRecord)
                        {
                            CustomerEearningAndDiscount customerEearningAndDiscount = new CustomerEearningAndDiscount();
                            customerEearningAndDiscount.CustomerId = customerObj.Id;
                            customerEearningAndDiscount.ModuleType = moduleType;
                            customerEearningAndDiscount.PercentageValue = item.Margin;
                            customerEearningAndDiscount.GroupIds = JsonConvert.SerializeObject(new List<int> { item.Group_Id });
                            customerEearningAndDiscount.EarningOrDiscountType = Constants.PRICING_MARGIN;
                            await customerEarningAndDiscountRepository.Add(customerEearningAndDiscount);
                        }
                    }
                }
            }
        }
    }
}
