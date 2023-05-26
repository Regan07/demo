namespace Avalia.Urdal.API.Models
{
    public class BaseModel
    {
        public int id { get; set; }
    }

    public class EditImageModel
    {
        public int id { get; set; }
        public string base64content { get; set; }
    }

}
