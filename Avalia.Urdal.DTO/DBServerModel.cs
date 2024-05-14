using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DTO
{

    public interface IDBServerOptions
    {
        List<DBServerModel> DBServers { get; set; }
    }

    public class DBServerOptions : IDBServerOptions
    {
        public List<DBServerModel> DBServers { get; set; }
    }


    public class DBServerModel
    {
        public string Id { get; set; }
        public string DatabaseConnString { get; set; }
    }


}
