using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Dapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class OrderRentalEquipmentController : ControllerBase
    {
        private readonly IDBRepository<OrderRentalEquipment> _commonManipulations;
        public OrderRentalEquipmentController(IDBRepository<OrderRentalEquipment> commonManipulations)
        {
            _commonManipulations = commonManipulations;
        }

        [HttpGet]
        public async Task<IEnumerable<OrderRentalEquipment>> Get()
        {
            return await _commonManipulations.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<OrderRentalEquipment>> Get(int id)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                return obj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<OrderRentalEquipment> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<OrderRentalEquipment>> Post(OrderRentalEquipment obj)
        {
            var newObj = await _commonManipulations.Add(obj);
            return newObj;
        }

        [HttpPost]
        [Route("paginate_filter")]
        public async Task<ActionResult<PaginationResponse<OrderEquipmentRental>>> PaginateAndFilter(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            OrderEquipmentRentalPaginationRequest paginationRequest)
        {
            int start = paginationRequest.page;
            int length = paginationRequest.rowsPerPage;
            int offset = (start * length) - length;
            if (offset < 0)
            {
                offset = 0;
            }

            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@search", paginationRequest.search);
            parameters.Add("@offset", offset);
            parameters.Add("@limit", paginationRequest.rowsPerPage);

            parameters.Add("@sortcolumn", paginationRequest.sortBy);
            parameters.Add("@order", paginationRequest.descending);
            parameters.Add("@orderid", paginationRequest.OrderId);

            PaginationResponse<OrderEquipmentRental> todoPaginationResult = new PaginationResponse<OrderEquipmentRental>();
            todoPaginationResult.items = await dBProcedureRepository.PaginateOrderEquipmentRental(parameters);
            todoPaginationResult.total = todoPaginationResult.items != null && todoPaginationResult.items.Count() > 0 ? (int)todoPaginationResult.items.FirstOrDefault().Total : 0;
            return todoPaginationResult;
        }

        [HttpPost]
        [Route("rental_with_products")]
        public async Task<ActionResult<OrderRentalEquipment>> BulkSave(OrderRentalEquipment obj,
            [FromServices] IDBRepository<OrderRentalEquipmentProduct> rentalProductRepo,
            [FromServices] IDBRepository<Equipment> equipmentRepo,
            [FromServices] IDBRepository<EquipmentProduct> equipmentProductRepo,
            [FromServices] IDBRepository<Product> productRepo)
        {
            if (obj == null) return null;
            var equipmentObj =  await equipmentRepo.GetSingle(x => x.Id == obj.EquipmentId);
            if (equipmentObj != null)
            {
                obj.Number = equipmentObj.Number;
                obj.SerialNumber = equipmentObj.Serial_Number;
                obj.Model = equipmentObj.Model_Id;
                obj.Barcode = equipmentObj.Barcode;
                var newObj = await _commonManipulations.Add(obj);

                // Get products!
                var equipmentProducts = await equipmentProductRepo.GetMultiple(x => x.Equipment_Id == obj.EquipmentId);
                if (equipmentProducts != null)
                {
                    var productIds = equipmentProducts.Select(x => x.ProductId).ToList();
                    var allProducts = await productRepo.GetMultiple(x => productIds.Contains(x.Id));
                    decimal? totalPriceMonthly = 0;
                    decimal? totalPriceOneTime = 0;
                    List<OrderRentalEquipmentProduct> rentalProducts = new List<OrderRentalEquipmentProduct>();
                    foreach (var product in equipmentProducts)
                    {
                        OrderRentalEquipmentProduct rentalProduct = new OrderRentalEquipmentProduct();
                        var serializedProduct = JsonConvert.SerializeObject(product);
                        rentalProduct = JsonConvert.DeserializeObject<OrderRentalEquipmentProduct>(serializedProduct);
                        rentalProduct.RentalId = newObj.Id;

                        // Get product price and set it!
                        var productObj = allProducts.First(x => x.Id == product.ProductId);
                        if (productObj != null && productObj.SalesPrice != null)
                        {
                            rentalProduct.PriceExVat = (decimal?)productObj.SalesPrice;
                            if (product.IsRecurring != null && (bool)product.IsRecurring)
                            {
                                totalPriceMonthly += rentalProduct.Qty != null ? (decimal)rentalProduct.Qty * rentalProduct.PriceExVat : 0;
                            } else
                            {
                                totalPriceOneTime += rentalProduct.Qty != null ? (decimal)rentalProduct.Qty * rentalProduct.PriceExVat : 0;
                            }
                        }
                        await rentalProductRepo.Add(rentalProduct);
                    }
                    // Update prices from children!
                    newObj.PriceMonthly = totalPriceMonthly;
                    newObj.PriceOneTime = totalPriceOneTime;
                    await _commonManipulations.Update(newObj);
                }
                return newObj;
            }
            else return null;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<OrderRentalEquipment>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                var newObj = await _commonManipulations.Update(obj, parameters);
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("pause/{id}")]
        public async Task<ActionResult<RentalPauseAndResume>> Pause(
            [FromServices] IDBRepository<RentalPauseAndResume> rentalPauseAndResumeRepository,
            [FromServices] IAuthServices authServices,
            int id)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                RentalPauseAndResume rentalPauseAndResume = new RentalPauseAndResume();
                rentalPauseAndResume.OrderRentalEquipmentId = obj.Id;
                rentalPauseAndResume.PausedOn = DateTime.Now;
                rentalPauseAndResume.PausedBy = authServices.GetUserId();
                return await rentalPauseAndResumeRepository.Add(rentalPauseAndResume);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("resume/{id}")]
        public async Task<ActionResult<RentalPauseAndResume>> Resume(
            [FromServices] IDBRepository<RentalPauseAndResume> rentalPauseAndResumeRepository,
            [FromServices] IAuthServices authServices,
            int id)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                RentalPauseAndResume rentalPauseAndResume = await rentalPauseAndResumeRepository.GetSingle(x =>x.OrderRentalEquipmentId == obj.Id && x.ResumedOn == null);
                if(rentalPauseAndResume != null)
                {
                    rentalPauseAndResume.OrderRentalEquipmentId = obj.Id;
                    rentalPauseAndResume.ResumedOn = DateTime.Now;
                    rentalPauseAndResume.ResumedBy = authServices.GetUserId();
                    return await rentalPauseAndResumeRepository.Update(rentalPauseAndResume);
                }
                else
                {
                    return NotFound();
                }
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                return await _commonManipulations.Delete(obj);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public async Task<ActionResult<bool>> DeleteMultiple(MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                return await _commonManipulations.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }
    }
}
