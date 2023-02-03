using Avalia.Urdal.API.Models;
using System.IO;

namespace Avalia.Urdal.API.Helpers
{
    public static class ModuleImagesHelper
    {

        public static string ORDER_LOCATION = "projects";
        public static string GetOfferPathAndFilename(string domain, string webRootPath, string offerId, string filename)
        {
            string mainPath = Path.Combine(webRootPath, domain, Constants.OFFER_LOCATION, offerId);
            if (!Directory.Exists(mainPath))
            {
                Directory.CreateDirectory(mainPath);
            }
            return $"/{domain}/{Constants.OFFER_LOCATION}/{offerId}/{filename}";
        }

        public static string GetOfferPathAndFilenameForChunk(string domain, string webRootPath, string offerId, string filename)
        {

            string mainPath = Path.Combine(webRootPath, domain, $"{Constants.OFFER_LOCATION}_chunks", offerId);
            if (!Directory.Exists(mainPath))
            {
                Directory.CreateDirectory(mainPath);
            }

            return $"/{domain}/{Constants.OFFER_LOCATION}_chunks/{offerId}/{filename}";
        }

        public static string GetEquipmentPathAndFilename(string domain, string webRootPath, string equipmentId, string filename)
        {
            string mainPath = Path.Combine(webRootPath, domain, Constants.EQUIPMENT_LOCATION, equipmentId);
            if (!Directory.Exists(mainPath))
            {
                Directory.CreateDirectory(mainPath);
            }

            return $"/{domain}/{Constants.EQUIPMENT_LOCATION}/{equipmentId}/{filename}";
        }

        public static string GetEquipmentPathAndFilenameForChunk(string domain, string webRootPath, string equipmentId, string filename)
        {
            string mainPath = Path.Combine(webRootPath, domain, $"{Constants.EQUIPMENT_LOCATION}_chunks", equipmentId);
            if (!Directory.Exists(mainPath))
            {
                Directory.CreateDirectory(mainPath);
            }

            return $"/{domain}/{Constants.EQUIPMENT_LOCATION}_chunks/{equipmentId}/{filename}";
        }

        // later we have have to move the order images into their domain folder
        public static string GetOrderPathAndFilename(string domain, string webRootPath, string orderId, string filename)
        {
            string mainPath = Path.Combine(webRootPath, $"{ORDER_LOCATION}", orderId);
            if (!Directory.Exists(mainPath))
            {
                Directory.CreateDirectory(mainPath);
            }
            return $"/{ORDER_LOCATION}/{orderId}/{filename}";
        }

        public static string GetOrderPathAndFilenameForChunk(string webRootPath, string orderId, string filename)
        {
            string mainPath = Path.Combine(webRootPath, $"{ORDER_LOCATION}_chunks", orderId);
            if (!Directory.Exists(mainPath))
            {
                Directory.CreateDirectory(mainPath);
            }
            return $"/{ORDER_LOCATION}_chunks/{orderId}/{filename}";
        }
    }
}
