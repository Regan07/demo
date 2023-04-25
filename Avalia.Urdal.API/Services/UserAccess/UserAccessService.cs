using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DTO.UserAccess;
using Dapper;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace Avalia.Urdal.API.Services.UserAccess
{
    public class UserAccessService : IUserAccessService
    {
        private readonly IConfiguration _configuration;
        private IDbConnection _con;
        private readonly IAuthServices _authServices;
        private readonly ITenantProvider _tenantProvider;

        public UserAccessService(IConfiguration configuration,
            ITenantProvider tenantProvider,
            IAuthServices authServices)
        {
            _authServices = authServices;
            _configuration = configuration;
            _tenantProvider = tenantProvider;
            string connString = _configuration.GetConnectionString("DatabaseConnString");
            string dbName = _tenantProvider.GetDBName();
            connString = string.Format(connString, dbName);
            _con = new SqlConnection(connString);
        }

        public UserAccessResponse GetListAsync(string language, int UserRoleId)
        {
            UserAccessResponse userAccessResponse = new UserAccessResponse();
            List<UserAccessList> mainMenus = new List<UserAccessList>();
            List<UserAccessList> settingsMenus = new List<UserAccessList>();
            List<UserAccessList> mobileMenus = new List<UserAccessList>();
            try
            {
                var query = @"SELECT ISNULL(useraccess.ID, 0) as Id, wp.[Id] as WebPageId, wp.Icon,wp.Is_Mobile_Page, wp.Name_NO, wp.Name_EN, wp.Name_PO, wp.Name_SW,wp.Order_No,wp.Is_Setting_Page,wp.Parent_Id,isnull(useraccess.CanAccessPage,0) as CanAccessPage,
                                Name = CASE @language
		                            When 'en' then wp.Name_EN
		                            When 'no' then wp.Name_NO
		                            When 'po' then wp.Name_PO
		                            When 'sw' then wp.Name_SW
	                            End,
                            isnull(useraccess.[RoleId],@UserRoleId) as RoleId FROM WebPage as wp
                            outer apply(select usr.Id, usr.[RoleId], usr.[CanAccessPage]
                            FROM UserAccess as usr where
                            usr.WebPageId = wp.id and usr.RoleId = @UserRoleId) as useraccess
                            where wp.IsEnabled = 1 ORDER BY  wp.[Id] ";
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@UserRoleId", UserRoleId);
                parameters.Add("@language", language);
                var _data = _con.Query<UserAccessList>(query, parameters, commandType: CommandType.Text).ToList();
                foreach (var item in _data.Where(x => x.Parent_Id == 0 && x.Is_Setting_Page == false && x.Is_Mobile_Page == false).OrderBy(x => x.Order_No))
                {
                    bool _hasChildPage = false;
                    List<UserAccessList> childPages = new List<UserAccessList>();
                    foreach (var subPage in _data.Where(x => x.Parent_Id == item.WebPageId).OrderBy(x => x.Order_No))
                    {
                        childPages.Add(new UserAccessList
                        {
                            CanAccessPage = subPage.CanAccessPage,
                            Is_Setting_Page = subPage.Is_Setting_Page,
                            Is_Mobile_Page = subPage.Is_Mobile_Page,
                            Name = subPage.Name,
                            Name_EN = subPage.Name_EN,
                            Name_NO = subPage.Name_NO,
                            Name_PO = subPage.Name_PO,
                            Name_SW = subPage.Name_SW,
                            Order_No = subPage.Order_No,
                            icon = subPage.icon,
                            Parent_Id = subPage.Parent_Id,
                            WebPageId = subPage.WebPageId,
                            ID = subPage.ID
                        });
                        _hasChildPage = true;
                    }
                    mainMenus.Add(new UserAccessList
                    {
                        CanAccessPage = item.CanAccessPage,
                        Is_Setting_Page = item.Is_Setting_Page,
                        Is_Mobile_Page = item.Is_Mobile_Page,
                        Name = item.Name,
                        Name_EN = item.Name_EN,
                        Name_NO = item.Name_NO,
                        Name_PO = item.Name_PO,
                        Name_SW = item.Name_SW,
                        Order_No = item.Order_No,
                        icon = item.icon,
                        Parent_Id = item.Parent_Id,
                        WebPageId = item.WebPageId,
                        ID = item.ID,
                        HasChildPages = _hasChildPage,
                        ChildPages = childPages
                    });

                }


                //settings menus
                foreach (var item in _data.Where(x => x.Parent_Id == 0 && x.Is_Setting_Page == true && x.Is_Mobile_Page == false).OrderBy(x => x.Order_No))
                {
                    bool _hasChildPage = false;
                    List<UserAccessList> childPages = new List<UserAccessList>();
                    foreach (var subPage in _data.Where(x => x.Parent_Id == item.WebPageId).OrderBy(x => x.Order_No))
                    {
                        childPages.Add(new UserAccessList
                        {
                            CanAccessPage = subPage.CanAccessPage,
                            Is_Setting_Page = subPage.Is_Setting_Page,
                            Is_Mobile_Page = subPage.Is_Mobile_Page,
                            Name = subPage.Name,
                            Name_EN = subPage.Name_EN,
                            Name_NO = subPage.Name_NO,
                            Name_PO = subPage.Name_PO,
                            Name_SW = subPage.Name_SW,
                            Order_No = subPage.Order_No,
                            icon = subPage.icon,
                            Parent_Id = subPage.Parent_Id,
                            WebPageId = subPage.WebPageId,
                            ID = subPage.ID
                        });
                        _hasChildPage = true;
                    }
                    settingsMenus.Add(new UserAccessList
                    {
                        CanAccessPage = item.CanAccessPage,
                        Is_Setting_Page = item.Is_Setting_Page,
                        Is_Mobile_Page = item.Is_Mobile_Page,
                        Name = item.Name,
                        Name_EN = item.Name_EN,
                        Name_NO = item.Name_NO,
                        Name_PO = item.Name_PO,
                        Name_SW = item.Name_SW,
                        Order_No = item.Order_No,
                        icon = item.icon,
                        Parent_Id = item.Parent_Id,
                        WebPageId = item.WebPageId,
                        ID = item.ID,
                        HasChildPages = _hasChildPage,
                        ChildPages = childPages
                    });

                }

                //Is_Mobile_Page
                foreach (var item in _data.Where(x => x.Parent_Id == 0 && x.Is_Mobile_Page == true).OrderBy(x => x.Order_No))
                {
                    bool _hasChildPage = false;
                    List<UserAccessList> childPages = new List<UserAccessList>();
                    foreach (var subPage in _data.Where(x => x.Parent_Id == item.WebPageId).OrderBy(x => x.Order_No))
                    {
                        childPages.Add(new UserAccessList
                        {
                            CanAccessPage = subPage.CanAccessPage,
                            Is_Setting_Page = subPage.Is_Setting_Page,
                            Is_Mobile_Page = subPage.Is_Mobile_Page,
                            Name = subPage.Name,
                            Name_EN = subPage.Name_EN,
                            Name_NO = subPage.Name_NO,
                            Name_PO = subPage.Name_PO,
                            Name_SW = subPage.Name_SW,
                            Order_No = subPage.Order_No,
                            icon = subPage.icon,
                            Parent_Id = subPage.Parent_Id,
                            WebPageId = subPage.WebPageId,
                            ID = subPage.ID
                        });
                        _hasChildPage = true;
                    }
                    mobileMenus.Add(new UserAccessList
                    {
                        CanAccessPage = item.CanAccessPage,
                        Is_Setting_Page = item.Is_Setting_Page,
                        Is_Mobile_Page = item.Is_Mobile_Page,
                        Name = item.Name,
                        Name_EN = item.Name_EN,
                        Name_NO = item.Name_NO,
                        Name_PO = item.Name_PO,
                        Name_SW = item.Name_SW,
                        Order_No = item.Order_No,
                        icon = item.icon,
                        Parent_Id = item.Parent_Id,
                        WebPageId = item.WebPageId,
                        ID = item.ID,
                        HasChildPages = _hasChildPage,
                        ChildPages = childPages
                    });

                }

                userAccessResponse.main_menus = mainMenus;
                userAccessResponse.settings_menus = settingsMenus;
                userAccessResponse.mobile_web_app_menus = mobileMenus;

                return userAccessResponse;

            }
            catch
            {
                return userAccessResponse;
            }
        }

        public UserMenusResponse GetUserMenusForWeb(string language)
        {
            UserMenusResponse userMenusResponse = new UserMenusResponse();
            List<UserMenus> mainMenus = new List<UserMenus>();
            List<UserMenus> settingsMenus = new List<UserMenus>();
            try
            {
                string query = string.Empty;
                DynamicParameters parameters = new DynamicParameters();
                query = @"select wp.Path as [to],wp.Order_No,isnull(wp.Is_Setting_Page,0) as isSettings,wp.[Id] as WebPageId,wp.Parent_Id,wp.ModuleId,wp.Icon,
                            title = CASE @language
		                        When 'en' then wp.Name_EN
		                        When 'no' then wp.Name_NO
		                        When 'po' then wp.Name_PO
		                        When 'sw' then wp.Name_SW
	                        End,
                        wp.Name_EN as en_name, wp.Name_NO as no_name, wp.Name_PO as po_name, wp.Name_SW as sw_name, wp.TranslationKey as translationkey from WebPage as wp  
                        where  Is_Mobile_Page=0 and wp.IsEnabled=1";

                parameters.Add("@language", language);

                var _data = _con.Query<UserMenus>(query, parameters, commandType: CommandType.Text).ToList();
                foreach (var item in _data.Where(x => x.Parent_Id == 0 && x.isSettings == false).OrderBy(x => x.Order_No))
                {
                    bool _hasChildPage = false;
                    List<UserMenus> childPages = new List<UserMenus>();
                    foreach (var subPage in _data.Where(x => x.Parent_Id == item.WebPageId).OrderBy(x => x.Order_No))
                    {
                        childPages.Add(new UserMenus
                        {
                            isSettings = subPage.isSettings,
                            title = subPage.title,
                            to = subPage.to,
                            icon = subPage.icon,
                            Parent_Id = subPage.Parent_Id,
                            ModuleId = subPage.ModuleId,
                            WebPageId = subPage.WebPageId,
                            TranslationKey = subPage.TranslationKey,
                            En_Name = subPage.En_Name,
                            No_Name = subPage.No_Name,
                            Po_Name = subPage.Po_Name,
                            Sw_Name = subPage.Sw_Name
                        });
                        _hasChildPage = true;
                    }
                    mainMenus.Add(new UserMenus
                    {
                        isSettings = item.isSettings,
                        title = item.title,
                        to = item.to,
                        icon = item.icon,
                        ModuleId = item.ModuleId,
                        Parent_Id = item.Parent_Id,
                        WebPageId = item.WebPageId,
                        hasChildren = _hasChildPage,
                        ChildPages = childPages,
                        TranslationKey = item.TranslationKey,
                        En_Name = item.En_Name,
                        No_Name = item.No_Name,
                        Po_Name = item.Po_Name,
                        Sw_Name = item.Sw_Name
                    });

                }


                //Settings Menus
                foreach (var item in _data.Where(x => x.Parent_Id == 0 && x.isSettings == true).OrderBy(x => x.Order_No))
                {
                    bool _hasChildPage = false;
                    List<UserMenus> childPages = new List<UserMenus>();
                    foreach (var subPage in _data.Where(x => x.Parent_Id == item.WebPageId).OrderBy(x => x.Order_No))
                    {
                        childPages.Add(new UserMenus
                        {
                            isSettings = subPage.isSettings,
                            title = subPage.title,
                            to = subPage.to,
                            icon = subPage.icon,
                            ModuleId = subPage.ModuleId,
                            Parent_Id = subPage.Parent_Id,
                            TranslationKey = item.TranslationKey,
                            En_Name = item.En_Name,
                            No_Name = item.No_Name,
                            Po_Name = item.Po_Name,
                            Sw_Name = item.Sw_Name,
                            WebPageId = subPage.WebPageId,
                        });
                        _hasChildPage = true;
                    }
                    settingsMenus.Add(new UserMenus
                    {
                        isSettings = item.isSettings,
                        title = item.title,
                        ModuleId = item.ModuleId,
                        to = item.to,
                        icon = item.icon,
                        Parent_Id = item.Parent_Id,
                        WebPageId = item.WebPageId,
                        hasChildren = _hasChildPage,
                        ChildPages = childPages,
                        TranslationKey = item.TranslationKey,
                        En_Name = item.En_Name,
                        No_Name = item.No_Name,
                        Po_Name = item.Po_Name,
                        Sw_Name = item.Sw_Name
                    });

                }

                userMenusResponse.main_menus = mainMenus;

                //restrict project menu since warehouse is implemented now
                if (userMenusResponse != null && userMenusResponse.main_menus != null)
                {
                    userMenusResponse.main_menus = mainMenus.Where(x => x.ModuleId != "products" && !x.isSettings).ToList();
                }

                userMenusResponse.settings_menus = settingsMenus;

                return userMenusResponse;

                //return 

            }
            catch
            {
                return userMenusResponse;
            }
        }
        public UserMobileAppMenusResponse GetUserMenusFor_MobileWeb(string language)
        {
            UserMobileAppMenusResponse userMenusResponse = new UserMobileAppMenusResponse();
            List<UserMenus> mainMenus = new List<UserMenus>();
            List<UserMenus> mobileMenus = new List<UserMenus>();
            try
            {

                string webQuery = string.Empty;
                DynamicParameters webParameters = new DynamicParameters();
                webQuery = @"select wp.Path as [to],wp.Order_No,isnull(wp.Is_Setting_Page,0) as isSettings,wp.[Id] as WebPageId,wp.Parent_Id,wp.ModuleId,wp.Icon,
                                title = CASE @language
		                        When 'en' then wp.Name_EN
		                        When 'no' then wp.Name_NO
		                        When 'po' then wp.Name_PO
		                        When 'sw' then wp.Name_SW
	                        End,
                        wp.Name_EN as en_name, wp.Name_NO as no_name, wp.Name_PO as po_name, wp.Name_SW as sw_name, wp.TranslationKey as translationkey from WebPage as wp  
                        where  Is_Mobile_Page=0 and wp.IsEnabled=1";

                webParameters.Add("@language", language);

                var _webData = _con.Query<UserMenus>(webQuery, webParameters, commandType: CommandType.Text).ToList();
                foreach (var item in _webData.Where(x => x.Parent_Id == 0).OrderBy(x => x.Order_No))
                {
                    bool _hasChildPage = false;
                    List<UserMenus> childPages = new List<UserMenus>();
                    foreach (var subPage in _webData.Where(x => x.Parent_Id == item.WebPageId).OrderBy(x => x.Order_No))
                    {
                        childPages.Add(new UserMenus
                        {
                            isSettings = subPage.isSettings,
                            title = subPage.title,
                            to = subPage.to,
                            icon = subPage.icon,
                            Parent_Id = subPage.Parent_Id,
                            ModuleId = subPage.ModuleId,
                            WebPageId = subPage.WebPageId,
                            TranslationKey = subPage.TranslationKey,
                            En_Name = subPage.En_Name,
                            No_Name = subPage.No_Name,
                            Po_Name = subPage.Po_Name,
                            Sw_Name = subPage.Sw_Name
                        });
                        _hasChildPage = true;
                    }
                    mainMenus.Add(new UserMenus
                    {
                        isSettings = item.isSettings,
                        title = item.title,
                        to = item.to,
                        icon = item.icon,
                        ModuleId = item.ModuleId,
                        Parent_Id = item.Parent_Id,
                        WebPageId = item.WebPageId,
                        hasChildren = _hasChildPage,
                        ChildPages = childPages,
                        TranslationKey = item.TranslationKey,
                        En_Name = item.En_Name,
                        No_Name = item.No_Name,
                        Po_Name = item.Po_Name,
                        Sw_Name = item.Sw_Name
                    });

                }


                string query = string.Empty;
                DynamicParameters parameters = new DynamicParameters();

                query = @"select wp.Path as [to],wp.[Id] as WebPageId,wp.Order_No,isnull(wp.Is_Setting_Page,0) as isSettings,wp.Parent_Id,wp.ModuleId,wp.Icon,
                            title = CASE @language
		                        When 'en' then wp.Name_EN
		                        When 'no' then wp.Name_NO
		                        When 'po' then wp.Name_PO
		                        When 'sw' then wp.Name_SW
	                        End,
                            1 as [type], wp.Name_EN as en_name, wp.Name_NO as no_name, wp.Name_PO as po_name, wp.Name_Sw as sw_name, wp.TranslationKey as translationkey  from WebPage as wp  where  Is_Mobile_Page=1 and wp.IsEnabled=1
                        union all
                        select Url as [to],-1 as WebPageId,Order_No,0 as Is_Setting_Page,0 as Parent_Id,ModuleId,Icon,name as title,2 as [type], '' as en_name, '' as no_name, '' as po_name, '' as sw_name, '' as translationkey from Modules where [Type]=2 and IsEnabled=1  ";
                parameters.Add("@language", language);


                var _data = _con.Query<UserMenus>(query, parameters, commandType: CommandType.Text).ToList();
                foreach (var item in _data.Where(x => x.Parent_Id == 0).OrderBy(x => x.Order_No))
                {
                    bool _hasChildPage = false;
                    List<UserMenus> childPages = new List<UserMenus>();
                    foreach (var subPage in _data.Where(x => x.Parent_Id == item.WebPageId && x.Type == 1).OrderBy(x => x.Order_No))
                    {
                        childPages.Add(new UserMenus
                        {
                            isSettings = subPage.isSettings,
                            title = subPage.title,
                            to = subPage.to,
                            Type = subPage.Type,
                            icon = subPage.icon,
                            Parent_Id = subPage.Parent_Id,
                            ModuleId = subPage.ModuleId,
                            WebPageId = subPage.WebPageId,
                            IsEnabled = true,
                            TranslationKey = item.TranslationKey,
                            En_Name = item.En_Name,
                            No_Name = item.No_Name,
                            Po_Name = item.Po_Name,
                            Sw_Name = item.Sw_Name
                        });
                        _hasChildPage = true;
                    }
                    mobileMenus.Add(new UserMenus
                    {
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
                return userMenusResponse;

                //return 

            }
            catch
            {
                return userMenusResponse;
            }
        }
    }
}
