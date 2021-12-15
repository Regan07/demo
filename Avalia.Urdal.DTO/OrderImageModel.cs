using System;

namespace Avalia.Urdal.DTO
{
    public class OrderImageModel
    {
         
        public  int Id { get; set; }
        public  int Order_Id { get; set; }
        public  string File_Name { get; set; }
        public  string File_Path { get; set; }
        public  string Comment { get; set; }
        public  int? Type_Id { get; set; }
        public  DateTime? Created_On { get; set; }
        public  int? Created_By { get; set; }
        public  string ImageType { get; set; }
        private string image_Url;
        public  string Image_Url {
            get
            {
                return image_Url+"?id="+DateTime.Now.ToString("yyyyMMddHHmmssfff");
            }
            set
            {
                    image_Url = value;
            }
        }
        public string Name { get; set; }
        public string Taken_With { get; set; }
        public DateTime? Taken_Date { get; set; }
    }
    public class OrderImageSearchFilter : BaseSearchFilter
    {
        public string Order_Id { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public int Created_By { get; set; }
    }
}
