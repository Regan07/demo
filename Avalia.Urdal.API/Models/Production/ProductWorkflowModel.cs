using Avalia.Urdal.DAL.Models;

namespace Avalia.Urdal.API.Models.Production
{
    public class ProductWorkflowModel : ProductWorkFlow
    {
        public bool Is_Used_In_Order { get; set; }
    }
}
