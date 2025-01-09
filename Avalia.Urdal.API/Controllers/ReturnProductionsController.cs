using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.BLL.Models.Production;
using Avalia.Urdal.API.Services.Production;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Projections;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Avalia.Urdal.API.Services.Interfaces;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class ReturnProductionsController : ControllerBase
    {
        private readonly IDBRepository<ReturnProduction> _returnProductionManipulations;
        private readonly IDBRepository<ReturnProductionItem> _returnProductionItemManipulations;

        private readonly IReturnProductionServices _returnProductionServices;

        public ReturnProductionsController(IDBRepository<ReturnProduction> returnProductionManipulations,
                                            IDBRepository<ReturnProductionItem> returnProductionItemManipulations,
                                            IReturnProductionServices returnProductionServices)
        {
            _returnProductionManipulations = returnProductionManipulations;
            _returnProductionItemManipulations = returnProductionItemManipulations;
            _returnProductionServices = returnProductionServices;
        }

        [HttpGet]
        [Route("get_return_production")]
        public async Task<ActionResult<ReturnProductionView>> GetReturnProductionAsync(
            [FromServices] IDBProcedureRepository dBProcedureManipulations,
            [FromServices] IDBRepository<Product> productPackagesRepository,
            [FromServices] IDBRepository<ProductUnit> productUnitsRepository,
            int order_id, int product_production_id, string status)
        {
            ReturnProductionView returnProductionWrapper = new ReturnProductionView();
            var returnProductionObj = await _returnProductionManipulations.GetSingle(x => x.Order_Id == order_id && x.Product_Production_Id == product_production_id && x.Status != null && x.Status.Equals(status));
            if (returnProductionObj != null)
            {
                returnProductionWrapper.ReturnProduction = returnProductionObj;
                returnProductionWrapper.ReturnProductionItems = new List<ReturnItemWithStocks>();
                returnProductionWrapper.TakeProductionItems = new List<ReturnItemWithStocks>();

                var productsStock = await dBProcedureManipulations.GetProductStockModels();
                var allProducts = await productPackagesRepository.GetAllWithProjection<DTO_ProductSimplifiedModelWithUnit>();
                var allUnits = await productUnitsRepository.GetAll();

                var returnProductionItems = await _returnProductionItemManipulations.GetMultiple(x => x.ReturnProduction_Id == returnProductionObj.Id && x.Section.Equals(Constants.RETURN_PRODUCTION_SECTION_RETURN));
                if (returnProductionItems != null && returnProductionItems.Count() > 0)
                {
                    foreach (var item in returnProductionItems)
                    {
                        ReturnItemWithStocks returnItemWithStocks = new ReturnItemWithStocks();
                        returnItemWithStocks.Comments = item.Comments;
                        returnItemWithStocks.Id = item.Id;
                        returnItemWithStocks.LocationId = item.LocationId;
                        returnItemWithStocks.Product_Id = item.Product_Id;
                        returnItemWithStocks.Qty = item.Qty;
                        returnItemWithStocks.ReturnProduction_Id = item.ReturnProduction_Id;
                        returnItemWithStocks.Section = item.Section;
                        returnItemWithStocks.WarehouseId = item.WarehouseId;

                        var productObj = allProducts.FirstOrDefault(x => x.Id == item.Product_Id);

                        if (productObj != null && productObj.StockItem == true)
                        {
                            returnItemWithStocks.ProductInStocks = productsStock.Where(x => x.ProductId == item.Product_Id && x.OnStock > 0).ToList();
                        }
                        else
                        {
                            returnItemWithStocks.ProductInStocks = new List<DTO.Production.ProductStockModel>();
                        }

                        if (productObj != null && productObj.UnitId != null)
                        {
                            var unitObj = allUnits.FirstOrDefault(x => x.Id == productObj.UnitId);
                            if (unitObj != null)
                            {
                                returnItemWithStocks.Unit = unitObj.Name;
                            }
                        }
                        returnProductionWrapper.ReturnProductionItems.Add(returnItemWithStocks);
                    }
                }

                var takeProductionItems = await _returnProductionItemManipulations.GetMultiple(x => x.ReturnProduction_Id == returnProductionObj.Id && x.Section.Equals(Constants.RETURN_PRODUCTION_SECTION_TAKE));
                if (takeProductionItems != null && takeProductionItems.ToList().Count > 0)
                {
                    foreach (var item in takeProductionItems)
                    {
                        ReturnItemWithStocks returnItemWithStocks = new ReturnItemWithStocks();
                        returnItemWithStocks.Comments = item.Comments;
                        returnItemWithStocks.Id = item.Id;
                        returnItemWithStocks.LocationId = item.LocationId;
                        returnItemWithStocks.Product_Id = item.Product_Id;
                        returnItemWithStocks.Qty = item.Qty;
                        returnItemWithStocks.ReturnProduction_Id = item.ReturnProduction_Id;
                        returnItemWithStocks.Section = item.Section;
                        returnItemWithStocks.WarehouseId = item.WarehouseId;

                        var productObj = allProducts.FirstOrDefault(x => x.Id == item.Product_Id);

                        if (productObj != null && productObj.StockItem == true)
                        {
                            returnItemWithStocks.ProductInStocks = productsStock.Where(x => x.ProductId == item.Product_Id && x.OnStock > 0).ToList();
                        } else
                        {
                            returnItemWithStocks.ProductInStocks = new List<DTO.Production.ProductStockModel>();
                        }

                        if (productObj != null && productObj.UnitId != null)
                        {
                            var unitObj = allUnits.FirstOrDefault(x => x.Id == productObj.UnitId);
                            if (unitObj != null)
                            {
                                returnItemWithStocks.Unit = unitObj.Name;
                            }
                        }

                        returnProductionWrapper.TakeProductionItems.Add(returnItemWithStocks);
                    }
                }
            }
            return returnProductionWrapper;
        }

        [HttpGet]
        [Route("is_having_return_production")]
        public async Task<ActionResult<bool>> HavingReturnProductionAsync(int order_id, int product_production_id, string status)
        {
            bool havingReturn = false;
            var returnProductionObj = await _returnProductionManipulations.GetSingle(x => x.Order_Id == order_id && x.Product_Production_Id == product_production_id && x.Status != null && x.Status.Equals(status));
            if (returnProductionObj != null)
            {
                havingReturn = true;
            }
            return havingReturn;
        }

        [HttpPost]
        [Route("save_return_production")]
        public async Task<ActionResult<ReturnProductionWrapper>> SaveReturnProductionAsync([FromServices] IDBRepository<WarehouseLocation> locationManipulations,
                                                                                           [FromServices] IDBRepository<ReturnProductionHistory> returnProductionHistoryManipulations,
                                                                                           ReturnProductionWrapper model)
        {
            ReturnProductionWrapper productionWrapper = new ReturnProductionWrapper();
            if (model != null && model.ReturnProduction != null)
            {
                bool canDoReturn = false;
                if (model.TakeProductionItems != null && model.TakeProductionItems.Count > 0)
                {
                    if (model.TakeProductionItems.Any(x => x.Qty > 0))
                    {
                        canDoReturn = true;
                    }
                }
                if (model.ReturnProductionItems != null && model.ReturnProductionItems.Count > 0)
                {
                    if (model.ReturnProductionItems.Any(x => x.Qty > 0))
                    {
                        canDoReturn = true;
                    }
                }

                if (canDoReturn)
                {
                    var returnProduction = model.ReturnProduction;
                    if (returnProduction.Id == 0)
                    {
                        returnProduction = await _returnProductionManipulations.Add(returnProduction);
                    }
                    else
                    {
                        //update the return production record
                        var existingObj = await _returnProductionManipulations.GetSingle(x => x.Id == returnProduction.Id);
                        if (existingObj != null)
                        {
                            existingObj.Date = returnProduction.Date;
                            returnProduction = await _returnProductionManipulations.Update(existingObj, new Dictionary<string, object>());
                        }
                    }
                    productionWrapper.ReturnProduction = returnProduction;
                    productionWrapper.ReturnProductionItems = new List<ReturnProductionItem>();
                    productionWrapper.TakeProductionItems = new List<ReturnProductionItem>();

                    var allLocations = await locationManipulations.GetAll();
                    #region ReturnItems
                    //handle all return items
                    if (model.ReturnProductionItems != null && model.ReturnProductionItems.Count > 0)
                    {
                        productionWrapper = await _returnProductionServices.ManageReturnAndTakeOutProductAsync(model.ReturnProductionItems, returnProduction, productionWrapper, model.ReturnProduction.Order_Id, 2);
                    }
                    #endregion ReturnItems

                    #region TakeItems
                    //handle all return items
                    if (model.TakeProductionItems != null && model.TakeProductionItems.Count > 0)
                    {
                        productionWrapper = await _returnProductionServices.ManageReturnAndTakeOutProductAsync(model.TakeProductionItems, returnProduction, productionWrapper, model.ReturnProduction.Order_Id, 1);
                    }

                    #endregion TakeItems

                    //Add history
                    ReturnProductionHistory history = new ReturnProductionHistory();
                    history.Order_Id = productionWrapper.ReturnProduction.Order_Id;
                    history.Product_Production_Id = productionWrapper.ReturnProduction.Product_Production_Id;
                    history.Date_On = productionWrapper.ReturnProduction.Date;
                    history.Created_On = DateTime.Now;
                    history.Content = JsonConvert.SerializeObject(productionWrapper);
                    await returnProductionHistoryManipulations.Add(history);
                }

            }

            return productionWrapper;
        }

    }
}
