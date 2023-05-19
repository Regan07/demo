using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class OrderRentalEquipmentServices : IOrderRentalEquipmentServices
    {
        private readonly IDBRepository<OrderRentalEquipment> _rentalEquipmentsRepository;
        private readonly IDBRepository<OrderEquipment> _orderEquipmentsRepository;
        private readonly IDBRepository<OrderRentalEquipmentProduct> _rentalProductsRepository;
        private readonly IDBRepository<Equipment> _equipmentsRepository;
        private readonly IDBRepository<EquipmentProduct> _equipmentProductsRepository;
        private readonly IDBRepository<Product> _productsRepository;
        private readonly IDBRepository<Order> _ordersRepository;

        public OrderRentalEquipmentServices(
            IDBRepository<OrderRentalEquipment> rentalEquipmentsRepository,
            IDBRepository<OrderRentalEquipmentProduct> rentalProductsRepository,
            IDBRepository<Equipment> equipmentsRepository,
            IDBRepository<EquipmentProduct> equipmentProductsRepository,
            IDBRepository<OrderEquipment> orderEquipmentsRepository,
            IDBRepository<Product> productsRepository,
            IDBRepository<Order> ordersRepository)
        {
            _orderEquipmentsRepository = orderEquipmentsRepository;
            _rentalEquipmentsRepository = rentalEquipmentsRepository;
            _rentalProductsRepository = rentalProductsRepository;
            _equipmentsRepository = equipmentsRepository;
            _equipmentProductsRepository = equipmentProductsRepository;
            _productsRepository = productsRepository;
            _ordersRepository = ordersRepository;
        }

        public async Task<OrderRentalEquipment> SaveRentalWithRentalProducts(OrderRentalEquipment obj)
        {
            // Add OrderEquipment Relation
            var orderEquipment = await _orderEquipmentsRepository.GetSingle(x => x.Equipment_Id == obj.EquipmentId && x.Order_Id == obj.OrderId);
            if (orderEquipment == null)
            {
                orderEquipment = new OrderEquipment();
                orderEquipment.Order_Id = obj.OrderId;
                orderEquipment.Equipment_Id = obj.EquipmentId;
                await _orderEquipmentsRepository.Add(orderEquipment);
            }

            var equipmentObj = await _equipmentsRepository.GetById(obj.EquipmentId);
            if (equipmentObj != null)
            {
                obj.Number = equipmentObj.Number;
                obj.SerialNumber = equipmentObj.Serial_Number;
                obj.Model = equipmentObj.Model_Id;
                obj.Barcode = equipmentObj.Barcode;

                var orderObj = await _ordersRepository.GetById(obj.OrderId);
                if(orderObj != null)
                {
                    if(orderObj.StartDate != null)
                    {
                        obj.RentStart = orderObj.StartDate;
                    }
                    if(orderObj.EndDate != null)
                    {
                        obj.RentEnd = orderObj.EndDate;
                    }
                }

                var newObj = await _rentalEquipmentsRepository.Add(obj);

                // Get products!
                var equipmentProducts = await _equipmentProductsRepository.GetMultiple(x => x.Equipment_Id == obj.EquipmentId);
                if (equipmentProducts != null)
                {
                    var productIds = equipmentProducts.Select(x => x.ProductId).ToList();
                    var allProducts = await _productsRepository.GetMultiple(x => productIds.Contains(x.Id));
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
                        var productObj = allProducts.FirstOrDefault(x => x.Id == product.ProductId);
                        if (productObj != null && productObj.SalesPrice != null)
                        {
                            rentalProduct.PriceExVat = (decimal?)productObj.SalesPrice;
                            if (rentalProduct.PricePeriod == Constants.RENTAL_PRICE_PERIOD_MONTH)
                            {
                                rentalProduct.PriceExVat = (decimal?)productObj.SalesPrice / 31;
                            }
                            if (product.IsRecurring != null && (bool)product.IsRecurring)
                            {
                                totalPriceMonthly += rentalProduct.Qty != null ? (decimal)rentalProduct.Qty * rentalProduct.PriceExVat : 0;
                            }
                            else
                            {
                                totalPriceOneTime += rentalProduct.Qty != null ? (decimal)rentalProduct.Qty * rentalProduct.PriceExVat : 0;
                            }
                        }
                        await _rentalProductsRepository.Add(rentalProduct);
                    }
                    // Update prices from children!
                    newObj.PriceMonthly = totalPriceMonthly;
                    newObj.PriceOneTime = totalPriceOneTime;
                    await _rentalEquipmentsRepository.Update(newObj);
                }
                return newObj;
            }
            else
            {
                return null;
            }
        }

        public async Task<bool> ReCalculateOrderRentalEquipmentPrice(int rentalId)
        {
            var rentalEquipment = await _rentalEquipmentsRepository.GetById(rentalId);
            if (rentalEquipment != null)
            {
                decimal? totalPriceMonthly = 0;
                decimal? totalPriceOneTime = 0;



                var rentalProducts = await _rentalProductsRepository.GetMultiple(x => x.RentalId == rentalEquipment.Id);
                foreach (var item in rentalProducts)
                {
                    if (item.IsRecurring != null && (bool)item.IsRecurring)
                    {
                        totalPriceMonthly += item.Qty != null ? (decimal)item.Qty * item.PriceExVat : 0;
                    }
                    else
                    {
                        totalPriceOneTime += item.Qty != null ? (decimal)item.Qty * item.PriceExVat : 0;
                    }
                }



                // Update prices from children!
                rentalEquipment.PriceMonthly = totalPriceMonthly;
                rentalEquipment.PriceOneTime = totalPriceOneTime;
                await _rentalEquipmentsRepository.Update(rentalEquipment);
            }
            return true;
        }
    }
}
