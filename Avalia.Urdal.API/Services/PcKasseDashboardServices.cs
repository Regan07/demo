using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Services
{
    public class PcKasseDashboardServices : IPcKasseDashboardServices
    {
        private readonly IDBRepository<Order> _ordersRepository;
        private readonly IDBRepository<User> _usersRepository;

        public PcKasseDashboardServices(IDBRepository<Order> ordersRepository,
            IDBRepository<User> usersRepository)
        {
            _ordersRepository = ordersRepository;
            _usersRepository = usersRepository;
        }

        public List<BarChart> EmployeeSalesData()
        {
            var sales = new List<BarChart>();

            return sales;
        }
    }
}
