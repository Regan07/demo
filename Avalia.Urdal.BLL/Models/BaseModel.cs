namespace Avalia.Urdal.BLL.Models
{
    public class BaseModel
    {
        public int id { get; set; }
        public string ChecklistImageUrl { get; set; }
    }

    public class EditImageModel
    {
        public int id { get; set; }
        public string base64content { get; set; }
    }

    public class CommonImageProps
    {
        public string File_Name { get; set; }
        public string File_Path { get; set; }
        public string Comment { get; set; }
        public int? Type_Id { get; set; }
        public DateTime? Created_On { get; set; }
        public int? Created_By { get; set; }
        public string ImageType { get; set; }
        public string Image_Url { get; set; }
        public string Taken_With { get; set; }
        public  string UploadedBy { get; set; }
        public DateTime? Taken_Date { get; set; }
        public bool? IsUnderProcessing { get; set; }
    }

}
