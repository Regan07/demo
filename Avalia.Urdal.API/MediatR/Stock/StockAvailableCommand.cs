using Avalia.Urdal.BLL.Models;
using MediatR;
using System.Collections.Generic;

namespace Avalia.Urdal.API.MediatR.Stock
{
    public class StockAvailableCommand : IRequest<List<StockWrapper>>
    {
        public StockListFilter StockFilter { get; set; }
    }
}
