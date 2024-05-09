using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Projections;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class CallHistoryService : ICallHistoryService
    {
        private readonly IDBRepository<CustomerCallHistory> _customerCallHistoryRepository;
        public CallHistoryService(IDBRepository<CustomerCallHistory> customerCallHistoryRepository)
        {
            _customerCallHistoryRepository = customerCallHistoryRepository;
        }
        public async Task<bool> UpdateLeadStatusAfter(int leadid, int updatedstatus)
        {
            try
            {

                // Find the records where LeadId matches the specified leadid and StatusAfter is null
                var recordsToUpdate = await _customerCallHistoryRepository.GetMultiple(x => x.LeadId == leadid && x.StatusAfter == null);

                foreach (var recordToUpdate in recordsToUpdate)
                {
                    // Update the lead status here
                    recordToUpdate.StatusAfter = updatedstatus; // Replace with the actual updated status

                    // Save the changes to the database
                    await _customerCallHistoryRepository.Update(recordToUpdate);
                }

                return true; // Return true to indicate success
            }
            catch (Exception ex)
            {
                // Handle exceptions here, log them, and return false to indicate an error
                // You may also want to throw an exception if necessary
                return false;
            }
        }
    }
}
