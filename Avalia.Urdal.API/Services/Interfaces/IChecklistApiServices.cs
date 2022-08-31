using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IChecklistApiServices
    {
        Task<string> DownloadFile(string fileName, string filePath);
    }
}
