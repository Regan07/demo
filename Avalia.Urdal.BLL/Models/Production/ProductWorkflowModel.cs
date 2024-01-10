using Avalia.Urdal.DAL.Models;

namespace Avalia.Urdal.BLL.Models.Production
{
    public class ProductWorkflowModel : ProductWorkFlow
    {
        public bool Is_Used_In_Order { get; set; }
    }

    public class WorkTypeWithStep
    {
        public bool HasFirstStep { get; set; }
        public bool HasLastStep { get; set; }
    }
}
