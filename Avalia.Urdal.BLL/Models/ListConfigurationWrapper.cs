using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;

namespace Avalia.Urdal.BLL.Models
{
    public class ListConfigurationWrapper
    {
    }

    public class ListConfigurationWithCustom
    {
        public ListConfiguration Default { get; set; }
        public ListConfiguration Custom { get; set; }
    }
}
