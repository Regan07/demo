using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DTO.UserAccess;
using Dapper;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.UserAccess
{
    public class UserAccessService : IUserAccessService
    {
        private readonly IConfiguration _configuration;
        private IDbConnection _con;
        private readonly IAuthServices _authServices;
        
        public UserAccessService(IConfiguration configuration, IAuthServices authServices)
        {
            _authServices = authServices;
            _configuration = configuration;
            _con = new SqlConnection(_configuration.GetConnectionString("DatabaseConnString"));
        }
        public List<UserAccessList> GetListAsync(int UserRoleId)
        {
            List<UserAccessList> response = new List<UserAccessList>();
            try
            {
                var query = @"SELECT ISNULL(useraccess.ID, 0) as Id, wp.[Id] as WebPageId,wp.Parent_Id,isnull(useraccess.CanAccessPage,0) as CanAccessPage,wp.Name_EN,wp.Name_NO,isnull(useraccess.[RoleId],@UserRoleId) as RoleId FROM WebPage as wp
                         outer apply(select usr.Id, usr.[RoleId], usr.[CanAccessPage]
                         FROM UserAccess as usr where
                         usr.IsActive = 1 and usr.WebPageId = wp.id and usr.RoleId = @UserRoleId) as useraccess
                         where wp.IsEnabled = 1 ORDER BY  wp.[Id] ";
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@UserRoleId", UserRoleId);
                var _data = _con.Query<UserAccessList>(query, parameters, commandType: CommandType.Text).ToList();
                foreach (var item in _data.Where(x=>x.Parent_Id==0))
                {
                    bool _hasChildPage = false;
                    List<UserAccessList> childPages = new List<UserAccessList>();
                    foreach (var subPage in _data.Where(x => x.Parent_Id == item.WebPageId))
                    {
                        childPages.Add(new UserAccessList
                        {
                            CanAccessPage = subPage.CanAccessPage,
                            Is_Setting_Page = subPage.Is_Setting_Page,
                            Name_EN = subPage.Name_EN,
                            Name_NO = subPage.Name_NO,
                            Parent_Id = subPage.Parent_Id,
                            WebPageId = subPage.WebPageId,
                            ID = subPage.ID
                        });
                        _hasChildPage = true;
                    }
                    response.Add(new UserAccessList
                    {
                        CanAccessPage = item.CanAccessPage,
                        Is_Setting_Page = item.Is_Setting_Page,
                        Name_EN = item.Name_EN,
                        Name_NO = item.Name_NO,
                        Parent_Id = item.Parent_Id,
                        WebPageId = item.WebPageId,
                        ID = item.ID,
                        HasChildPages= _hasChildPage,
                        ChildPages= childPages
                    });
                    
                }
                return response;
            
            }
            catch (Exception ex)
            {
                return response;
            }
        }

        public List<UserMenus> GetUserMenus(string language,bool menuForMobileWebApp)
        {
            List<UserMenus> response = new List<UserMenus>();
            try
            {
                var query = @"select wp.Path,wp.ModuleId,wp.Icon, IIF(@language='no',wp.Name_NO,wp.Name_EN ) as Name from UserAccess as useraccess
			inner join
			WebPage as wp on wp.id=useraccess.WebPageId and Is_Mobile_Page=@menuForMobileWebApp
			inner join
			[User] as usr on usr.Role_Id=useraccess.RoleId and usr.Id=@userId";
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@language", language);
                parameters.Add("@menuForMobileWebApp", menuForMobileWebApp);
                parameters.Add("@userId", _authServices.GetUserId());
                return _con.Query<UserMenus>(query, parameters, commandType: CommandType.Text).ToList();

            }
            catch (Exception ex)
            {
                return response;
            }
        }
    }
}
