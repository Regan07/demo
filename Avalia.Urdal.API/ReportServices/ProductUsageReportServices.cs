using Avalia.Urdal.API.ReportServices.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.ReportServices
{
    public class ProductUsageReportServices : IProductUsageReportServices
    {
        private readonly IDBRepository<OrderOverview> _orderOverviewRepository;
        public ProductUsageReportServices(IDBRepository<OrderOverview> orderOverviewRepository)
        {
            _orderOverviewRepository = orderOverviewRepository;
        }


    }
}
