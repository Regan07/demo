using System;
using System.Collections.Generic;

namespace Avalia.Urdal.BLL.Models
{
    public class BoligmappaWrapper
    {

    }

    public class BoligmappaAuthTokenResponse
    {
        public string access_token { get; set; }
        public string id_token { get; set; }
        public string token_type { get; set; }
        public int expires_in { get; set; }
        public int refresh_expires_in { get; set; }
        public string refresh_token { get; set; }
        public string scope { get; set; }
    }

    public class BoligmappaErrorResponse
    {
        public bool success { get; set; }
        public string code { get; set; }
    }


    public class BoligmappaResponse<T>
    {
        public bool success { get; set; }
        public T response { get; set; }
    }

    public class BoligmappaPlantCreateModel 
    {
        public string boligmappaNumber { get; set; }
    }

    public class BoligmappaPlant
    {
        public string boligmappaNumber { get; set; }
        public int plantId { get; set; }
        public DateTime createdDate { get; set; }
        public string type { get; set; }
        public BoligmappaProperty property { get; set; }
        public BoligmappaBuilding building { get; set; }
    }

    

    public class BoligmappaBuilding
    {
        public int buildingNumber { get; set; }
        public List<BoligmappaAddress> addresses { get; set; }
    }

    

     public class BoligmappaChapterTag
    {
        public int id { get; set; }
        public string tagName { get; set; }
        public string tagDescription { get; set; }
    }
    public class BoligmappaRoomResponseModel
    {
        public int id { get; set; }
        public string title { get; set; }
        public string description { get; set; }
    }

    public class BoligmappaRecordBasicInfo
    {
        public int id { get; set; }
        public string name { get; set; }
    }

    

    public class BoligmappaFile
    {
        public int id { get; set; }
        public string fileName { get; set; }
        public string title { get; set; }
        public string description { get; set; }
        public string orderNumber { get; set; }
        public bool isVisibleInBoligmappa { get; set; }
        public string uploadLink { get; set; }
        public string downloadLink { get; set; }
        public List<BoligmappaChapterTag> chapterTags { get; set; }
        public BoligmappaRecordBasicInfo professionType { get; set; }
        public BoligmappaRecordBasicInfo documentType { get; set; }
        public List<BoligmappaRoom> rooms { get; set; }
    }

    public class BoligmappaRoom
    {
        public int id { get; set; }
        public string title { get; set; }
        public BoligmappaRoomType roomType { get; set; }
        public string description { get; set; }
    }

    public class BoligmappaRoomType
    {
        public int id { get; set; }
        public string type { get; set; }
    }

    public class BoligmappaStreet
    {
        public string id { get; set; }
        public int streetNumber { get; set; }
        public string streetName { get; set; }
        public string postalCode { get; set; }
        public string postalPlace { get; set; }
        public int municipalityNumber { get; set; }
        public string municipalityName { get; set; }
    }

    public class BoligmappaAddress
    {
        public string id { get; set; }
        public int houseNumber { get; set; }
        public string houseSubNumber { get; set; }
        public string streetName { get; set; }
        public string postalCode { get; set; }
        public string postalPlace { get; set; }
    }

    public class BoligmappaProperty
    {
        public string propertyType { get; set; }
        public string unitNumber { get; set; }
        public int? mainBuildingNumber { get; set; }
        public string boligmappaNumber { get; set; }
        public BoligmappaAddress address { get; set; }
        public BoligmappaCadastre cadastre { get; set; }
        public BoligmappaShare share { get; set; }
        public BoligmappaPropertyFacts propertyFacts { get; set; }
        public List<BoligmappaPropertyOwner> propertyOwners { get; set; }
    }

    public class BoligmappaCadastre
    {
        public string id { get; set; }
        public int knr { get; set; }
        public int gnr { get; set; }
        public int bnr { get; set; }
        public int fnr { get; set; }
        public int snr { get; set; }
    }

    public class BoligmappaPropertyFacts
    {
        public int usableArea { get; set; }
        public int numberOfBathrooms { get; set; }
        public int numberOfWCs { get; set; }
        public int numberOfRooms { get; set; }
    }

    public class BoligmappaPropertyOwner
    {
        public string id { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
    }
    public class BoligmappaShare
    {
        public string id { get; set; }
        public int organizationNumber { get; set; }
        public int shareNumber { get; set; }
    }
}
