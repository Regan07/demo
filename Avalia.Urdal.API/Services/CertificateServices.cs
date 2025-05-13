using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System;
using System.Threading.Tasks;
using System.Linq;
using Newtonsoft.Json;

namespace Avalia.Urdal.API.Services
{
    public class CertificateServices : ICertificateServices
    {
        private readonly IDBRepository<Certificate> _certficateRepository;
        private readonly IDBRepository<Order> _orderRepository;
        private readonly IDBRepository<CertificateProduct> _certificateProductRepository;
        private readonly IDBRepository<OrderOverview> _orderMaterialsRepository;
        private readonly IDBRepository<CertificateNumberTrack> _certificateNumberRepository;
        private readonly IDBRepository<Product> _productRepository;
        private readonly IDBRepository<CommonSetting> _commonSettingRepository;

        public CertificateServices(IDBRepository<Certificate> certficateRepository,
            IDBRepository<Order> orderRepository,
            IDBRepository<OrderOverview> orderMaterialsRepository,
            IDBRepository<Product> productRepository,
            IDBRepository<CertificateNumberTrack> certificateNumberRepository,
            IDBRepository<CertificateProduct> certificateProductRepository,
            IDBRepository<CommonSetting> commonSettingRepository)
        {
            _certficateRepository = certficateRepository;
            _orderRepository = orderRepository;
            _certificateProductRepository = certificateProductRepository;
            _orderMaterialsRepository = orderMaterialsRepository;
            _productRepository = productRepository;
            _certificateNumberRepository = certificateNumberRepository;
            _commonSettingRepository = commonSettingRepository;
        }

        public async Task<Certificate> CreateNew(int orderId, bool addProducts = true)
        {
            var certObj = new Certificate();
            var orderObj = await _orderRepository.GetSingle(x => x.Id == orderId);
            var commonSetting = await _commonSettingRepository.GetSingle(x => x.Id != 0);
            if (orderObj != null)
            {
                certObj.OrderId = orderObj.Id;
                if (commonSetting != null)
                {
                    certObj.Supplier = commonSetting.PartyName;
                }
                certObj.Date = DateTime.Now;
                certObj.Number = await CreateCertNumber();
                certObj = await _certficateRepository.Add(certObj);
                if (addProducts)
                {
                    //add certificate products
                    await AddProducts(orderObj.Id, certObj.Id);
                }

            }
            return certObj;
        }

        public async Task<bool> SyncOrderMaterialsForCertificate(int orderId, List<OrderOverview> orderMaterials)
        {
            if (orderMaterials.Any(x => x.Qty != null))
            {
                var certObj = await _certficateRepository.GetSingle(x => x.OrderId == orderId);
                if (certObj == null)
                {
                    //create new
                    certObj = await CreateNew(orderId, false);
                }
                else
                {
                    certObj.Date = DateTime.Now;
                    await _certficateRepository.Update(certObj);
                }
                var existingCertRows = await _certificateProductRepository.GetMultiple(x => x.CertificateId == certObj.Id);
                int line = 0;
                if (existingCertRows.Any())
                {
                    line = existingCertRows.Where(x => x.LineNumber != null).Max(x => (int)x.LineNumber);
                }

                List<int> allProductsIds = orderMaterials.Select(x => x.Product_Id ?? 0).Distinct().ToList();
                if (allProductsIds.Any())
                {
                    var allProducts = await _productRepository.GetMultiple(x => allProductsIds.Contains(x.Id));
                    foreach (var material in orderMaterials)
                    {
                        if (material.Qty != null && !existingCertRows.Any(x => x.ProductId == material.Product_Id && x.BatchNumber == material.BatchNumber))
                        {
                            await addCertProductRow(certObj.Id, material, allProducts.ToList(), line);
                            line++;
                        }
                    }
                }
            }
            return true;
        }

        public async Task<bool> SyncOrderMaterialsForCertificateOnDeletion(int orderId, List<OrderOverview> orderMaterials)
        {

            var certObj = await _certficateRepository.GetSingle(x => x.OrderId == orderId);
            if (certObj != null)
            {
                var existingCertRows = await _certificateProductRepository.GetMultiple(x => x.CertificateId == certObj.Id);
                foreach (var material in orderMaterials)
                {
                    var obj = existingCertRows.FirstOrDefault(x => x.ProductId == material.Product_Id && x.BatchNumber == material.BatchNumber);
                    if (obj != null)
                    {
                        await _certificateProductRepository.Delete(obj);
                    }
                }
            }

            return true;
        }

        public async Task<int> CreateCertNumber()
        {
            var lastNumberObj = await _certificateNumberRepository.GetSingle(x => x.Id != 0);
            if (lastNumberObj == null)
            {
                lastNumberObj = new CertificateNumberTrack();
                lastNumberObj.Number = 101;
                lastNumberObj = await _certificateNumberRepository.Add(lastNumberObj);
            }
            else
            {
                lastNumberObj.Number++;
                lastNumberObj = await _certificateNumberRepository.Update(lastNumberObj);
            }
            return (int)lastNumberObj.Number;
        }

        private async Task AddProducts(int orderId, int certId)
        {
            var orderMaterials = await _orderMaterialsRepository.GetMultiple(x => x.Order_Id == orderId);
            List<int> allProductsIds = orderMaterials.Select(x => x.Product_Id ?? 0).Distinct().ToList();
            if (allProductsIds.Any())
            {
                var allProducts = await _productRepository.GetMultiple(x => allProductsIds.Contains(x.Id));
                int line = 1;
                foreach (var material in orderMaterials)
                {
                    await addCertProductRow(certId, material, allProducts.ToList(), line);
                    line++;
                }
            }
        }

        private async Task addCertProductRow(int certId, OrderOverview material, List<Product> allProducts, int line)
        {
            var productObj = allProducts.FirstOrDefault(x => x.Id == material.Product_Id);
            if (productObj != null && productObj.CertificateRequired != null && (bool)productObj.CertificateRequired)
            {
                CertificateProduct certificateProduct = new CertificateProduct();
                certificateProduct.CertificateId = certId;
                certificateProduct.LineNumber = line;
                certificateProduct.ProductId = productObj.Id;

                if (!string.IsNullOrWhiteSpace(material.BatchNumber))
                {
                    try
                    {
                        var batchArray = JsonConvert.DeserializeObject<List<string>>(material.BatchNumber);
                        certificateProduct.BatchNumber = batchArray != null ? string.Join(", ", batchArray) : null;
                    }
                    catch (Exception ex)
                    {
                        certificateProduct.BatchNumber = material.BatchNumber;
                    }
                }
                else
                {
                    certificateProduct.BatchNumber = null;
                }

                await _certificateProductRepository.Add(certificateProduct);
            }
        }
    }
}
