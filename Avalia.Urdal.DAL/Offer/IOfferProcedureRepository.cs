using Avalia.Urdal.DTO.Offer;
using Dapper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Avalia.Urdal.DAL.Offer
{
    public interface IOfferProcedureRepository
    {
        int GetPaginationCount(DynamicParameters parameters);
        List<OfferPaginationModel> GetList(DynamicParameters parameters);
    }
}
