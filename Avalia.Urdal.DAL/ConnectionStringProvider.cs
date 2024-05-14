using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DTO;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DAL
{
    public class ConnectionStringProvider : IConnectionStringProvider
    {
        private readonly IDBServerOptions _dBServerOptions;

        public ConnectionStringProvider(IDBServerOptions dBServerOptions) 
        {
            _dBServerOptions = dBServerOptions;
        }

        public string GetConnectionString(string serverId)
        {
            var dbServers = _dBServerOptions.DBServers;
            if (dbServers == null || dbServers.Count == 0)
            {
                throw new Exception("No DB server config found!");
            }

            var dbServerObj = dbServers.FirstOrDefault(x => x.Id == serverId);
            if (dbServerObj == null)
            {
                dbServerObj = dbServers.FirstOrDefault();
            }

            if (dbServerObj == null)
            {
                throw new Exception("No default DB server config found!");
            }

            return dbServerObj.DatabaseConnString;
        }
    }
}
