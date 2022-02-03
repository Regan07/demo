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
        public UserAccessService(IConfiguration configuration)
        {
            _configuration = configuration;
            _con = new SqlConnection(_configuration.GetConnectionString("DatabaseConnString"));
        }
        public List<UserAccessList> GetListAsync(int UserRoleId)
        {
            List<UserAccessList> response = new List<UserAccessList>();
            try
            {
                var query = @"SELECT ISNULL(useraccess.ID, 0) as Id, wp.[Id] as WebPageId,isnull(useraccess.CanAccessPage,0) as CanAccessPage,wp.Name_EN,wp.Name_NO,isnull(useraccess.[RoleId],@UserRoleId) as RoleId FROM WebPage as wp
                         outer apply(select usr.Id, usr.[RoleId], usr.[CanAccessPage]
                         FROM UserAccess as usr where
                         usr.IsActive = 1 and usr.WebPageId = wp.id and usr.RoleId = @UserRoleId) as useraccess
                         where wp.IsEnabled = 1 ORDER BY wp.[Order_No]";
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@UserRoleId", UserRoleId);
                return _con.Query<UserAccessList>(query, parameters, commandType: CommandType.Text).ToList();
            
            }
            catch (Exception ex)
            {
                return response;
            }
        }
    }
}
