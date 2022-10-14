using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using CsvHelper;
using CsvHelper.Configuration;
using Newtonsoft.Json;
using Renci.SshNet;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class VismaServices : IVismaServices
    {
        private readonly IDBRepository<InvoiceItem> _invoiceItemsRepository;
        private readonly IDBRepository<Order> _ordersRepository;
        private readonly IDBRepository<VismaConfiguration> _vismaConfigRepository;
        private readonly IDBRepository<Equipment> _equipmentsRepository;
        private readonly IDBRepository<User> _usersRepository;
        private readonly IDBRepository<OrderEquipment> _orderEquipmentsRepository;
        private readonly IDBRepository<Invoice> _invoicesRepository;
        private readonly IDBRepository<InvoiceActivity> _invoiceActivitiesRepository;
        private readonly IAuthServices _authServices;
        private readonly ILoggerManager _logger;

        public VismaServices(IDBRepository<InvoiceItem> invoiceItemsRepository,
            IDBRepository<Order> ordersRepository,
            IDBRepository<VismaConfiguration> vismaConfigRepository,
            IDBRepository<Equipment> equipmentsRepository,
            IDBRepository<User> usersRepository,
            IDBRepository<OrderEquipment> orderEquipmentsRepository,
            IDBRepository<Invoice> invoicesRepository,
            IDBRepository<InvoiceActivity> invoiceActivitiesRepository,
            IAuthServices authServices,
            ILoggerManager logger)
        {
            _invoiceItemsRepository = invoiceItemsRepository;
            _ordersRepository = ordersRepository;
            _vismaConfigRepository = vismaConfigRepository;
            _equipmentsRepository = equipmentsRepository;
            _usersRepository = usersRepository;
            _orderEquipmentsRepository = orderEquipmentsRepository;
            _invoicesRepository = invoicesRepository;
            _invoiceActivitiesRepository = invoiceActivitiesRepository;
            _authServices = authServices;
            _logger = logger;
        }

        public async Task<Invoice> Export(Invoice invoice)
        {
            var vismaConfig = await _vismaConfigRepository.GetSingle(x => x.Id != 0);
            if(vismaConfig == null)
            {
                throw new Exception("No visma configuration found!");
            }

            var invoiceItems = await _invoiceItemsRepository.GetMultiple(x => x.Invoice_Id == invoice.Id);

            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HasHeaderRecord = false,
                Delimiter = ";"
            };

            var orderObj = await _ordersRepository.GetById(invoice.Order_Id);
            if (orderObj == null)
            {
                throw new Exception("Order is not found!");
            }

            //prepare the header
            VismaExportHeader vismaExportHeader = new VismaExportHeader();

            int orderNumber = orderObj.Number ?? 0;

            vismaExportHeader.Column_1 = "H";
            var customerObj = JsonConvert.DeserializeObject<Customer>(invoice.CustomerData);
            if(customerObj != null && customerObj.Custom_Number != null)
            {
                vismaExportHeader.Column_7 = customerObj.Custom_Number.Value.ToString();//7 kundenummer - CustNo
            }
            if(orderObj.StartDate != null)
            {
                vismaExportHeader.Column_23 = orderObj.StartDate.Value.ToString("yyyyMMdd");//23 Ordredato - OrdDt (format yyyymmdd)
            }

            vismaExportHeader.Column_31 = orderNumber.ToString();//31 - opplysning (Ordernr from our system)

            vismaExportHeader.Column_57 = invoice.OurReferenceName;
            vismaExportHeader.Column_58 = invoice.Your_Reference;

            var orderEquipments = await _orderEquipmentsRepository.GetMultiple(x => x.Order_Id == orderObj.Id);
            if(orderEquipments != null && orderEquipments.Count() > 0)
            {
                var orderEquipmentObj = orderEquipments.FirstOrDefault();
                if(orderEquipmentObj != null)
                {
                    var equipment = await _equipmentsRepository.GetById(orderEquipmentObj.Equipment_Id);
                    if(equipment != null)
                    {
                        vismaExportHeader.Column_30 = equipment.HourMeter != null ? equipment.HourMeter.Value.ToString() : null;
                        vismaExportHeader.Column_83 = equipment.Serial_Number;
                    }
                }
            }

            if(orderObj.ProjectLead_Id != null)
            {
                var projectLeadObj = await _usersRepository.GetById((int)orderObj.ProjectLead_Id);
                if(projectLeadObj != null && !string.IsNullOrEmpty(projectLeadObj.Employee_Number))
                {
                    vismaExportHeader.Column_59 = projectLeadObj.Employee_Number;
                    vismaExportHeader.Column_62 = projectLeadObj.Employee_Number;
                }
            }

            //default values
            vismaExportHeader.Column_43 = vismaConfig.Department;
            vismaExportHeader.Column_61 = vismaConfig.Label;
            vismaExportHeader.Column_70 = vismaConfig.ContractType;
            vismaExportHeader.Column_71 = vismaConfig.OrderType;
            vismaExportHeader.Column_77 = vismaConfig.RentalNo;
            vismaExportHeader.Column_82 = vismaConfig.AccountSet;


            List<VismaExportLine> vismaExportLines = new List<VismaExportLine>();
            string noteFilePath = null;
            //prepare the memo file 
            if (!string.IsNullOrEmpty(invoice.Comments))
            {
                string noteFileName = $"note_{orderNumber}.txt";
                noteFilePath = Path.Combine(CommonHelper.GetTempFolderPath(), noteFileName);
                File.WriteAllText(noteFilePath, invoice.Comments);
                VismaExportLine line = new VismaExportLine();
                line.Column_1 = "L";
                line.Column_3 = "M";
                line.Column_66 = $@"\\app78494\prog-78494$\VismaDok\VismaEDI\F40001\ORDERSR\Memo\{noteFileName}";
                vismaExportLines.Add(line);
            }

            foreach (var item in invoiceItems)
            {
                VismaExportLine line = new VismaExportLine();
                line.Column_1 = "L";
                line.Column_3 = item.Number;
                line.Column_4 = item.Description;
                if(item.Qty != null)
                {
                    line.Column_5 = item.Qty.Value.ToString();
                }
                if(item.Price != null)
                {
                    line.Column_6 = item.Price.Value.ToString();
                }
                if(item.Discount != null)
                {
                    line.Column_13 = item.Discount.Value.ToString();
                }
                line.Column_72 = vismaConfig.AccountSetForLine;//default

                vismaExportLines.Add(line);
            }

            string ediPath = Path.Combine(CommonHelper.GetTempFolderPath(), $"edi_{orderNumber}.edi");
            using (var writer = new StreamWriter(ediPath))
            using (var csv = new CsvWriter(writer, config))
            {
                csv.WriteRecords(new List<VismaExportHeader> { vismaExportHeader });
                csv.WriteRecords(vismaExportLines);
            }

            //upload to ftp
            //upload the csv
            await Task.Run(() => UploadToFtp(vismaConfig, ediPath, null));
            //upload the note file
            if(File.Exists(noteFilePath))
            {
                await Task.Run(() => UploadToFtp(vismaConfig, noteFilePath, "Memo"));
            }

            invoice.Exported_For_Visma = true;
            await _invoicesRepository.Update(invoice);


            //add invoice activity
            InvoiceActivity invoiceActivity = new InvoiceActivity();
            invoiceActivity.Date_On = DateTime.Now;
            invoiceActivity.Invoice_Id = invoice.Id;
            invoiceActivity.Subject = $"Faktura {invoice.Number}";
            invoiceActivity.Type = Constants.INVOICE_COMPLETION_TYPE_SAVE_AND_EXPORT_TO_VISMA;
            invoiceActivity.UserId = _authServices.GetUserId();
            invoiceActivity.Recepient = "Eksportert til Visma";

            await _invoiceActivitiesRepository.Add(invoiceActivity);

            return invoice;
        }

        private bool UploadToFtp(VismaConfiguration vismaConfig, string filePath, string folderPath)
        {
            try
            {
                string fileNameWithPath = Path.GetFileName(filePath);
                if (!string.IsNullOrEmpty(folderPath))
                {
                    //make sure directory
                    fileNameWithPath = Path.Combine(folderPath, Path.GetFileName(filePath));
                }
                if (vismaConfig.Is_Sftp != null && (bool)vismaConfig.Is_Sftp)
                {
                    using (SftpClient sftp = new SftpClient(vismaConfig.Address, vismaConfig.Username, vismaConfig.Password))
                    {
                        sftp.Connect();

                        //make sure directory
                        if (!string.IsNullOrEmpty(folderPath))
                        {
                            try
                            {
                                sftp.CreateDirectory(folderPath);
                            }
                            catch (Exception ex)
                            {

                            }
                        }

                        using (FileStream filestream = File.OpenRead(filePath))
                        {
                            sftp.UploadFile(filestream, fileNameWithPath);
                            sftp.Disconnect();
                        }
                    }
                    return true;
                }
                else
                {
                    try
                    {
                        if (!string.IsNullOrEmpty(folderPath))
                        {
                            string url = vismaConfig.Address;
                            if (url.EndsWith("/"))
                            {
                                url = url + folderPath;
                            }
                            else
                            {
                                url = url + "/" + folderPath;
                            }
                            FtpWebRequest requestDir = (FtpWebRequest)FtpWebRequest.Create(new Uri(url));
                            requestDir.Method = WebRequestMethods.Ftp.MakeDirectory;
                            requestDir.Credentials = new NetworkCredential(vismaConfig.Username, vismaConfig.Password);
                            requestDir.UsePassive = true;
                            requestDir.UseBinary = true;
                            requestDir.KeepAlive = false;
                            FtpWebResponse response = (FtpWebResponse)requestDir.GetResponse();
                            Stream ftpStream = response.GetResponseStream();

                            ftpStream.Close();
                            response.Close();
                        }
                    }
                    catch (Exception ex)
                    {

                    }

                    using (var client = new WebClient())
                    {
                        client.Credentials = new NetworkCredential(vismaConfig.Username, vismaConfig.Password);
                        client.BaseAddress = vismaConfig.Address;
                        client.UploadFile(fileNameWithPath, WebRequestMethods.Ftp.UploadFile, filePath); //since the baseaddress
                        return true;
                    }
                }
            }
            catch(Exception ex)
            {
                _logger.LogError(ex.ToString());
                throw ex;
            }
        }
    }
}
