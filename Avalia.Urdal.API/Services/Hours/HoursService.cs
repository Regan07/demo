using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DTO;
using Dapper;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Avalia.Urdal.API.Services.Hours
{
    public class HoursService: IHoursService
    {
        private readonly IDBProcedureRepository _dBProcedureManipulations;
        private readonly IAuthServices _authServices;
        public HoursService(
            IDBProcedureRepository dBProcedureManipulations,
            IAuthServices authServices)
        {
            _dBProcedureManipulations = dBProcedureManipulations;
            _authServices = authServices;
        }
        public string ExportHoursReportAsXlsx(HoursFilter filter)
        {
            List<HourDetailModel> hours = new List<HourDetailModel>();
            var parameters = new DynamicParameters();
            parameters.Add("@type", filter.Type ?? string.Empty);
            parameters.Add("@state", filter.State ?? string.Empty);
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
            hours = _dBProcedureManipulations.GetHoursWithFilters(parameters);
            //var _checkPM= ordersRepository.GetById()
            if (!_authServices.IsAdmin())
            {
                hours= hours.Where(x => x.User_Id == _authServices.GetUserId() || x.ProjectLead_Id == _authServices.GetUserId()).ToList();
            }
          


            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + "Hours_Report_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                // add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Hours Report");

                int row = 0;

                //Headers
                row++;
                
                package.Save(); //Save the workbook.
            }
            return filePath;
        }
    }
}
