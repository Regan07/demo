using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IOpenCallbackServices
    {
        List<OrderProduct> ConstructOrderProducts(string productsHtml);
    }
}
