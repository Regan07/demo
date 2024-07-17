using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class InspectionServices : IInspectionServices
    {
        private readonly IDBRepository<Equipment> _equipmentRepository;

        private readonly IDocumentManagementServices _documentManagementServices;
        public InspectionServices(
            IDBRepository<Equipment> equipmentRepository,
            IDocumentManagementServices documentManagementServices
            )
        {
            _equipmentRepository = equipmentRepository;
            _documentManagementServices = documentManagementServices;
        }
        public async Task<SharePointIdAndAzurePath> UploadInspectionHistoryPdfToDMS(Inspection inspection, string fileName)
        {
            string tempDir = CommonHelper.GetTempFolderPath();
            string pdfPath = Path.Combine(tempDir, fileName);
            if (File.Exists(pdfPath) && inspection.ControlNumber != null)
            {
                string parentId = inspection.SharePoint_Id;
                if (string.IsNullOrEmpty(parentId))
                {
                    parentId = inspection.AzureSharePath;
                }
                if (!string.IsNullOrEmpty(parentId))
                {
                    string respectiveinspectionPath = await _documentManagementServices.FindOrCreateFolder(inspection.SharePoint_Id, inspection.AzureSharePath, Constants.INSPECTION_HISTORY);
                    if (!string.IsNullOrEmpty(respectiveinspectionPath))
                    {
                        string newPdfPath = Path.Combine(tempDir, $"{Path.GetFileNameWithoutExtension(pdfPath)}-{DateTime.Now.ToString("dd.MM.yyyy HH.mm.ss")}.pdf");

                        if (File.Exists(newPdfPath))
                        {
                            File.Delete(newPdfPath);
                        }

                        File.Copy(pdfPath, newPdfPath, true);

                        if (File.Exists(newPdfPath))
                        {
                            var result = await _documentManagementServices.UploadFile(respectiveinspectionPath, newPdfPath, null);
                            return result;
                        }
                    }
                }
            }
            return null;
        }


        public async Task<List<int>> CreateInspectionsFromEquipment(List<int> equipment_ids)
        {
            List<int> createdInspectionIds = new List<int>();
            var createdOrders = new List<Order>();
            if (equipment_ids != null && equipment_ids.Any())
            {
                var allEquipments = await _equipmentRepository.GetMultiple(x => equipment_ids.Contains(x.Id));
            }

            return createdInspectionIds;
        }
    }
}
