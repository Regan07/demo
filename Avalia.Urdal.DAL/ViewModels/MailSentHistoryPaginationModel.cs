using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.Extensions;
using Newtonsoft.Json;
using System;

namespace Avalia.Urdal.DAL.ViewModels
{
    public class MailSentHistoryPaginationModel : MailSentHistory
    {
        public int? Total { get; set; }
       
    }
}
