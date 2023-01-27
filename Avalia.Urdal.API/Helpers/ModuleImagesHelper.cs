using Avalia.Urdal.API.Models;
using System.IO;

namespace Avalia.Urdal.API.Helpers
{
    public static class ModuleImagesHelper
    {

        public static string GetOfferPathAndFilename(string domain, string webRootPath, string offerId, string filename)
        {
            string mainPath = Path.Combine(webRootPath, domain, Constants.OFFER_LOCATION, offerId);
            if (!Directory.Exists(mainPath))
            {
                Directory.CreateDirectory(mainPath);
            }
            return $"/{domain}/{Constants.OFFER_LOCATION}/{offerId}/{filename}";
        }


        public static string GetOrderPathAndFilename(string domain, string webRootPath, string orderId, string filename)
        {

            string mainPath = webRootPath + "/projects/" + orderId;
            if (!Directory.Exists(mainPath))
            {
                Directory.CreateDirectory(mainPath);
            }
            return "/projects/" + orderId + "/" + filename;
        }

        public static string GetOrderPathAndFilenameForChunk(string domain, string webRootPath, string orderId, string filename)
        {

            string mainPath = Path.Combine(webRootPath, domain, "projects_chunks", orderId);
            if (!Directory.Exists(mainPath))
            {
                Directory.CreateDirectory(mainPath);
            }
            return $"{domain}/projects_chunks/{orderId}/{filename}";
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
    }
}
