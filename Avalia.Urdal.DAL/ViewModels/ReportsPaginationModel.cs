using Avalia.Urdal.DAL.Models;

namespace Avalia.Urdal.DAL.ViewModels
{
    public class ReportsPaginationModel
    {
        
    }

    public class DrainFillReportsResult : DrainFill
    {
        public string UserName { get; set; }
        public int Customer_Id { get; set; }
        public int Equipment_Id { get; set; }
        public string Equipment_Machine { get; set; }
        public string Equipment_Serial_Number { get; set; }
        public string DrainProduct_Name { get; set; }
        public string FillProduct_Name { get; set; }
    }

}
