using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.Extensions;
using Newtonsoft.Json;
using System;

namespace Avalia.Urdal.DAL.ViewModels
{
    public class SmsSentTrackPaginationModel : SmsSentTrack
    {
        public int? Total { get; set; }
       
    }
}
