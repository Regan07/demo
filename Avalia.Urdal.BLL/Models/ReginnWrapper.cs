using Avalia.Urdal.DAL.Models;
using System.Net;

namespace Avalia.Urdal.BLL.Models
{
    public class ReginnWrapper
    {
        
    }

    public class ReginnResponse
    {
        public HttpStatusCode StatusCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Data { get; set; }
    }

}
