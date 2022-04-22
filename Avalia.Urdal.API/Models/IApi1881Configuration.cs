using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Models
{
    public interface IApi1881Configuration
    {
        string ApiUrl { get; set; }
        string AccessToken { get; set; }
        string WebhookUrl { get; set; }
        string WebhookSecretToken { get; set; }
    }

    public class Api1881Configuration : IApi1881Configuration
    {
        public string ApiUrl { get; set; }
        public string AccessToken { get; set; }
        public string WebhookUrl { get; set; }
        public string WebhookSecretToken { get; set; }
    }
}
