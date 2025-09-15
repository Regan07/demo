using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IDigiQuipServices
    {
        Task<Equipment> SyncEquipment(string tenantDomain, Equipment equipment, EquipmentModel model, EquipmentFabricate fabricateObj);
        Task<Inspection> CreateActionAndActionDocument(string domain, int inspectionHistoryId, Inspection inspection, string filePath);
        Task<List<DigiQuipAssetWithAssetType>> FindAssetsBySerialNumber(string serialNumber, string fabricate, string model);
        Task<DigiQuipIdentifierWithExternalContent> GetIdentifier(string accessToken, string identityValue, string qrCodeSource);
        Task<DigiQuipAssetWithIdentifiers> GetAsset(string assetId);
    }
}
