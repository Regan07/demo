namespace Avalia.Urdal.API.Models
{
    public class BaseModel
    {
        public int id { get; set; }
    }

    public class EquipmentEditImageModel
    {
        public int id { get; set; }
        public string base64content { get; set; }
    }

}
