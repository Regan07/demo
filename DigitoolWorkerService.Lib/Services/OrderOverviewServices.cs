using DigitoolService.Lib.DAL;
using DigitoolService.Lib.DAL.AdminModels;
using DigitoolService.Lib.DAL.Models;
using DigitoolService.Lib.Model;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitoolService.Lib.Services
{
    public class OrderOverviewServices
    {
        private readonly IConfiguration _configuration;
        public OrderOverviewServices(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public List<OrderOverview> AddOrUpdateFromOverviews(List<OrderOverview> items, Tenant tenant)
        {
            List<OrderOverview> results = new List<OrderOverview>();
            if (items != null && items.Count > 0)
            {
                int orderId = items.FirstOrDefault().Order_Id;
                DBRepository<OrderOverview> _orderOverviewRepository = new DBRepository<OrderOverview>(_configuration, tenant);
                DBRepository<Product> _productsRepository = new DBRepository<Product>(_configuration, tenant);
                DBRepository<ProductTax> _productTaxRepository = new DBRepository<ProductTax>(_configuration, tenant);
                DBRepository<ProductUnit> _unitsRepository = new DBRepository<ProductUnit>(_configuration, tenant);
                var orderOverviews = _orderOverviewRepository.GetMultiple(x => x.Order_Id == orderId);

                foreach (var item in items)
                {
                    var orderOverview = orderOverviews.FirstOrDefault(x => x.Id == item.Id);

                    if (orderOverview == null) 
                    {
                        orderOverview = new OrderOverview();
                        orderOverview.Created_On = DateTime.Now;
                        orderOverview.Created_By = -1;
                    }

                    orderOverview.Order_Id = orderId;
                    orderOverview.Cordel_Id = item.Cordel_Id;
                    orderOverview.Product_Id = item.Product_Id;
                    orderOverview.Entry_Type = Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT;
                    

                    var productObj = _productsRepository.GetById(orderOverview.Product_Id ?? 0);
                    decimal productTax = 0;
                    if (orderOverview.Id == 0)
                    {
                        if (productObj != null)
                        {
                            orderOverview.Product_Id = productObj.Id;
                            orderOverview.Is_Rate = productObj.Is_Rate;
                            orderOverview.Number = productObj.Number;
                            orderOverview.Description = productObj.Name;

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
                            var defaultUnit = _unitsRepository.GetSingle(x => x.IsDefault != null && (bool)x.IsDefault);
                            if (defaultUnit != null)
                            {
                                orderOverview.Unit_Id = defaultUnit.Id;
                            }
                            orderOverview.Vat = 25;
                            orderOverview.Description = item.Description;
                            orderOverview.Number = item.Description;

                        }
                    } else
                    {
                        if (productObj != null)
                        {
                            productTax = productObj.Tax ?? 0;
                        } else
                        {
                            orderOverview.Description = item.Description;
                            orderOverview.Number = item.Number;
                        }
                    }

                    orderOverview.Qty = (decimal)item.Qty;
                    orderOverview.Entered_Qty = orderOverview.Qty;
                    orderOverview.To_Invoice = orderOverview.Qty;

                    orderOverview.Base_Price = item.Base_Price;
                    orderOverview.Net_Price = item.Net_Price;

                    orderOverview.Cost = orderOverview.Qty * orderOverview.Net_Price;

                    decimal salePrice = orderOverview.Base_Price ?? 0;
                    decimal qty = orderOverview.Qty ?? 0;
                    decimal vat = (orderOverview.Vat ?? 0) / 100;

                    //new calculation from front-end logic
                    orderOverview.Discount = orderOverview.Discount ?? 0;
                    var sumExVat = qty * salePrice * (1 - orderOverview.Discount / 100);
                    if (orderOverview.Earning_Percentage != null && orderOverview.Earning_Percentage > 0)
                    {
                        sumExVat = sumExVat + ((sumExVat * orderOverview.Earning_Percentage) / 100);
                    }
                    var sumIncVat = sumExVat * (1 + vat);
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
                    
                    // orderOverview.Modified_On = DateTime.Now;
                    // orderOverview.Modified_By = -1;

                    if (orderOverview.Id > 0)
                    {
                        _orderOverviewRepository.Update(orderOverview);
                    } else
                    {
                        _orderOverviewRepository.Add(orderOverview);
                    }


                    if (productTax > 0)
                    {
                        addOrUpdateProductTaxRow(orderOverview, productTax, tenant);
                    }

                }
            }
            return results;
        }

        public List<OrderOverview> AddOrUpdateFromProduct(List<OrderProduct> orderProducts, Tenant tenant)
        {
            List<OrderOverview> results = new List<OrderOverview>();
            if (orderProducts != null && orderProducts.Count > 0)
            {
                int orderId = orderProducts.FirstOrDefault().OrderId;
                
                DBRepository<OrderOverview> _orderOverviewRepository = new DBRepository<OrderOverview>(_configuration, tenant);
                DBRepository<Product> _productsRepository = new DBRepository<Product>(_configuration, tenant);
                DBRepository<ProductTax> _productTaxRepository = new DBRepository<ProductTax>(_configuration, tenant);
                DBRepository<ProductUnit> _unitsRepository = new DBRepository<ProductUnit>(_configuration, tenant);

                var orderOverviews = _orderOverviewRepository.GetMultiple(x => x.Order_Id == orderId);

                foreach (var orderProduct in orderProducts)
                {
                    orderId = orderProduct.OrderId;
                    OrderOverview orderOverview = orderOverviews.FirstOrDefault(x => x.Entry_Id == orderProduct.Id && x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT);
                    if (orderOverview == null)
                    {
                        orderOverview = new OrderOverview();
                    }
                    orderOverview.Order_Id = (int)orderProduct.OrderId;
                    orderOverview.Entry_Id = orderProduct.Id;
                    orderOverview.Earning_Percentage = orderProduct.Earning_Percentage;
                    orderOverview.Supplier_InvoiceNumber = orderProduct.Supplier_InvoiceNumber;
                    orderOverview.Supplier_InvoiceId = orderProduct.Supplier_InvoiceId;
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
                        orderOverview.Number = orderProduct.ProductNumber;
                        var defaultUnit = _unitsRepository.GetSingle(x => x.IsDefault != null && (bool)x.IsDefault);
                        if (defaultUnit != null)
                        {
                            orderOverview.Unit_Id = defaultUnit.Id;
                        }
                        orderOverview.Vat = 25;
                    }

                    orderOverview.Comments = orderProduct.Comments;
                    orderOverview.Qty = (decimal)orderProduct.Qty;
                    orderOverview.Entered_Qty = orderOverview.Qty;
                    orderOverview.To_Invoice = (decimal)orderProduct.Qty;
                    orderOverview.Net_Price = orderProduct.Cost != null ? (decimal)orderProduct.Cost : 0;
                    orderOverview.Base_Price = orderProduct.Price != null ? (decimal)orderProduct.Price : 0;

                    orderOverview.FieldOfExpertiseId = orderProduct.FieldOfExpertiseId;

                    orderOverview.Discount = orderProduct.Discount ?? 0;//7.6.2022 changed discount setting as per #15053
                    ////if it is not a rate then set discount #8869
                    //if (orderOverview.Is_Rate == null || !(bool)orderOverview.Is_Rate)
                    //{
                    //    var customerObj = getInvoiceCustomer(orderOverview.Order_Id);
                    //    if (customerObj.Supply_Discount_Rate != null)
                    //    {
                    //        orderOverview.Discount = (decimal)customerObj.Supply_Discount_Rate;
                    //    }
                    //    else
                    //    {
                    //        orderOverview.Discount = 0;
                    //    }
                    //}
                    //else
                    //{
                    //    orderOverview.Discount = 0;
                    //}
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
                    if (orderOverview.Earning_Percentage != null && orderOverview.Earning_Percentage > 0)
                    {
                        sumExVat = sumExVat + ((sumExVat * orderOverview.Earning_Percentage) / 100);
                    }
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
                        SetOrderIndexForNewRows(orderOverview, tenant);

                        orderOverviews.Add(orderOverview);
                    }
                    else
                    {
                        orderOverview = _orderOverviewRepository.Update(orderOverview);
                    }
                    results.Add(orderOverview);

                    if (productTax > 0)
                    {
                        //add productTaxRow
                        addOrUpdateProductTaxRow(orderOverview, productTax, tenant);
                    }

                }
                //set order index
                //SetOrderIndex(orderOverviews);
            }
            return results;
        }

        public void SetOrderIndexForNewRows(OrderOverview item, Tenant tenant)
        {
            DBRepository<OrderOverview> _orderOverviewRepository = new DBRepository<OrderOverview>(_configuration, tenant);
            var records = _orderOverviewRepository.GetMultiple(x => x.Id != item.Id && x.Order_Id == item.Order_Id).OrderBy(x => x.Order_Index).ToList();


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


        private void addOrUpdateProductTaxRow(OrderOverview orderOverview, decimal tax, Tenant tenant)
        {
            DBRepository<OrderOverview> _orderOverviewRepository = new DBRepository<OrderOverview>(_configuration, tenant);
            var obj = _orderOverviewRepository.GetSingle(x => x.RelatedTaxProductRowId != null && x.RelatedTaxProductRowId == orderOverview.Id);
            if (obj == null)
            {
                obj = new OrderOverview();
                obj.Description = "Statlig kuldemedieavgift";
            }
            obj.Order_Id = orderOverview.Order_Id;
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
    }
}
