using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Dapper;
using Newtonsoft.Json;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class OrderServices : IOrderServices
    {
        private readonly IDBRepository<Order> _ordersRepository;
        private readonly IDBRepository<OrderCategory> _orderCategoriesRepository;
        private readonly IDBRepository<OrderType> _orderTypesRepository;
        private readonly IDBRepository<Product> _productsRepository;
        private readonly ILoggerManager _logger;
        private readonly IAuthServices _authServices;
        private readonly IDBRepository<User> _usersRepository;
        private readonly IDBRepository<Contact> _contactRepository;
        private readonly IDBRepository<CustomerNetPrice> _customerNetpricessRepository;
        private readonly IDBProcedureRepository _dBProcedureRepository;
        public OrderServices(IDBRepository<Order> ordersRepository,
            IDBRepository<OrderCategory> orderCategoriesRepository,
            IDBRepository<OrderType> orderTypesRepository,
            IDBRepository<Product> productsRepository,
            ILoggerManager logger,
            IAuthServices authServices,
            IDBRepository<User> usersRepository,
            IDBRepository<Contact> contactRepository,
            IDBRepository<CustomerNetPrice> customerNetpricessRepository,
            IDBProcedureRepository dBProcedureRepository)
        {
            _usersRepository = usersRepository;
            _orderCategoriesRepository = orderCategoriesRepository;
            _orderTypesRepository = orderTypesRepository;
            _productsRepository = productsRepository;
            _logger = logger;
            _authServices = authServices;
            _ordersRepository = ordersRepository;
            _customerNetpricessRepository = customerNetpricessRepository;
            _contactRepository = contactRepository;
            _dBProcedureRepository = dBProcedureRepository;
            //_sharePointFolderServices = sharePointFolderServices;
        }

        public async Task<string> ExportOrdersAsXlsx(OrderExportFilter filter)
        {
            var orderIds = filter.OrderIds;
            var orders = await _ordersRepository.GetAll();
            if(filter.CustomerId != 0)
            {
                orders = orders.Where(x => x.CustomerId == filter.CustomerId).ToList();
            }

            if(filter.ProjectLeadId != 0)
            {
                orders = orders.Where(x => x.ProjectLead_Id == filter.ProjectLeadId).ToList();
            }

            if (filter.ResponsibleId != null && filter.ResponsibleId.Count > 0)
            {
                orders = orders.Where(x => filter.ResponsibleId.Contains(x.Responsible_Id ?? 0)).ToList();
            }

            if (filter.Status != null && filter.Status.Count > 0)
            {
                orders = orders.Where(x => filter.Status.Contains(x.Status ?? 0)).ToList();
            }

            if(filter.TypeId != 0)
            {
                orders = orders.Where(x => x.Type_Id == filter.TypeId).ToList();
            }

            if (orderIds != null && orderIds.Count > 0)
            {
                orders = orders.Where(x => orderIds.Contains(x.Id)).ToList();
            }
            var _allUsers = await _contactRepository.GetAll();

            //defered Query Execution  
            var _allOrders1 = from order in orders
                        join user in _allUsers on order.Contact_Id equals user.Id
                        into developer_skill_joined
                        from dev_skill in developer_skill_joined.DefaultIfEmpty()
                        from skill in _allUsers.Where(var_skill => dev_skill == null ? false : var_skill.Id == dev_skill.Id).DefaultIfEmpty()
                        select new
                        {
                            Order = order,
                            ContactPerson = skill == null ? String.Empty : skill.FirstName +" "+ skill.LastName
                        };

            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + "Orders_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                // add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Orders");

                int row = 0;

                //Headers
                row++;
                worksheet.Cells[$"A{row}"].Value = nameof(Order.Id);
                worksheet.Cells[$"A{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"B{row}"].Value = nameof(Order.CustomerId);
                worksheet.Cells[$"B{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"C{row}"].Value = nameof(Order.Number);
                worksheet.Cells[$"C{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"D{row}"].Value = "Project Name";
                worksheet.Cells[$"D{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"E{row}"].Value = nameof(Order.Description);
                worksheet.Cells[$"E{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"F{row}"].Value = nameof(Order.Tasks_Performed);
                worksheet.Cells[$"F{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"G{row}"].Value = nameof(Order.StartDate);
                worksheet.Cells[$"G{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"H{row}"].Value = nameof(Order.EndDate);
                worksheet.Cells[$"H{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"I{row}"].Value = nameof(Order.Status);
                worksheet.Cells[$"I{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"J{row}"].Value = nameof(Order.Category_Id);
                worksheet.Cells[$"J{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"K{row}"].Value = nameof(Order.Type_Id);
                worksheet.Cells[$"K{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"L{row}"].Value = nameof(Order.Responsible_Id);
                worksheet.Cells[$"L{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"M{row}"].Value = nameof(Order.ProjectLead_Id);
                worksheet.Cells[$"M{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"N{row}"].Value = nameof(Order.Payment_Term);
                worksheet.Cells[$"N{row}"].Style.Font.Bold = true;

                worksheet.Cells[$"O{row}"].Value = "Contact Person";
                worksheet.Cells[$"O{row}"].Style.Font.Bold = true;

                foreach (var order in _allOrders1)
                {
                    row++;
                    worksheet.Cells[$"A{row}"].Value = order.Order.Id;
                    worksheet.Cells[$"B{row}"].Value = order.Order.CustomerId;
                    worksheet.Cells[$"C{row}"].Value = order.Order.Number;
                    worksheet.Cells[$"D{row}"].Value = order.Order.Name;
                    worksheet.Cells[$"E{row}"].Value = order.Order.Description;
                    worksheet.Cells[$"F{row}"].Value = order.Order.Tasks_Performed;
                    if(order.Order.StartDate != null)
                    {
                        worksheet.Cells[$"G{row}"].Value = order.Order.StartDate.Value.ToString("dd.MM.yyyy");
                    }
                    else
                    {
                        worksheet.Cells[$"G{row}"].Value = "";
                    }
                    if(order.Order.EndDate != null)
                    {
                        worksheet.Cells[$"H{row}"].Value = order.Order.EndDate.Value.ToString("dd.MM.yyyy");
                    }
                    else
                    {
                        worksheet.Cells[$"H{row}"].Value = "";
                    }

                    worksheet.Cells[$"I{row}"].Value = order.Order.Status;
                    worksheet.Cells[$"J{row}"].Value = order.Order.Category_Id;
                    worksheet.Cells[$"K{row}"].Value = order.Order.Type_Id;
                    worksheet.Cells[$"L{row}"].Value = order.Order.Responsible_Id;
                    worksheet.Cells[$"M{row}"].Value = order.Order.ProjectLead_Id;
                    worksheet.Cells[$"N{row}"].Value = order.Order.Payment_Term;
                    worksheet.Cells[$"O{row}"].Value = order.ContactPerson;
                }

                package.Save(); //Save the workbook.
            }
            return filePath;
        }

        public void ImportOrders(string filePath)
        {
            var orders = extractValuesFromXlsx(filePath);
            if(orders != null && orders.Count > 0)
            {
                // Task.Run(() => importOrders(orders));
                importOrders(orders);
            }
        }

        public async void importOrders(List<Order> orders)
        {
            var orderList = await _ordersRepository.GetAll();
            var allOrders = orderList.ToList();
            var defaultCategory = await _orderCategoriesRepository.GetSingle(x => x.IsDefault != null && (bool)x.IsDefault);
            var defaultType = await _orderTypesRepository.GetSingle(x => x.IsDefault != null && (bool)x.IsDefault);

            var userId = _authServices.GetUserId();

            foreach (var order in orders)
            {//TODO: This logic has been fixed on quick request, so we need to update this logic soon
                if (order.Number>0)
                {
                    var orderObjOnOrderNumber = allOrders.FirstOrDefault(x => x.Number == order.Number);
                    if (orderObjOnOrderNumber != null)
                    {
                        if (orderObjOnOrderNumber.Id > 0)
                        {
                            order.Id = orderObjOnOrderNumber.Id;
                        }
                    }
                    
                }

                if (order.Id == 0)
                {
                    if (order.Number == 0)
                    {
                        order.Number = getOrderNumber(allOrders.ToList());
                    }
                }
                else
                {
                    var orderObj = allOrders.FirstOrDefault(x => x.Id == order.Id);
                    if(orderObj != null)
                    {
                        order.Number = orderObj.Number;
                    }
                }

                if (order.Status == null || order.Status == 0)
                {
                    order.Status = Constants.CUSTOMER_ORDER_STATE_TO_BE_ASSIGNED;
                }

                if(defaultCategory != null && ( order.Category_Id == null || order.Category_Id == 0 ))
                {
                    order.Category_Id = defaultCategory.Id;
                }

                if (defaultType != null && (order.Type_Id == null || order.Type_Id == 0))
                {
                    order.Type_Id = defaultType.Id;
                }

                if (order.Status == Constants.CUSTOMER_ORDER_STATE_TO_BE_ASSIGNED)
                {
                    if ((order.Responsible_Id != null && order.Responsible_Id != 0) || !string.IsNullOrEmpty(order.Participant))
                    {
                        order.Status = Constants.CUSTOMER_ORDER_STATE_ONGOING;
                    }
                }
                else if (order.Status == Constants.CUSTOMER_ORDER_STATE_COMPLETED)
                {
                    if ((order.Responsible_Id != null && order.Responsible_Id != 0) || !string.IsNullOrEmpty(order.Participant))
                    {
                        order.Status = Constants.CUSTOMER_ORDER_STATE_ONGOING;
                    }
                }
                else if (order.Status != Constants.CUSTOMER_ORDER_STATE_TO_BE_ASSIGNED || order.Status == null)
                {
                    if ((order.Responsible_Id == null || order.Responsible_Id == 0) && string.IsNullOrEmpty(order.Participant))
                    {
                        order.Status = Constants.CUSTOMER_ORDER_STATE_TO_BE_ASSIGNED;
                    }
                }

               else if (order.Status == Constants.CUSTOMER_ORDER_STATE_ONGOING && order.Responsible_Id != null && order.Responsible_Id != 0)
                {
                    OrderStateModel orderStateModel = new OrderStateModel();
                    orderStateModel.userid = order.Responsible_Id ?? 0;
                    orderStateModel.state = Constants.CUSTOMER_ORDER_STATE_ONGOING;
                    order.Responsible_Status = JsonConvert.SerializeObject(orderStateModel);
                }

                if (order.Id == 0)
                {
                    order.Created_By = userId;
                    order.Created_On = DateTime.Now;
                    order.Updated_By = userId;
                    order.Updated_On = DateTime.Now;
                    var newOrder = await _ordersRepository.Add(order);

                    //must add it to allorders list
                    allOrders.Add(newOrder);
                }
                else
                {
                    order.Updated_By = userId;
                    order.Updated_On = DateTime.Now;
                    await _ordersRepository.Update(order);
                }
            }
        }

        private int getOrderNumber(List<Order> allRecords)
        {
            int numStarts = 10000;

            if (allRecords != null && allRecords.Count > 0)
            {
                numStarts = allRecords.Max(x => x.Number ?? numStarts);
            }

            numStarts = numStarts + 1;

            return numStarts;
        }

        public List<Order> extractValuesFromXlsx(string filePath)
        {
            List<Order> orders = new List<Order>();
            FileInfo file = new FileInfo(filePath);
          //  var _allCustomer=
            using (ExcelPackage package = new ExcelPackage(file))
            {

                _logger.LogInfo("Sheets Count =" + package.Workbook.Worksheets.Count);
                var workSheet = package.Workbook.Worksheets[0];
                var cells = workSheet.Cells;
                bool read = true;
                int row = 1;//start from the 2nd row
                while (read)
                {
                    row++;
                    var Id = cells[$"A{row}"].Text;
                    var customerId = cells[$"B{row}"].Text;
                    var number = cells[$"C{row}"].Text;
                    var projectName = cells[$"D{row}"].Text;
                    
                    var description = cells[$"E{row}"].Text;
                    if(!string.IsNullOrEmpty(number))
                    {
                        Order order = new Order();
                        {
                            //Id
                            var value = Id;
                            int parsedValue = 0;
                            if (int.TryParse(value, out parsedValue))
                            {
                                order.Id = parsedValue;
                            }
                        }

                        {
                            //customerid
                            var value = customerId;
                            int parsedValue = 0;
                            if (int.TryParse(value, out parsedValue))
                            {
                                order.CustomerId = parsedValue;
                            }
                        }

                        {
                            //number
                            var value = number;
                            int parsedValue = 0;
                            if (int.TryParse(value, out parsedValue))
                            {
                                order.Number = parsedValue;
                            }
                        }
                        {
                            //projectName
                            order.Name = projectName;
                        }
                        {
                            //description
                            order.Description = description;
                        }

                        {
                            //Tasks_Performed
                            order.Tasks_Performed = cells[$"F{row}"].Text;
                        }

                        {
                            //StartDate
                            var value = cells[$"G{row}"].Text;
                            order.StartDate = CommonHelper.ParseStringToDate(value);
                        }

                        {
                            //EndDate
                            var value = cells[$"H{row}"].Text;
                            order.EndDate = CommonHelper.ParseStringToDate(value);
                        }

                        {
                            //Status
                            var value = cells[$"I{row}"].Text;
                            int parsedValue = 0;
                            if (int.TryParse(value, out parsedValue))
                            {
                                order.Status = parsedValue;
                            }
                        }

                        {
                            //Category_Id
                            var value = cells[$"J{row}"].Text;
                            int parsedValue = 0;
                            if (int.TryParse(value, out parsedValue))
                            {
                                order.Category_Id = parsedValue;
                            }
                        }

                        {
                            //Type_Id
                            var value = cells[$"K{row}"].Text;
                            int parsedValue = 0;
                            if (int.TryParse(value, out parsedValue))
                            {
                                order.Type_Id = parsedValue;
                            }
                        }

                        {
                            //Responsible_Id
                            var value = cells[$"L{row}"].Text;
                            int parsedValue = 0;
                            if (int.TryParse(value, out parsedValue))
                            {
                                order.Responsible_Id = parsedValue;
                            }
                        }

                        {
                            //ProjectLead_Id
                            var value = cells[$"M{row}"].Text;
                            int parsedValue = 0;
                            if (int.TryParse(value, out parsedValue))
                            {
                                order.ProjectLead_Id = parsedValue;
                            }
                        }

                        {
                            //Payment_Term
                            var value = cells[$"N{row}"].Text;
                            int parsedValue = 0;
                            if (int.TryParse(value, out parsedValue))
                            {
                                order.Payment_Term = parsedValue;
                            }
                        }
                        {
                            //Contact Person name
                            var value = cells[$"O{row}"].Text;
                            int parsedValue = 0;
                            if (int.TryParse(value, out parsedValue))
                            {
                                order.Contact_Id = parsedValue;
                            }
                        }
                        orders.Add(order);
                    }
                    else
                    {
                        read = false;
                    }
                }
            }
            return orders;
        }


        public async Task<ProductWrapper> GetProductDetails(string barCode)
        {
            var allProducts = await _productsRepository.GetAll();
            if (!string.IsNullOrEmpty(barCode))
            {
                var getProduct = allProducts.FirstOrDefault(x => x.Barcode == barCode || x.Number == barCode);
                if (getProduct != null)
                {
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@product_id", getProduct.Id);
                    return await _dBProcedureRepository.GetProductInformation(parameters);
                }
            }
            return null;
        }

        public async Task<CustomerNetPrice> GetCustomerNetPriceForSaleOrder(Order orderObj, int productid)
        {
            var list = await _customerNetpricessRepository.GetMultiple(x => x.CustomerId == orderObj.CustomerId && x.ProductId == productid && x.ValidUntil >= DateTime.Now.Date);
            return list.OrderByDescending(x => x.ValidUntil).FirstOrDefault();
        }

    }
}
