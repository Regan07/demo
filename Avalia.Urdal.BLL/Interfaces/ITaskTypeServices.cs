using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL.Interfaces
{
    public interface ITaskTypeServices
    {
        Task<TaskType> GetById(int id);
        Task<IEnumerable<TaskType>> GetAll();
        Task<IEnumerable<TaskType>> GetActive();
        Task<TaskType> Add(TaskType obj);
        Task<TaskType> Update(TaskType obj, Dictionary<string, object> parameters);
        Task<bool> Delete(TaskType obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
