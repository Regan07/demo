using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Models
{
    public class FTPConfiguration : IFTPConfiguration
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string Address { get; set; }
        public bool Is_Sftp { get; set; }
    }
}
