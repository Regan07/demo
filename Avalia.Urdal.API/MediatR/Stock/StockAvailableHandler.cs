using System.Threading.Tasks;
using System.Threading;
using System;
using MediatR;
using Avalia.Urdal.BLL.Models;
using System.Collections.Generic;
using Avalia.Urdal.API.Services.Interfaces;

namespace Avalia.Urdal.API.MediatR.Stock
{
    public class StockAvailableHandler : IRequestHandler<StockAvailableCommand, List<StockWrapper>>
    {
        private readonly IStockServices _stockService;

        public StockAvailableHandler(IStockServices stockService)
        {
            _stockService = stockService;
        }

        public async Task<List<StockWrapper>> Handle(StockAvailableCommand request, CancellationToken cancellationToken)
        {
            return await _stockService.GetStockDataForProducts(request.StockFilter);
        }
    }
}
