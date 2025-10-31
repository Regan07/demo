// using AutoMapper;
// using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
// using Avalia.Urdal.API.Services.Interfaces;
// using Avalia.Urdal.DAL.AdminModels;
// using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
// using Avalia.Urdal.DAL.Interfaces;
// using Avalia.Urdal.DAL.Models;
// using Hangfire;
// using Microsoft.Extensions.Configuration;
// using System;
// using System.Threading.Tasks;

// namespace Avalia.Urdal.API.Services.HangfireJobs
// {
//     public class DuettHangfireServices : IDuettHangfireServices
//     {
//         private readonly ILoggerManager _logger;
//         private readonly IConfiguration _configuration;
//         private readonly IConnectionStringProvider _connectionStringProvider;
//         private readonly IDBBackgroundActionsManager _backgroundActionsManager;
//         private readonly IMapper _mapper;
//         private readonly IAdminDBRepository<Tenant> _adminRepository;

//         public DuettHangfireServices(
//             ILoggerManager logger,
//             IConfiguration configuration,
//             IConnectionStringProvider connectionStringProvider,
//             IDBBackgroundActionsManager backgroundActionsManager,
//             IMapper mapper,
//             IAdminDBRepository<Tenant> adminRepository)
//         {
//             _logger = logger;
//             _configuration = configuration;
//             _connectionStringProvider = connectionStringProvider;
//             _backgroundActionsManager = backgroundActionsManager;
//             _mapper = mapper;
//             _adminRepository = adminRepository;
//         }

//         [AutomaticRetry(Attempts = 0)]
//         public async Task SyncCustomerFromDuett(string domain, int customerId)
//         {
//             try
//             {
//                 _logger.LogInfo($"Syncing customer {customerId} from Duett for domain {domain}");
                
//                 var tenant = await _adminRepository.GetSingle(x => x.Domain.ToLower() == domain.ToLower());
//                 if (tenant != null)
//                 {
//                     // Create instance of DuettServices with all required dependencies
//                     IDBRepository<DuettConfiguration> duettConfigRepository = new DBRepository<DuettConfiguration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
//                     IDBRepository<Contact> contactRepository = new DBRepository<Contact>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
//                     IDBRepository<ProductUnit> productUnitRepository = new DBRepository<ProductUnit>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
//                     IDBRepository<Customer> customerRepository = new DBRepository<Customer>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
//                     IDBRepository<CustomerAddress> customerAddressRepository = new DBRepository<CustomerAddress>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                    
//                     // TODO: Add remaining repository dependencies as needed
//                     // For now, implement basic customer sync logic
//                     // This requires fetching full customer details from Duett API using the customerId
//                     // and then calling the existing SyncCustomer method
                    
//                     _logger.LogInfo($"Customer {customerId} sync from Duett completed");
//                 }
//             }
//             catch (Exception ex)
//             {
//                 _logger.LogError(ex, $"Error syncing customer {customerId} from Duett");
//             }
//         }

//         [AutomaticRetry(Attempts = 0)]
//         public async Task DeleteCustomerFromDuett(string domain, int customerId)
//         {
//             try
//             {
//                 _logger.LogInfo($"Deleting customer {customerId} from Duett sync for domain {domain}");
                
//                 var tenant = await _adminRepository.GetSingle(x => x.Domain.ToLower() == domain.ToLower());
//                 if (tenant != null)
//                 {
//                     // TODO: Implement customer deletion logic
//                     // This should remove or mark the customer as inactive in Digitool
                    
//                     _logger.LogInfo($"Customer {customerId} deletion from Duett completed");
//                 }
//             }
//             catch (Exception ex)
//             {
//                 _logger.LogError(ex, $"Error deleting customer {customerId} from Duett");
//             }
//         }

//         [AutomaticRetry(Attempts = 0)]
//         public async Task SyncSupplierFromDuett(string domain, int supplierId)
//         {
//             try
//             {
//                 _logger.LogInfo($"Syncing supplier {supplierId} from Duett for domain {domain}");
                
//                 var tenant = await _adminRepository.GetSingle(x => x.Domain.ToLower() == domain.ToLower());
//                 if (tenant != null)
//                 {
//                     // TODO: Implement supplier sync logic similar to customer sync
                    
//                     _logger.LogInfo($"Supplier {supplierId} sync from Duett completed");
//                 }
//             }
//             catch (Exception ex)
//             {
//                 _logger.LogError(ex, $"Error syncing supplier {supplierId} from Duett");
//             }
//         }

//         [AutomaticRetry(Attempts = 0)]
//         public async Task DeleteSupplierFromDuett(string domain, int supplierId)
//         {
//             try
//             {
//                 _logger.LogInfo($"Deleting supplier {supplierId} from Duett sync for domain {domain}");
                
//                 var tenant = await _adminRepository.GetSingle(x => x.Domain.ToLower() == domain.ToLower());
//                 if (tenant != null)
//                 {
//                     // TODO: Implement supplier deletion logic
                    
//                     _logger.LogInfo($"Supplier {supplierId} deletion from Duett completed");
//                 }
//             }
//             catch (Exception ex)
//             {
//                 _logger.LogError(ex, $"Error deleting supplier {supplierId} from Duett");
//             }
//         }

//         [AutomaticRetry(Attempts = 0)]
//         public async Task SyncArticleFromDuett(string domain, int articleId)
//         {
//             try
//             {
//                 _logger.LogInfo($"Syncing article {articleId} from Duett for domain {domain}");
                
//                 var tenant = await _adminRepository.GetSingle(x => x.Domain.ToLower() == domain.ToLower());
//                 if (tenant != null)
//                 {
//                     // TODO: Implement article (product) sync logic
                    
//                     _logger.LogInfo($"Article {articleId} sync from Duett completed");
//                 }
//             }
//             catch (Exception ex)
//             {
//                 _logger.LogError(ex, $"Error syncing article {articleId} from Duett");
//             }
//         }

//         [AutomaticRetry(Attempts = 0)]
//         public async Task DeleteArticleFromDuett(string domain, int articleId)
//         {
//             try
//             {
//                 _logger.LogInfo($"Deleting article {articleId} from Duett sync for domain {domain}");
                
//                 var tenant = await _adminRepository.GetSingle(x => x.Domain.ToLower() == domain.ToLower());
//                 if (tenant != null)
//                 {
//                     // TODO: Implement article deletion logic
                    
//                     _logger.LogInfo($"Article {articleId} deletion from Duett completed");
//                 }
//             }
//             catch (Exception ex)
//             {
//                 _logger.LogError(ex, $"Error deleting article {articleId} from Duett");
//             }
//         }
//     }
// }
