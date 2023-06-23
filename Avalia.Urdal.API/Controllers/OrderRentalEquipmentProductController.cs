using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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
    public class OrderRentalEquipmentProductController : ControllerBase
    {
        private readonly IDBRepository<OrderRentalEquipmentProduct> _commonManipulations;
        public OrderRentalEquipmentProductController(IDBRepository<OrderRentalEquipmentProduct> commonManipulations)
        {
            _commonManipulations = commonManipulations;
        }

        [HttpGet]
        public async Task<IEnumerable<OrderRentalEquipmentProduct>> Get()
        {
            return await _commonManipulations.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<OrderRentalEquipmentProduct>> Get(int id)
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
            [FromServices] IPDOData<OrderRentalEquipmentProduct> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<OrderRentalEquipmentProduct>> Post(
             [FromServices] IDBRepository<OrderOverview> _orderOverviewRepository,
             [FromServices] IDBRepository<OrderProduct> _orderProductRepository,
             [FromServices] IOrderOverviewServices orderOverviewServices,
             [FromServices] IDBRepository<Product> productsRepository,
             [FromServices] IDBRepository<Warehouse> warehouseRepository,
             [FromServices] IDBRepository<WarehouseLocation> warehouseLocationRepository,
             [FromServices] IDBRepository<OrderRentalEquipment> orderRentalEquipmentRepository,
             [FromServices] IDBRepository<OrderRentalApproval> orderRentalApprovalRepository,
             [FromServices] IDBRepository<RentalPauseAndResume> rentalResumeAndPauseRepository,
             [FromServices] IDBRepository<Equipment> equipmentsRepository,
             [FromServices] IDBRepository<EquipmentFabricate> equipmentFabricateRepository,
             [FromServices] IDBRepository<EquipmentModel> equipmentModelRepository,
             [FromServices] IAuthServices authServices,
             OrderRentalEquipmentProduct obj)
        {
            if (obj.IsRecurring != null && (bool)obj.IsRecurring)
            {
                obj.PricePeriod = Constants.RENTAL_PRICE_PERIOD_DAY;
            }

            var newObj = await _commonManipulations.Add(obj);

            //check if this rental is already added on orderoverview, if yes add this as well into orderoverview
            OrderRentalApproval rentalApproval = await orderRentalApprovalRepository.GetSingle(x => x.OrderRentalEquipmentId == newObj.RentalId && !x.IsApproved);

            if (rentalApproval != null && rentalApproval.StartDate != null && rentalApproval.EndDate != null)
            {
                var allProducts = await productsRepository.GetAll();
                var productObj = allProducts.ToList().Find(x => x.Id == newObj.ProductId);
                var rentalEquipment = await orderRentalEquipmentRepository.GetById(newObj.RentalId);
                if (productObj != null && rentalEquipment != null)
                {
                    //yes this rental is already added to orderoverview
                    var allWarehouses = await warehouseRepository.GetAll();
                    var allWarehouseLocations = await warehouseLocationRepository.GetAll();

                    OrderProduct orderProduct = new OrderProduct();
                    orderProduct.OrderId = rentalEquipment.OrderId;
                    orderProduct.ProductId = newObj.ProductId;

                    orderProduct.ProductNumber = newObj.ProductNumber ?? productObj.Number;
                    orderProduct.Product_Text = newObj.ProductName ?? productObj.Name;
                    orderProduct.ProductGroupId = productObj.Group_Id;
                    orderProduct.EquipmentRentalId = rentalEquipment.Id;
                    orderProduct.EquipmentRentalProductId = newObj.Id;
                    orderProduct.Comments = newObj.Comments;


                    if (newObj.IsRecurring != null && (bool)newObj.IsRecurring)
                    {
                        //if recurring then set values from days qty
                        int totalDays = (rentalApproval.EndDate.Value.Date - rentalApproval.StartDate.Value.Date).Days + 1;

                        // check for pause and resume information subtract the days
                        var rentalPauseResumeData = await rentalResumeAndPauseRepository.GetMultiple(x => x.OrderRentalEquipmentId == rentalEquipment.Id);
                        if (rentalPauseResumeData != null && rentalPauseResumeData.Count() > 0)
                        {
                            var pauseForRental = rentalPauseResumeData.Where(x => x.OrderRentalEquipmentId == rentalEquipment.Id && x.PausedOn != null).OrderBy(x => x.PausedOn).ToList();
                            var pausedDays = 0;
                            foreach (var pauseData in pauseForRental)
                            {
                                var pausedAt = pauseData.PausedOn;
                                var resumedAt = pauseData.ResumedOn != null ? (DateTime)pauseData.ResumedOn : DateTime.Now.Date;
                                pausedDays += ((resumedAt - pausedAt).Days + 1);
                            }
                            totalDays = (totalDays - pausedDays);
                        }

                        string fabricateModelName = string.Empty;
                        var equipmentInfos = new List<string>() { rentalEquipment.Number, rentalEquipment.SerialNumber };

                        var equipmentObj = await equipmentsRepository.GetById(rentalEquipment.EquipmentId);
                        if (equipmentObj != null)
                        {
                            if (equipmentObj.Fabricate_Id != null && equipmentObj.Fabricate_Id > 0)
                            {
                                var equipmentFabricateObj = await equipmentFabricateRepository.GetById((int)equipmentObj.Fabricate_Id);
                                if (equipmentFabricateObj != null)
                                {
                                    fabricateModelName = equipmentFabricateObj.Name;
                                }
                            }

                            if (equipmentObj.Model_Id != null && equipmentObj.Model_Id > 0)
                            {
                                var equipmentModelObj = await equipmentModelRepository.GetById((int)equipmentObj.Model_Id);
                                if (equipmentModelObj != null)
                                {
                                    fabricateModelName = string.IsNullOrEmpty(fabricateModelName) ? equipmentModelObj.Name : $"{fabricateModelName} {equipmentModelObj.Name}";
                                }
                            }

                            if (!string.IsNullOrEmpty(fabricateModelName))
                            {
                                equipmentInfos.Add(fabricateModelName);
                            }

                            if (equipmentObj.Pnr != null && equipmentObj.Pnr > 0)
                            {
                                equipmentInfos.Add(equipmentObj.Pnr.ToString());
                            }
                        }

                        equipmentInfos = equipmentInfos.Where(x => !string.IsNullOrEmpty(x)).ToList();
                        string equipmentInfo = string.Empty;
                        if (equipmentInfos.Count > 0)
                        {
                            var tenant = authServices.GetDomain();
                            if (tenant == "dfbergen_no")//20.6.23 - as asked by Vitali on this task #19127 for this tenant specifically
                            {
                                equipmentInfo = $", ID: {String.Join(" - ", equipmentInfos.ToArray())}";
                            }
                            else
                            {
                                equipmentInfo = $", Maskin: {String.Join(" - ", equipmentInfos.ToArray())}";
                            }
                        }

                        //first calculate price with actual qty
                        //first calculate price with actual qty
                        decimal actualQty = newObj.Qty ?? 0;
                        decimal price = newObj.PriceExVat ?? 0;
                        price = price * actualQty;

                        orderProduct.Cost = price;
                        orderProduct.Price = price;

                        //then set values from days qty
                        orderProduct.Qty = totalDays;
                        orderProduct.Comments = $"Periode: {rentalApproval.StartDate.Value.ToString("dd.MM.yyyy")} - {DateTime.Now.Date.ToString("dd.MM.yyyy")}{equipmentInfo}. {newObj.Comments ?? string.Empty}";
                    }
                    else
                    {
                        orderProduct.Cost = newObj.PriceExVat ?? 0;
                        orderProduct.Price = newObj.PriceExVat ?? 0;
                        //then set values from days qty
                        orderProduct.Qty = newObj.Qty ?? 0;
                    }

                    orderProduct.DateUsed = DateTime.Now;

                    orderProduct = await orderOverviewServices.AddOrderProductWithWWarehouseDetails(orderProduct, allWarehouses.ToList(), allWarehouseLocations.ToList());

                    orderProduct = await _orderProductRepository.Add(orderProduct);
                    await orderOverviewServices.AddOrUpdateFromProduct(new List<OrderProduct> { orderProduct });
                }
            }

            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<OrderRentalEquipmentProduct>> Put(
            [FromServices] IDBRepository<OrderOverview> _orderOverviewRepository,
            [FromServices] IDBRepository<OrderProduct> _orderProductRepository,
            [FromServices] IOrderOverviewServices orderOverviewServices,
            int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                var newObj = await _commonManipulations.Update(obj, parameters);

                //if this has orderoverview and update it
                var orderProducts = await _orderProductRepository.GetMultiple(x => x.EquipmentRentalProductId != null
                                                    && x.EquipmentRentalProductId == newObj.Id && x.EquipmentRentalId == newObj.RentalId && (x.Invoice_Id == null || x.Invoice_Id == 0));
                if (orderProducts != null)
                {
                    foreach (var item in orderProducts)
                    {
                        item.Qty = newObj.Qty ?? 0;
                        item.Cost = newObj.PriceExVat;
                        item.Price = newObj.PriceExVat;
                        item.Comments = newObj.Comments;
                        await _orderProductRepository.Update(item);
                    }
                }

                var orderOverviews = await _orderOverviewRepository.GetMultiple(x => x.EquipmentRentalProductId != null
                                                    && x.EquipmentRentalProductId == newObj.Id && x.EquipmentRentalId == newObj.RentalId && (x.Invoice_Id == null || x.Invoice_Id == 0));
                if (orderOverviews != null)
                {
                    foreach (var item in orderOverviews)
                    {
                        item.Qty = newObj.Qty != null ? (decimal)newObj.Qty : 0;
                        item.To_Invoice = item.Qty;
                        item.Base_Price = newObj.PriceExVat ?? 0;
                        item.Net_Price = newObj.PriceExVat ?? 0;
                        item.Comments = newObj.Comments;
                        item.Number = newObj.ProductNumber;
                        item.Description = newObj.ProductName;
                        var orderOverviewObj = orderOverviewServices.DoAllSummingForOrderOverview(item);
                        await _orderOverviewRepository.Update(orderOverviewObj);
                    }
                }

                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(
         [FromServices] IOrderRentalEquipmentServices orderRentalEquipmentServices,
         int id)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                var rentalId = obj.RentalId;
                await _commonManipulations.Delete(obj);
                await orderRentalEquipmentServices.ReCalculateOrderRentalEquipmentPrice(rentalId);
                return true;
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
