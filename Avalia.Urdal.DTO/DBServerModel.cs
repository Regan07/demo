using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DTO
{



    public class DBServerModel
    {
        public string Id { get; set; }
        public string DatabaseConnString { get; set; }
    }

    public interface IDBServerModelList
    {
        List<DBServerModel> DBServers { get; set; }
    }

    public class DBServerModelList : IDBServerModelList
    {
        public List<DBServerModel> DBServers { get; set; }
    }
}
