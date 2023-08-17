using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.IO;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class InspectionServices : IInspectionServices
    {
        private readonly IDocumentManagementServices _documentManagementServices;
        private readonly ISharePointFolderNames _sharePointFolderNames;
        public InspectionServices(
            IDocumentManagementServices documentManagementServices,
            ISharePointFolderNames sharePointFolderNames
            )
        {
            _documentManagementServices = documentManagementServices;
            _sharePointFolderNames = sharePointFolderNames;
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
                    string inspectionFolderPath = await _documentManagementServices.FindOrCreateFolder(inspection.SharePoint_Id, inspection.AzureSharePath, _sharePointFolderNames.InspectionFolder);
                    if (inspectionFolderPath != null)
                    {
                        string respectiveinspectionPath = await _documentManagementServices.FindOrCreateFolder(inspectionFolderPath, inspectionFolderPath, Constants.INSPECTION_HISTORY);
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
            }
            return null;
        }
    }
}
