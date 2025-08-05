using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Projections;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class RentalApprovalsController : ControllerBase
    {
        private readonly IDBRepository<OrderRentalApproval> _dBRepository;
        private readonly IDBRepository<OrderOverview> _orderOverviewRepository;
        private readonly IDBRepository<OrderRentalEquipment> _orderEquipmentRentalRepository;
        private readonly IDBRepository<Product> _productRepository;
        private readonly IDBRepository<SystemConfiguration> _systemConfigRepository;
        private readonly IDBRepository<RentalApprovalAttachment_File> _attachmentRepository;
        public RentalApprovalsController(IDBRepository<OrderRentalApproval> dBRepository,
            IDBRepository<OrderRentalEquipment> orderEquipmentRentalRepository,
            IDBRepository<OrderOverview> orderOverviewRepository,
            IDBRepository<Product> productRepository,
            IDBRepository<SystemConfiguration> systemConfigRepository,
            IDBRepository<RentalApprovalAttachment_File> attachmentRepository)
        {
            _dBRepository = dBRepository;
            _attachmentRepository = attachmentRepository;
            _orderEquipmentRentalRepository = orderEquipmentRentalRepository;
            _orderOverviewRepository = orderOverviewRepository;
            _systemConfigRepository = systemConfigRepository;
            _productRepository = productRepository;
        }

        [HttpPost]
        [Route("set_as_approved")]
        public async Task<ActionResult<bool>> SetAsApproved(
            [FromServices] IAuthServices authServices,
            [FromBody] List<int> ids)
        {
            if (ids == null) return false;
            var allOrderRentalApprovals = await _dBRepository.GetMultiple(x => ids.Contains(x.Id));

            var userId = authServices.GetUserId();
            var currentTime = DateTime.Now;
            
            foreach (var rentalApproval in allOrderRentalApprovals)
            {
                rentalApproval.IsApproved = true;
                rentalApproval.ApprovedBy = userId;
                rentalApproval.ApprovedOn = currentTime;

                await _dBRepository.Update(rentalApproval);
            }
            return true;
        }

        [HttpPost]
        [Route("set_as_approved_by_order")]
        public async Task<ActionResult<bool>> SetAsApprovedByOrder(
            [FromServices] IAuthServices authServices,
            [FromServices] IDBRepository<OrderRentalEquipment> orderRentalEquipmentRepository,
            [FromServices] IDBRepository<ProductWorkFlow> productWorkflowRepository,
            [FromServices] IOrderOverviewServices orderOverviewServices,
            [FromBody] List<int> order_ids)
        {
            if (order_ids == null) return false;

            var rentalOrderOverviews = await _orderOverviewRepository.GetMultipleWithProjection<DTO_OrderOverviewSimplifiedModelForStockListPage>(x => order_ids.Contains(x.Order_Id) && (x.Invoice_Id == null || x.Invoice_Id == 0));
            if (rentalOrderOverviews == null) rentalOrderOverviews = new List<DTO_OrderOverviewSimplifiedModelForStockListPage>();

            var productIds = rentalOrderOverviews.Select(x => x.Product_Id);
            if (productIds == null) productIds = new List<int?>();


            var allProducts = await _productRepository.GetMultipleWithProjection<DTO_ProductSimplifiedModelWithPriceAndVat>(x => productIds.Contains(x.Id));

            var rentalEquipments = await orderRentalEquipmentRepository.GetMultiple(x => order_ids.Contains(x.OrderId));
            if(rentalEquipments != null && rentalEquipments.Any())
            {
                var userId = authServices.GetUserId();
                var currentTime = DateTime.Now;

                var equipmentRentalIds = rentalEquipments.Select(x => x.Id);
                var allOrderRentalApprovals = await _dBRepository.GetMultiple(x => equipmentRentalIds.Contains(x.OrderRentalEquipmentId) && !x.IsApproved);
                var allProductWorkflows = await productWorkflowRepository.GetAll();
                foreach (var rentalApproval in allOrderRentalApprovals)
                {
                    // check for the materials which has to be set with batch before approving for invoicing!
                    var systemConfig = await _systemConfigRepository.GetSingle(x => x.Id != 0);
                    if (systemConfig != null && systemConfig.WarehouseEnabled == true)
                    {
                        var rentalEquipment = rentalEquipments.FirstOrDefault(x => x.Id == rentalApproval.OrderRentalEquipmentId);

                        if (rentalEquipment != null)
                        {
                            var orderMaterials = rentalOrderOverviews.Where(x => x.Order_Id == rentalEquipment.OrderId);
                            foreach (var orderMaterial in orderMaterials)
                            {
                                var productModel = allProducts.FirstOrDefault(x => x.Id == orderMaterial.Product_Id);

                                if(productModel != null && productModel.StockItem != null && (bool)productModel.StockItem)
                                {
                                    if (orderMaterial.WarehouseId == null || orderMaterial.LocationId == null || orderMaterial.WarehouseId == 0 || orderMaterial.LocationId == 0)
                                    {
                                        throw new System.Exception($"Can't do the approval. Since rental {rentalEquipment.Number} is missing selection of Warehouse/Location on OrderOverview!");
                                    }

                                    if (((productModel?.BatchRequired == true) || (productModel.IsPackage == true && productModel.Workflow_Id != null && orderOverviewServices.IsWINPackage(systemConfig, productModel, allProductWorkflows.ToList()))) && string.IsNullOrEmpty(orderMaterial.BatchNumber))
                                    {
                                        throw new System.Exception($"Can't do the approval. Since rental {rentalEquipment.Number} is missing selection of batches on OrderOverview!");
                                    }
                                }
                                
                            }
                        }
                    }

                    rentalApproval.IsApproved = true;
                    rentalApproval.ApprovedBy = userId;
                    rentalApproval.ApprovedOn = currentTime;

                    await _dBRepository.Update(rentalApproval);
                }
            }
            return true;
        }

        [HttpGet]
        [Route("get_rent_approval_attachmentFile")]
        public async Task<List<InvoiceAttachments>> GetInvoiceAttachmentFile(
            [FromServices] IDBRepository<OrderRentalEquipment> orderRentalEquipmentRepository,
            int orderId)
        {
            List<InvoiceAttachments> rentalApprovalAttachments = new List<InvoiceAttachments>();

            List<int> approvalIds = new List<int>();
            var rentalEquipments = await orderRentalEquipmentRepository.GetMultiple(x => x.OrderId == orderId);
            if (rentalEquipments != null && rentalEquipments.Any())
            {
                var equipmentRentalIds = rentalEquipments.Select(x => x.Id);
                var allOrderRentalApprovals = await _dBRepository.GetMultiple(x => equipmentRentalIds.Contains(x.OrderRentalEquipmentId) && !x.IsApproved);
                approvalIds = allOrderRentalApprovals.Select(x => x.Id).ToList();
            }

            var _datas = await _attachmentRepository.GetMultiple(x => x.RentalApproval_Id != null && approvalIds.Contains(x.RentalApproval_Id ?? 0));
            var _data = _datas.OrderBy(x => x.Position);
            foreach (var item in _data)
            {
                rentalApprovalAttachments.Add(new InvoiceAttachments
                {
                    FileId = item.FilePath,
                    FileName = item.FileName,
                    Position = (int)item.Position
                });
            }
            return rentalApprovalAttachments;
        }

        [HttpPost]
        [Route("rentalapproval_attachments_files")]
        public async Task<ActionResult<bool>> InvoiceAttachmentsFiles(RentalApprovalAttachmentsRequest request)
        {
            try
            {
                if (request.RentalApprovalAttachments != null)
                {
                    await SaveRentalAttachments(request.RentalApprovalAttachments, request.OrderId);
                }

                return true;
            }
            catch
            {

                return false;
            }
        }
        private async Task SaveRentalAttachments(List<InvoiceAttachments> invoiceAttachments, int orderId)
        {
            List<int> approvalIds = new List<int>();
            var rentalEquipments = await _orderEquipmentRentalRepository.GetMultiple(x => x.OrderId == orderId);
            if (rentalEquipments != null && rentalEquipments.Any())
            {
                var equipmentRentalIds = rentalEquipments.Select(x => x.Id);
                var allOrderRentalApprovals = await _dBRepository.GetMultiple(x => equipmentRentalIds.Contains(x.OrderRentalEquipmentId) && !x.IsApproved);
                approvalIds = allOrderRentalApprovals.Select(x => x.Id).ToList();
            }
            var rentalApprovalId = approvalIds.FirstOrDefault();//setting this to the very first approval

            await _attachmentRepository.DeleteMultiple(x => x.RentalApproval_Id == rentalApprovalId);
            int _position = 0;
            foreach (var item in invoiceAttachments)
            {
                await _attachmentRepository.Add(new RentalApprovalAttachment_File
                {
                    FileName = item.FileName,
                    FilePath = item.FileId, // sharepoint - sharepoit id, azure - file path
                    RentalApproval_Id = rentalApprovalId,
                    Position = _position,
                    Storage_Types = 0,//share point ,1 local,2 aws or etc
                });
                _position = _position + 1;
            }
        }
    }
}
