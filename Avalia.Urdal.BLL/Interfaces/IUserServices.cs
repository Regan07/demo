using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL.Interfaces
{
    public interface IUserServices
    {
        Task<User> GetById(int id);
        Task<IEnumerable<User>> GetAll();
        Task<IEnumerable<ActiveUserModel>> GetAllActiveUsers();
        Task<User> Add(User obj);
        Task<User> Update(int id, [FromBody] Dictionary<string, object> parameters);
        Task<User> Update(User obj);
        Task<User> Update(User obj, [FromBody] Dictionary<string, object> parameters);
        Task<ActionResult<bool>> Delete(int id, string domain);
        Task<ActionResult<bool>> Delete(User obj, string domain);
        Task<bool> DeleteMultiple(MultipleIntIds ids, string domain);
    }
}
