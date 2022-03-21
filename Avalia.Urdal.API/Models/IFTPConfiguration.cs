using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Models
{
    public interface IFTPConfiguration
    {
        string Username { get; set; }
        string Password { get; set; }
        string Address { get; set; }
        bool Is_Sftp { get; set; }
    }
}
