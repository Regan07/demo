using Avalia.Urdal.DAL.Models;

namespace Avalia.Urdal.DAL.ViewModels
{
    public class BackgroundJobPaginationModel : BackgroundJob
    {
        public string CreatedBy_Name { get; set; }
        public int Total { get; set; }

    }
}
