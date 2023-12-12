using Avalia.Urdal.DAL.AdminModels;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Threading.Tasks;
using System.Threading;
using System;
using Avalia.Urdal.API.Models;
using Azure.Core;
using Avalia.Urdal.API.Services.Interfaces;

namespace Avalia.Urdal.API.Services
{
    public class DnbCurrencyServices : IDnbCurrencyServices
    {
        private readonly IDnbAPIConfiguration _uniMicroAPIConfiguration;
        public DnbCurrencyServices()
        {
            //
        }


        
    }
}
