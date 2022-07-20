using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface ISmsServices
    {
        List<SmsViewModel> GetMessages(string phonenumber);
        SmsViewModel SendMessage(SmsSendModel model);
    }
}
