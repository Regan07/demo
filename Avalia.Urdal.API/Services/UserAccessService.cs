using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.DBBackgroundActions;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Dapper;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class UserAccessService : IUserAccessService
    {
        private readonly IConfiguration _configuration;
        private readonly ITenantProvider _tenantProvider;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IDBProcedureRepository _dBProcedureRepository;

        private readonly IDBRepository<User> _userRepo;
        private readonly IDBRepository<Module> _customTilesRepo;
        private readonly IDBRepository<ExpertiseType> _expertiseTypeRepository;
        private readonly IDBRepository<Expertise> _expertiseRepository;
        private readonly IDBRepository<Wiki> _wikiRepo;
        private readonly IAdminDBRepository<Tenant> _tenantRepo;

        public UserAccessService(IConfiguration configuration,
            ITenantProvider tenantProvider,
            IConnectionStringProvider connectionStringProvider,
            IDBBackgroundActionsManager backgroundActionsManager,
            IDBRepository<Module> customTilesRepo,
            IDBRepository<User> userRepo,
            IDBRepository<ExpertiseType> expertiseTypeRepository,
            IDBRepository<Expertise> expertiseRepository,
            IDBRepository<Wiki> wikiRepo,
            IAdminDBRepository<Tenant> tenantRepo,
            IDBProcedureRepository dBProcedureRepository)
        {
            _configuration = configuration;
            _tenantProvider = tenantProvider;
            _connectionStringProvider = connectionStringProvider;
            _customTilesRepo = customTilesRepo;
            _userRepo = userRepo;
            _expertiseRepository = expertiseRepository;
            _expertiseTypeRepository = expertiseTypeRepository;
            _dBProcedureRepository = dBProcedureRepository;
            _tenantRepo = tenantRepo;
            _wikiRepo = wikiRepo;
        }

        public UserAccessService(IConfiguration configuration,
           IDBBackgroundActionsManager backgroundActionsManager,
           IConnectionStringProvider connectionStringProvider,
           Tenant tenant)
        {
            _configuration = configuration;
            _backgroundActionsManager = backgroundActionsManager;
            _connectionStringProvider = connectionStringProvider;
            _customTilesRepo = new DBRepository<Module>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _userRepo = new DBRepository<User>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _expertiseRepository = new DBRepository<Expertise>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _expertiseTypeRepository = new DBRepository<ExpertiseType>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _wikiRepo = new DBRepository<Wiki>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _tenantRepo = new AdminDBRepository<Tenant>(_configuration);
        }

        public async Task<string> GenerateIFrameSsoTokenForUserAsync(int userId, string domain, string purpose = "sso_iframe")
        {
            var tenant = await _tenantRepo.GetSingle(x => x.Domain.ToLower() == domain.ToLower());
            var userObj = await _userRepo.GetById(userId);
            if (tenant != null && userObj != null)
            {
                
                var claims = new[]
                {
                    // User identity
                    new Claim(JwtRegisteredClaimNames.Sub, userId.ToString()),
                    new Claim(Constants.ID, userId.ToString()),

                    // Tenant context (single canonical claim)
                    new Claim(Constants.TENANT_ID, tenant.Id.ToString()),

                    //Email
                    new Claim("email", userObj.UserName),

                    // Token intent / scope
                    new Claim("purpose", purpose),

                    //Email
                    new Claim("email", userObj.UserName),

                    // Replay protection
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
                };

                var issuer = _configuration["SsoJwt:Issuer"];
                var audience = _configuration["SsoJwt:Audience"];
                var signingKey = _configuration["SsoJwt:SigningKey"];

                var token = new JwtSecurityToken(
                    issuer: issuer,
                    audience: audience,
                    claims: claims,
                    notBefore: DateTime.UtcNow,
                    expires: DateTime.UtcNow.AddMinutes(2), // ⏱️ short-lived
                    signingCredentials: new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey)), SecurityAlgorithms.HmacSha256));

                return new JwtSecurityTokenHandler().WriteToken(token);
            }

            return null;
        }

        public async Task<string> GetUserCertificateNumber(int userId)
        {
            var protocolTypes = await _expertiseTypeRepository.GetMultiple(x => x.IsDefaultInProtocol == true);
            if (protocolTypes != null)
            {
                var protocolList = protocolTypes.Select(x => x.Id).ToList();
                if (protocolList != null && protocolList.Count > 0)
                {
                    var obj = await _expertiseRepository.GetSingle(x => x.UserId == userId && protocolList.Contains(x.ExpertiseType ?? 0));
                    if (obj != null)
                    {
                        return obj.CertificateNumber;
                    }
                }
            }
            return string.Empty;
        }

        private async Task<IEnumerable<Module>> getAccessibleUserMenus(IEnumerable<Module> customTiles, int userId)
        {
            var userObj = await _userRepo.GetById(userId);
            var roleId = userObj?.Role_Id ?? 0;
            
            List<Module> accessibleCustomTiles = new List<Module>();
            if (roleId > 0)
            {
                if (customTiles != null && customTiles.Any())
                {
                    foreach (var customTile in customTiles)
                    {
                        var accessibleRoles = new List<int>();
                        if (!string.IsNullOrEmpty(customTile.UserRolesAccess))
                        {
                            try
                            {
                                accessibleRoles = JsonConvert.DeserializeObject<List<int>>(customTile.UserRolesAccess);
                            } 
                            catch
                            {
                                accessibleRoles = new List<int>();
                            }
                        }

                        if (accessibleRoles != null && accessibleRoles.Any())
                        {
                            if (accessibleRoles.Contains(roleId))
                            {
                                accessibleCustomTiles.Add(customTile);
                            }
                        }
                        else
                        {
                            accessibleCustomTiles.Add(customTile);
                        }
                    }
                }

            } else
            {
                accessibleCustomTiles = customTiles.ToList();
            }
            

            return accessibleCustomTiles;
        }

        public async Task<UserMenusResponse> GetUserMenusForWeb(int userId)
        {
            UserMenusResponse userMenusResponse = new UserMenusResponse();
            List<UserMenus> mainMenus = new List<UserMenus>();
            List<UserMenus> settingsMenus = new List<UserMenus>();

            // construct custom tiles menus
            var customTiles = await _customTilesRepo.GetMultiple(x => x.IsEnabled && x.Type == 2);

            customTiles = await getAccessibleUserMenus(customTiles, userId);

            userMenusResponse.custom_tiles = customTiles;
            userMenusResponse.Wikis = await _wikiRepo.GetMultiple(x => x.Status == "published" && x.OrderId == 0);

            foreach(var wiki in userMenusResponse.Wikis)
            {
                wiki.Content = string.Empty;
                wiki.ShareLink = string.Empty;
            }

            try
            {
                string query = string.Empty;
                DynamicParameters parameters = new DynamicParameters();
                query = @"select wp.Id,
                                wp.Path as [to],
                                wp.Order_No,
                                isnull(wp.Is_Setting_Page,
                                0) as isSettings,
                                wp.[Id] as WebPageId,
                                wp.Parent_Id,
                                wp.ModuleId,
                                wp.Icon,
                                title = '',
                                wp.Name_EN as en_name,
                                wp.Name_NO as no_name,
                                wp.Name_PO as po_name,
                                wp.Name_SW as sw_name,
                                wp.TranslationKey as translationkey 
                                from WebPage as wp where (Is_Mobile_Page is null OR Is_Mobile_Page = 0) and wp.IsEnabled = 1";

                var _data = await _dBProcedureRepository.ExecuteCustomScript<UserMenus>(query, parameters);
                var nonSettingChildMenus = _data.Where(x => x.Parent_Id == 0 && x.isSettings == false).OrderBy(x => x.Order_No);
                var fieldOfExpertiseSertting = _data.FirstOrDefault(x => x.to == "/field_of_expertises");
                foreach (var item in nonSettingChildMenus)
                {
                    bool _hasChildPage = false;
                    List<UserMenus> childPages = new List<UserMenus>();
                    foreach (var subPage in _data.Where(x => x.Parent_Id == item.WebPageId).OrderBy(x => x.Order_No))
                    {
                        var subPageClone = CommonHelper.Clone<UserMenus>(subPage);
                        childPages.Add(subPageClone);
                        _hasChildPage = true;
                    }

                    var itemClone = CommonHelper.Clone<UserMenus>(item);
                    itemClone.hasChildren = _hasChildPage;
                    itemClone.ChildPages = childPages;
                    mainMenus.Add(itemClone);
                }

                userMenusResponse.main_menus = mainMenus;

                //restrict project menu since warehouse is implemented now
                if (userMenusResponse != null && userMenusResponse.main_menus != null)
                {
                    userMenusResponse.main_menus = mainMenus.Where(x => x.ModuleId != "products" && !x.isSettings).ToList();
                }

                //Settings Menus
                var settingChildMenus = _data.Where(x => x.Parent_Id == 0 && x.isSettings == true).OrderBy(x => x.Order_No);
                foreach (var item in settingChildMenus)
                {
                    bool _hasChildPage = false;
                    List<UserMenus> childPages = new List<UserMenus>();
                    foreach (var subPage in _data.Where(x => x.Parent_Id == item.WebPageId).OrderBy(x => x.Order_No))
                    {
                        var subPageClone = CommonHelper.Clone<UserMenus>(subPage);
                        childPages.Add(subPageClone);
                        _hasChildPage = true;
                    }

                    var itemClone = CommonHelper.Clone<UserMenus>(item);
                    itemClone.hasChildren = _hasChildPage;
                    itemClone.ChildPages = childPages;
                    settingsMenus.Add(itemClone);
                }
                userMenusResponse.settings_menus = settingsMenus;
            }
            catch
            {
            }
            return userMenusResponse;
        }

        public async Task<UserMobileAppMenusResponse> GetUserMenusFor_MobileWeb(string language)
        {
            UserMobileAppMenusResponse userMenusResponse = new UserMobileAppMenusResponse();
            List<UserMenus> mainMenus = new List<UserMenus>();
            List<UserMenus> mobileMenus = new List<UserMenus>();
            try
            {

                string webQuery = string.Empty;
                DynamicParameters webParameters = new DynamicParameters();
                webQuery = @"select wp.Id,
                                    wp.Path as [to],
                                    wp.Order_No,
                                    isnull(wp.Is_Setting_Page,0) as isSettings,
                                    wp.[Id] as WebPageId,
                                    wp.Parent_Id,
                                    wp.ModuleId,
                                    wp.Icon,
                                    title = CASE @language
		                                    When 'en' then wp.Name_EN
		                                    When 'no' then wp.Name_NO
		                                    When 'po' then wp.Name_PO
		                                    When 'sw' then wp.Name_SW
	                                    End,
                                wp.Name_EN as en_name,
                                wp.Name_NO as no_name,
                                wp.Name_PO as po_name, 
                                wp.Name_SW as sw_name, 
                                wp.TranslationKey as translationkey 
                                from WebPage as wp  where Is_Mobile_Page = 0 and wp.IsEnabled = 1";

                webParameters.Add("@language", language);


                var _webData = await _dBProcedureRepository.ExecuteCustomScript<UserMenus>(webQuery, webParameters);
                foreach (var item in _webData.Where(x => x.Parent_Id == 0).OrderBy(x => x.Order_No))
                {
                    bool _hasChildPage = false;
                    List<UserMenus> childPages = new List<UserMenus>();
                    foreach (var subPage in _webData.Where(x => x.Parent_Id == item.WebPageId).OrderBy(x => x.Order_No))
                    {
                        var subPageClone = CommonHelper.Clone<UserMenus>(subPage);
                        childPages.Add(subPageClone);
                        _hasChildPage = true;
                    }

                    var itemClone = CommonHelper.Clone<UserMenus>(item);
                    itemClone.hasChildren = _hasChildPage;
                    itemClone.ChildPages = childPages;
                    mainMenus.Add(itemClone);
                }


                string query = string.Empty;
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@language", language);


                query = @"select wp.Id,
                                 wp.Path as [to],
                                 wp.[Id] as WebPageId,
                                 wp.Order_No,
                                 isnull(wp.Is_Setting_Page, 0) as isSettings,
                                 wp.Parent_Id,
                                 wp.ModuleId,
                                 wp.Icon,
                                 title = CASE @language
		                                    When 'en' then wp.Name_EN
		                                    When 'no' then wp.Name_NO
		                                    When 'po' then wp.Name_PO
		                                    When 'sw' then wp.Name_SW
	                                    End,
                                1 as [type],
                                wp.Name_EN as en_name,
                                wp.Name_NO as no_name,
                                wp.Name_PO as po_name,
                                wp.Name_Sw as sw_name,
                                wp.TranslationKey as translationkey 
                                from WebPage as wp  where  Is_Mobile_Page = 1 and wp.IsEnabled = 1

                                union all

                                select  Id,
                                        Url as [to],
                                        -1 as WebPageId, 
                                        Order_No,
                                        0 as Is_Setting_Page,
                                        0 as Parent_Id,ModuleId,
                                        Icon,
                                        name as title,
                                        2 as [type],
                                        '' as en_name,
                                        '' as no_name,
                                        '' as po_name,
                                        '' as sw_name,
                                        '' as translationkey 
                                        from Modules where [Type] = 2 and IsEnabled = 1 and ShowInPWA = 1";


                var _data = await _dBProcedureRepository.ExecuteCustomScript<UserMenus>(query, parameters);
                foreach (var item in _data.Where(x => x.Parent_Id == 0).OrderBy(x => x.Order_No))
                {
                    bool _hasChildPage = false;
                    List<UserMenus> childPages = new List<UserMenus>();
                    foreach (var subPage in _data.Where(x => x.Parent_Id == item.WebPageId && x.Type == 1).OrderBy(x => x.Order_No))
                    {
                        childPages.Add(new UserMenus
                        {
                            Id = subPage.Id,
                            isSettings = subPage.isSettings,
                            title = subPage.title,
                            to = subPage.to,
                            Type = subPage.Type,
                            icon = subPage.icon,
                            Parent_Id = subPage.Parent_Id,
                            ModuleId = subPage.ModuleId,
                            WebPageId = subPage.WebPageId,
                            IsEnabled = true,
                            TranslationKey = subPage.TranslationKey,
                            En_Name = subPage.En_Name,
                            No_Name = subPage.No_Name,
                            Po_Name = subPage.Po_Name,
                            Sw_Name = subPage.Sw_Name
                        });
                        _hasChildPage = true;
                    }
                    mobileMenus.Add(new UserMenus
                    {
                        Id = item.Id,
                        isSettings = item.isSettings,
                        title = item.title,
                        to = item.to,
                        Type = item.Type,
                        icon = item.icon,
                        ModuleId = item.ModuleId,
                        Parent_Id = item.Parent_Id,
                        WebPageId = item.WebPageId,
                        hasChildren = _hasChildPage,
                        ChildPages = childPages,
                        IsEnabled = true,
                        TranslationKey = item.TranslationKey,
                        En_Name = item.En_Name,
                        No_Name = item.No_Name,
                        Po_Name = item.Po_Name,
                        Sw_Name = item.Sw_Name
                    });
                }

                userMenusResponse.mobile_web_app_menus = mobileMenus;
                userMenusResponse.main_menus = mainMenus;
            }
            catch
            {
            }

            return userMenusResponse;
        }
    }
}
