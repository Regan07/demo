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

namespace Avalia.Urdal.API.Services.Hours
{
    public class HoursService: IHoursService
    {
        private readonly IDBProcedureRepository _dBProcedureManipulations;
        private readonly IAuthServices _authServices;
        private readonly IDBRepository<Order> _orderRepo;
        private readonly IDBRepository<SystemConfiguration> _systemConfigRepo;
        private readonly IDBRepository<HourAddition> _hourAdditionRepo;
        public HoursService(
            IDBProcedureRepository dBProcedureManipulations,
            IDBRepository<Order> orderRepo,
            IDBRepository<HourAddition> hourAdditionRepo,
            IDBRepository<SystemConfiguration> systemConfigRepo,
            IAuthServices authServices)
        {
            _hourAdditionRepo = hourAdditionRepo;
            _systemConfigRepo = systemConfigRepo;
            _orderRepo = orderRepo;
            _dBProcedureManipulations = dBProcedureManipulations;
            _authServices = authServices;
        }
        public async Task<string> ExportHoursReportAsXlsx(HoursFilter filter)
        {
            var allAdditions = await _hourAdditionRepo.GetAll();
            bool havingProjectModule = false;
            var systemConfigObj = await _systemConfigRepo.GetSingle(x => x.Id > 0);
            if (systemConfigObj != null && systemConfigObj.HasProjectModule != null && (bool)systemConfigObj.HasProjectModule)
            {
                havingProjectModule = true;
            }
            List<HourDetailModel> hours = new List<HourDetailModel>();
            var parameters = new DynamicParameters();
            parameters.Add("@type", filter.Type ?? string.Empty);
            if (filter.State != "invoiced")
            {
                parameters.Add("@state", filter.State ?? string.Empty);
            }
            else
            {
                parameters.Add("@state", "");
            }
            parameters.Add("@fromdate", filter.Start != null ? CommonHelper.GetSQLDateTime((DateTime)filter.Start) : CommonHelper.GetSQLDateTime(DateTime.Now.AddYears(-20)));//take last 20 years if date is null
            parameters.Add("@tilldate", filter.End != null ? CommonHelper.GetSQLDateTime((DateTime)filter.End) : CommonHelper.GetSQLDateTime(DateTime.Now.AddYears(1)));//add 1 year if date is null

            string orders = string.Empty;
            if (filter.Orders != null && filter.Orders.Count > 0)
            {
                orders = string.Join(',', filter.Orders);
            }
            parameters.Add("@orders", orders);

            string employees = string.Empty;
            if (filter.Users != null && filter.Users.Count > 0)
            {
                employees = string.Join(',', filter.Users);
            }
            parameters.Add("@employees", employees);

            //_authServices.GetUserId();
            hours = _dBProcedureManipulations.GetHoursReport(parameters).Result.ToList();
            if (filter.State == "invoiced")
            {
                hours = hours.Where(x => x.Invoice_Id > 0 && x.State =="approved").ToList();
            }
            //var _checkPM= ordersRepository.GetById()
            if (!_authServices.IsAdmin())
            {
                hours= hours.Where(x => x.User_Id == _authServices.GetUserId() || x.ProjectLead_Id == _authServices.GetUserId()).ToList();
            }

            string tempDir = CommonHelper.GetTempFolderPath();
            string fileName = "Hours_Report_";
            if (filter.Orders != null && filter.Orders.Count > 0)
            {
                var orderObj = await _orderRepo.GetSingle(x => x.Id == filter.Orders[0]);
                if (orderObj != null)
                {
                    fileName = $"{orderObj.Number}_";
                }

            }
            string filePath = tempDir + fileName + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
            var columns = new List<string>() { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P" };

            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                // add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Hours Report");
                int row = 0;
                int column = 0;
                //Headers
                row++;

                worksheet.Cells[$"{columns[column]}{row}"].Value = "Dato";//Date
                worksheet.Cells[$"{columns[column]}{row}"].Style.Font.Bold = true;
                
                
                column++;
                worksheet.Cells[$"{columns[column]}{row}"].Value = "Uke";//Week
                worksheet.Cells[$"{columns[column]}{row}"].Style.Font.Bold = true;
                
               
                if (havingProjectModule)
                {
                    column++;
                    worksheet.Cells[$"{columns[column]}{row}"].Value = "Prosjekt nummer"; // Order
                    worksheet.Cells[$"{columns[column]}{row}"].Style.Font.Bold = true;

                    column++;
                    worksheet.Cells[$"{columns[column]}{row}"].Value = "prosjekt navn";//Order
                    worksheet.Cells[$"{columns[column]}{row}"].Style.Font.Bold = true;
                }
                
                column++;
                worksheet.Cells[$"{columns[column]}{row}"].Value = havingProjectModule ? "Ordre nummer" : "Prosjekt nummer"; // Order
                worksheet.Cells[$"{columns[column]}{row}"].Style.Font.Bold = true;

                column++;
                worksheet.Cells[$"{columns[column]}{row}"].Value = havingProjectModule ? "Ordre navn" : "prosjekt navn";//Order
                worksheet.Cells[$"{columns[column]}{row}"].Style.Font.Bold = true;
                
                column++;
                worksheet.Cells[$"{columns[column]}{row}"].Value = "Klokkeslett";//Clock time 07:00 - 11:00
                worksheet.Cells[$"{columns[column]}{row}"].Style.Font.Bold = true;
                
                column++;
                worksheet.Cells[$"{columns[column]}{row}"].Value = "Timer";//Hours
                worksheet.Cells[$"{columns[column]}{row}"].Style.Font.Bold = true;
                
                column++;
                worksheet.Cells[$"{columns[column]}{row}"].Value = "Tillegg"; // Additions
                worksheet.Cells[$"{columns[column]}{row}"].Style.Font.Bold = true;

                column++;
                worksheet.Cells[$"{columns[column]}{row}"].Value = "Pause tid"; // Break Time
                worksheet.Cells[$"{columns[column]}{row}"].Style.Font.Bold = true;

                column++;
                worksheet.Cells[$"{columns[column]}{row}"].Value = "Faktura"; // To Invoice
                worksheet.Cells[$"{columns[column]}{row}"].Style.Font.Bold = true;

                column++;
                worksheet.Cells[$"{columns[column]}{row}"].Value = "Bruker";//Employee
                worksheet.Cells[$"{columns[column]}{row}"].Style.Font.Bold = true;

                column++;
                worksheet.Cells[$"{columns[column]}{row}"].Value = "Type";//Timetype
                worksheet.Cells[$"{columns[column]}{row}"].Style.Font.Bold = true;

                column++;
                worksheet.Cells[$"{columns[column]}{row}"].Value = "Stat"; // Status
                worksheet.Cells[$"{columns[column]}{row}"].Style.Font.Bold = true;

                column++;
                worksheet.Cells[$"{columns[column]}{row}"].Value = "Kommentar";//Comments
                worksheet.Cells[$"{columns[column]}{row}"].Style.Font.Bold = true;

                column++;
                worksheet.Cells[$"{columns[column]}{row}"].Value = "Godkjent av/dato";//Approved by / date
                worksheet.Cells[$"{columns[column]}{row}"].Style.Font.Bold = true;


                //Insert Data in the sheet
                foreach (var item in hours.OrderBy(x=>x.Start_Date))
                {
                    row++;
                    column = 0;
                    worksheet.Cells[$"{columns[column]}{row}"].Value = item.Start_Date.Value.ToString("dd.MM.yyyy");
                    
                    column++;
                    worksheet.Cells[$"{columns[column]}{row}"].Value = CommonHelper.GetIso8601WeekOfYear(item.Start_Date.Value).ToString();
                    
                                      
                    if (havingProjectModule)
                    {
                        column++;
                        worksheet.Cells[$"{columns[column]}{row}"].Value = item.OrderProjectNumber;
                        column++;
                        worksheet.Cells[$"{columns[column]}{row}"].Value = item.OrderProjectName;
                    }

                    column++;
                    worksheet.Cells[$"{columns[column]}{row}"].Value = item.OrderNumber;
                    
                    column++;
                    worksheet.Cells[$"{columns[column]}{row}"].Value = item.OrderName;
                    
                    column++;
                    worksheet.Cells[$"{columns[column]}{row}"].Value = item.Start_Date.Value.ToString("HH:mm") +"-"+ item.End_Date.Value.ToString("HH:mm");
                    
                    column++;
                    worksheet.Cells[$"{columns[column]}{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(item.Amount ?? 0);

                    column++;
                    var hourAdditions = item.HourAdditions;
                    var hourAdditionString = string.Empty;
                    if (!string.IsNullOrEmpty(hourAdditions))
                    {
                        try
                        {
                            var hourAdditionsList = JsonConvert.DeserializeObject<List<OrderDashboardHourAdditionsResult>>(hourAdditions);
                            if (hourAdditionsList != null && hourAdditionsList.Count > 0)
                            {
                                var firstHourAddition = hourAdditionsList[0];
                                if (firstHourAddition.Addition_Hours > 0 && firstHourAddition.Addition_Id > 0)
                                {
                                    var hourAdditionObj = allAdditions.FirstOrDefault(x => x.Id == firstHourAddition.Addition_Id);
                                    if (hourAdditionObj != null)
                                    {
                                        hourAdditionString = $"{hourAdditionObj.Name} - {CommonHelper.FormatNumberToNorwegianFormat(firstHourAddition.Addition_Hours)}";
                                    }
                                }
                            }
                        }catch
                        {
                        }
                    }
                    worksheet.Cells[$"{columns[column]}{row}"].Value = hourAdditionString;

                    column++;
                    worksheet.Cells[$"{columns[column]}{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(item.Break_Hr ?? 0);
                    
                    column++;
                    worksheet.Cells[$"{columns[column]}{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(item.To_Invoice ?? 0);

                    column++;
                    worksheet.Cells[$"{columns[column]}{row}"].Value = item.EmployeeName;

                    column++;
                    worksheet.Cells[$"{columns[column]}{row}"].Value = item.WorkTypeName;

                    column++;
                    worksheet.Cells[$"{columns[column]}{row}"].Value = CommonHelper.GetHourStateString(item.State);

                    column++;
                    worksheet.Cells[$"{columns[column]}{row}"].Value = item.Comments;
                    
                    column++;
                    if (item.State == "approved")
                    {
                        if (item.Approved_At.HasValue)
                        {
                            worksheet.Cells[$"{columns[column]}{row}"].Value = item.ApprovedByName + "/" + item.Approved_At.Value.ToString("dd.MM.yyyy");
                        }
                        else
                        {
                            worksheet.Cells[$"{columns[column]}{row}"].Value = item.ApprovedByName ;
                        }
                        
                    }
                    else
                    {
                        worksheet.Cells[$"{columns[column]}{row}"].Value = "";
                    }

                }
                var totalColumns = havingProjectModule ? 16 : 14;
                for (int i = 1; i <= totalColumns; i++)
                {
                    worksheet.Column(i).Width = 15;
                }


                package.Save(); //Save the workbook.
            }
            return filePath;
        }
    }
}
