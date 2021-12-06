using Avalia.Urdal.API.Models;
using System;
namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IErrorTrackerService
    {
        void LogError(string mesage, string errorTitle, ErrorPriority LogType);
        void LogError(Exception ex, string errorTitle, ErrorPriority LogType);
    }
}
