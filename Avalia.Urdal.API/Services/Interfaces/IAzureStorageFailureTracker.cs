using System;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces;

public interface IAzureStorageFailureTracker
{
    Task RecordFailure(string operation, Exception exception);
}
