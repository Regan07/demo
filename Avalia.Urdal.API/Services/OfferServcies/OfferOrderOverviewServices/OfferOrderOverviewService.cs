using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Offer;
using Dapper;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.OfferServcies.OfferOrderOverviewServices
{
    public class OfferOrderOverviewService : IOfferOrderOverviewService
    {
        private readonly IConfiguration _configuration;
        private readonly IDBRepository<Offer> _ordersRepository;
        private readonly IDBRepository<Customer> _customersRepository;
        private readonly IDBRepository<OrderProduct> _orderProductsRepository;
      //  private readonly IDBRepository<Hour> _hoursRepository;
      //  private readonly IDBRepository<Invoice> _invoicesRepository;
     //   private readonly IDBRepository<InvoiceItem> _invoiceItemsRepository;
        private readonly IDBRepository<Product> _productsRepository;
        private readonly IDBRepository<User> _usersRepository;
        private readonly IDBRepository<WorkType> _workTypesRepository;
        private readonly IDBRepository<ProductUnit> _unitsRepository;
        private readonly IDBRepository<OfferOrderOverview> _orderOverviewRepository;
        private readonly IDBRepository<ProductTax> _productTaxRepository;
        private IDbConnection _con;
        public OfferOrderOverviewService(
            IConfiguration configuration,
            IDBRepository<Offer> ordersRepository,
            IDBRepository<Customer> customersRepository,
            IDBRepository<OrderProduct> orderProductsRepository,
            IDBRepository<Hour> hoursRepository,
            IDBRepository<Invoice> invoicesRepository,
            IDBRepository<InvoiceItem> invoiceItemsRepository,
            IDBRepository<Product> productsRepository,
            IDBRepository<User> usersRepository,
            IDBRepository<WorkType> workTypesRepository,
            IDBRepository<ProductUnit> unitsRepository,
            IDBRepository<OfferOrderOverview> orderOverviewRepository,
            IDBRepository<ProductTax> productTaxRepository)
        {
            _configuration = configuration;
            _ordersRepository = ordersRepository;
            _customersRepository = customersRepository;
            _orderProductsRepository = orderProductsRepository;
          //  _hoursRepository = hoursRepository;
           // _invoicesRepository = invoicesRepository;
          //  _invoiceItemsRepository = invoiceItemsRepository;
            _productsRepository = productsRepository;
            _usersRepository = usersRepository;
            _workTypesRepository = workTypesRepository;
            _unitsRepository = unitsRepository;
            _orderOverviewRepository = orderOverviewRepository;
            _productTaxRepository = productTaxRepository;
            _con = new SqlConnection(_configuration.GetConnectionString("DatabaseConnString"));
        }

        public void AdddOrUpdateFromHour(List<Hour> hours)
        {
            throw new NotImplementedException();
        }

        public void AddFromInvoiceItems(List<InvoiceItem> invoiceItems)
        {
            throw new NotImplementedException();
        }

        public void AddOrUpdateFromDrainFill(DrainFill orderProduct, string userInitial, int sysNr, string equipmentNumber, int offer_id)
        {
            throw new NotImplementedException();
        }

        public void AddOrUpdateFromProduct(List<OfferProduct> orderProducts)
        {
            if (orderProducts != null && orderProducts.Count > 0)
            {
                int orderId = orderProducts.FirstOrDefault().OrderId;
                var orderOverviews = _orderOverviewRepository.GetMultiple(x => x.Offer_Id == orderId);

                foreach (var orderProduct in orderProducts)
                {
                    orderId = orderProduct.OrderId;
                    OfferOrderOverview orderOverview = orderOverviews.FirstOrDefault(x => x.Entry_Id == orderProduct.Id && x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT);
                    if (orderOverview == null)
                    {
                        orderOverview = new OfferOrderOverview();
                    }
                    orderOverview.Offer_Id = (int)orderProduct.OrderId;
                    orderOverview.Entry_Id = orderProduct.Id;
                    orderOverview.Entry_Type = Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT;
                    var productObj = _productsRepository.GetSingle(x => x.Id == orderProduct.ProductId);
                    decimal productTax = 0;
                    if (productObj != null)
                    {
                        orderOverview.Product_Id = productObj.Id;
                        orderOverview.Is_Rate = productObj.Is_Rate;
                        orderOverview.Number = productObj.Number;
                        orderOverview.Description = productObj.Name;

                        productTax = productObj.Tax ?? 0;

                        var unitObj = _unitsRepository.GetSingle(x => x.Id == productObj.UnitId);
                        if (unitObj != null)
                        {
                            orderOverview.Unit_Id = unitObj.Id;
                        }

                        var taxObj = _productTaxRepository.GetSingle(x => x.Id == productObj.ProductTax_Id);
                        if (taxObj != null)
                        {
                            orderOverview.Vat = (decimal)taxObj.Percentage;
                        }
                        else
                        {
                            orderOverview.Vat = 25;
                        }
                    }
                    else
                    {
                        orderOverview.Description = orderProduct.Product_Text;
                        var productUnitId = _configuration.GetValue<int>("Stk_Unit_Id");
                        orderOverview.Unit_Id = productUnitId;
                        orderOverview.Vat = 25;
                    }

                    orderOverview.Comments = orderProduct.Comments;
                    orderOverview.Qty = (decimal)orderProduct.Qty;
                    orderOverview.Entered_Qty = orderOverview.Qty;
                    orderOverview.To_Invoice = (decimal)orderProduct.Qty;
                    orderOverview.Net_Price = orderProduct.Cost != null ? (decimal)orderProduct.Cost : 0;
                    orderOverview.Base_Price = orderProduct.Price != null ? (decimal)orderProduct.Price : 0;
                    //if it is not a rate then set discount #8869
                    if (orderOverview.Is_Rate == null || !(bool)orderOverview.Is_Rate)
                    {
                        var customerObj = getInvoiceCustomer(orderOverview.Offer_Id);
                        if (customerObj.Supply_Discount_Rate != null)
                        {
                            orderOverview.Discount = (decimal)customerObj.Supply_Discount_Rate;
                        }
                        else
                        {
                            orderOverview.Discount = 0;
                        }
                    }
                    else
                    {
                        orderOverview.Discount = 0;
                    }
                    orderOverview.Cost = orderOverview.Qty * orderOverview.Net_Price;

                    decimal salePrice = orderOverview.Base_Price ?? 0;
                    decimal qty = orderOverview.Qty ?? 0;
                    decimal vat = orderOverview.Vat ?? 0;
                    if (vat != 0)
                    {
                        vat = vat / 100;
                    }

                    //new calculation from front-end logic
                    var sumExVat = qty * salePrice * (1 - orderOverview.Discount / 100);
                    var sumIncVat = sumExVat * (1 + vat);
                    var sumVat = sumExVat * vat;
                    orderOverview.Sum_Ex_Vat = sumExVat;
                    orderOverview.Price = sumIncVat;
                    if (orderOverview.Cost != null)
                    {
                        orderOverview.DB = orderOverview.Sum_Ex_Vat - orderOverview.Cost;
                    }
                    if (orderOverview.DB != null)
                    {
                        if (sumExVat == 0)
                        {
                            sumExVat = 1;
                        }
                        orderOverview.DG = orderOverview.DB * 100 / sumExVat;
                    }
                    orderOverview.Created_On = orderProduct.DateUsed;
                    orderOverview.Created_By = orderProduct.UserId;
                    orderOverview.Modified_On = DateTime.Now;
                    orderOverview.Modified_By = orderProduct.UserId;
                    if (orderOverview.Id == 0)
                    {
                        orderOverview.Order_Index = Int32.MaxValue;
                        orderOverview = _orderOverviewRepository.Add(orderOverview);

                        //set order
                        SetOrderIndexForNewRows(orderOverview);

                        orderOverviews.Add(orderOverview);
                    }
                    else
                    {
                        orderOverview = _orderOverviewRepository.Update(orderOverview);
                    }

                    if (productTax > 0)
                    {
                        //add productTaxRow
                        addOrUpdateProductTaxRow(orderOverview, productTax);
                    }

                }
                //set order index
                //SetOrderIndex(orderOverviews);
            }
        }
        private Customer getInvoiceCustomer(int offer_id)
        {
            var order = _ordersRepository.GetSingle(x => x.Id == offer_id);
            if (order == null)
            {
                order = new Offer();
            }
            var customerObj = _customersRepository.GetSingle(x => x.Id == order.Customer_Id);
            if (customerObj != null)
            {
                if (customerObj.Company_Id != null)
                {
                    customerObj = _customersRepository.GetSingle(x => x.Id == customerObj.Company_Id);
                }
            }
            if (customerObj == null)
            {
                customerObj = new Customer();
            }
            return customerObj;
        }
        private void addOrUpdateProductTaxRow(OfferOrderOverview orderOverview, decimal tax)
        {
            var obj = _orderOverviewRepository.GetSingle(x => x.RelatedTaxProductRowId != null && x.RelatedTaxProductRowId == orderOverview.Id);
            if (obj == null)
            {
                obj = new OfferOrderOverview();
                obj.Description = "Statlig kuldemedieavgift";
            }
            obj.Offer_Id = orderOverview.Offer_Id;
            obj.Entry_Id = orderOverview.Entry_Id;
            obj.Entry_Type = orderOverview.Entry_Type;
            obj.IsTaxRow = true;
            obj.RelatedTaxProductRowId = orderOverview.Id;
            obj.Qty = orderOverview.Qty;

            obj.Entered_Qty = orderOverview.Qty;
            obj.To_Invoice = (decimal)orderOverview.Qty;
            obj.Net_Price = tax;
            obj.Base_Price = tax;
            obj.Discount = orderOverview.Discount;
            obj.Cost = obj.Qty * obj.Net_Price;

            decimal salePrice = obj.Base_Price ?? 0;
            decimal qty = obj.Qty ?? 0;
            obj.Vat = 0;
            decimal vat = obj.Vat ?? 0;
            if (vat != 0)
            {
                vat = vat / 100;
            }

            //new calculation from front-end logic
            var sumExVat = qty * salePrice;//* (1 - obj.Discount / 100)
            var sumIncVat = sumExVat * (1 + vat);
            obj.Sum_Ex_Vat = sumExVat;
            obj.Price = sumIncVat;
            obj.DB = 0;
            obj.DG = 0;
            obj.Created_On = orderOverview.Created_On;
            obj.Created_By = orderOverview.Created_By;
            obj.Modified_On = orderOverview.Modified_On;
            obj.Modified_By = orderOverview.Modified_By;
            if (obj.Id == 0)
            {
                _orderOverviewRepository.Add(obj);
            }
            else
            {
                _orderOverviewRepository.Update(obj);
            }
        }

        public List<OfferOrderOverview> GetOverView(int offer_id)
        {
            return _orderOverviewRepository.GetMultiple(x => x.Offer_Id == offer_id).OrderBy(x => x.Order_Index).ToList();
        }

        public bool ImportFromEHFXml(int orderId, string filePath, int userId)
        {
            throw new NotImplementedException();
        }
        public List<OfferOrderOverviewViewModel> GetOrderOverviewView(DynamicParameters parameters)
        {
            return _con.Query<OfferOrderOverviewViewModel>("P_GetOfferOfferOrderOverview", parameters, commandType: CommandType.StoredProcedure).ToList();
        }

        public void SetOrderIndexForNewRows(OfferOrderOverview item)
        {
            var records = _orderOverviewRepository.GetMultiple(x => x.Id != item.Id && x.Offer_Id == item.Offer_Id).OrderBy(x => x.Order_Index).ToList();


            if (item.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_INVOICE)
            {
                var index = records.FindLastIndex(x => x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_INVOICE);
                index++;
                records.Insert(index, item);
            }
            else if (item.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_HOUR || (item.Is_Rate != null && (bool)item.Is_Rate))
            {
                //hours & rate products
                var createdDate = item.Created_On.Value;
                int index = -1;
                if (item.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_HOUR)
                {
                    index = records.FindLastIndex(x => (x.Parent_Row == null || x.Parent_Row == 0)
                                              && x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_HOUR
                                             && x.Created_On.Value <= createdDate
                                              );
                    var ratesIndex = records.FindLastIndex(x => (x.Parent_Row == null || x.Parent_Row == 0)
                                             && (x.Is_Rate != null && (bool)x.Is_Rate)
                                            && x.Created_On.Value < createdDate
                                              );
                    if (index < ratesIndex)
                    {
                        index = ratesIndex;
                    }
                }
                else if (item.Is_Rate != null && (bool)item.Is_Rate)
                {
                    index = records.FindLastIndex(x => (x.Parent_Row == null || x.Parent_Row == 0)
                                              && (x.Is_Rate != null && (bool)x.Is_Rate)
                                             && x.Created_On.Value <= createdDate
                                              );
                    var hoursIndex = records.FindLastIndex(x => (x.Parent_Row == null || x.Parent_Row == 0)
                                              && x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_HOUR
                                             && x.Created_On.Value <= createdDate
                                              );
                    if (index < hoursIndex)
                    {
                        index = hoursIndex;
                    }
                }

                var invoicesIndex = records.FindLastIndex(x => x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_INVOICE);
                if (index < invoicesIndex)
                {
                    index = invoicesIndex;
                }
                index++;
                records.Insert(index, item);
            }
            else if (item.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT && (item.Is_Rate == null || !(bool)item.Is_Rate))
            {
                var createdDate = item.Created_On.Value;
                var index = records.FindLastIndex(x => (x.Parent_Row == null || x.Parent_Row == 0)
                                                   && (x.Is_Rate == null || !(bool)x.Is_Rate)
                                                   && (x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT
                                                   || x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_DRAINFILL
                                                   || x.Entry_Type == 0)
                                                   && x.Created_On.Value <= createdDate);

                var hoursAndRatesindex = records.FindLastIndex(x => (x.Parent_Row == null || x.Parent_Row == 0)
                                          && (x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_HOUR
                                                || (x.Is_Rate != null && (bool)x.Is_Rate))
                                          );

                if (index < hoursAndRatesindex)
                {
                    index = hoursAndRatesindex;
                }

                var invoicesindex = records.FindLastIndex(x => x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_INVOICE);

                if (index < invoicesindex)
                {
                    index = invoicesindex;
                }

                index++;
                records.Insert(index, item);
            }

            int orderIndex = 1;
            foreach (var record in records)
            {
                record.Order_Index = orderIndex;
                _orderOverviewRepository.Update(record);
                orderIndex++;
            }
        }
    }
}
