using DigitoolService.Lib.DAL;
using DigitoolService.Lib.DAL.AdminModels;
using DigitoolService.Lib.DAL.Models;
using DigitoolService.Lib.Helper;
using DigitoolService.Lib.Model;
using DigitoolService.Lib.Model.DefaultContent;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitoolService.Lib.Services.DefaultContent
{
    public class DefaultContentServices
    {
        private readonly DBRepository<DefaultMailContent> _defaultMailContentManipulations;
        private readonly DBRepository<Appointment> _appointmentManipulations;
        private readonly DBRepository<Order> _orderManipulations;
        private readonly DBRepository<Customer> _customerManipulations;
        private readonly DBRepository<CalendarMeetingState> _calendarMeetingStateManipulations;
        private readonly DBRepository<CalendarMeetingType> _calendarMeetingTypeManipulations;
        private readonly DBRepository<DefaultSmsContent> _defaultSmsContentManipulations;

        private readonly IConfiguration _configuration;

        public DefaultContentServices(IConfiguration configuration, Tenant tenant)
        {
            _configuration = configuration;
            _defaultMailContentManipulations = new DBRepository<DefaultMailContent>(_configuration, tenant);
            _appointmentManipulations = new DBRepository<Appointment>(_configuration, tenant);
            _orderManipulations = new DBRepository<Order>(_configuration, tenant);
            _customerManipulations = new DBRepository<Customer>(_configuration, tenant);
            _calendarMeetingStateManipulations = new DBRepository<CalendarMeetingState>(_configuration, tenant);
            _calendarMeetingTypeManipulations = new DBRepository<CalendarMeetingType>(_configuration, tenant);
            _defaultSmsContentManipulations = new DBRepository<DefaultSmsContent>(_configuration, tenant);
        }

        public string GetBodyContent(MailContentGetModel obj)
        {
            var body = string.Empty;
            var defaultMailContent = _defaultMailContentManipulations.GetSingle(x => x.Action.Equals(obj.Action));
            var standardFooter = _defaultMailContentManipulations.GetSingle(x => x.Action.Equals(Constants.STANDARD_FOOTER));
            var standardFooterContent = standardFooter != null ? standardFooter.Content : string.Empty;
            if (defaultMailContent != null)
            {
                body = replacePlaceHoldersValues(defaultMailContent.Content, obj.Module, obj.RecordId);
                string footerPlaceholder = "{" + Constants.STANDARD_FOOTER + "}";
                if (body.Contains(footerPlaceholder))
                {
                    body = body.Replace(footerPlaceholder, standardFooterContent);
                }

            }
            return body;
        }
        public string GetMailSubjectContent(MailContentGetModel obj)
        {
            var subject = string.Empty;
            var defaultMailContent = _defaultMailContentManipulations.GetSingle(x => x.Action.Equals(obj.Action));
            if (defaultMailContent != null && !string.IsNullOrEmpty(defaultMailContent.Subject))
            {
                subject = replacePlaceHoldersValues(defaultMailContent.Subject, obj.Module, obj.RecordId);
            }
            return subject;
        }

        public string GetSmsBodyContent(MailContentGetModel obj)
        {
            var body = string.Empty;
            var defaultMailContent = _defaultSmsContentManipulations.GetSingle(x => x.Action.Equals(obj.Action));
            if (defaultMailContent != null)
            {
                body = replacePlaceHoldersValues(defaultMailContent.Content, obj.Module, obj.RecordId);
            }
            return body;
        }

        private string replacePlaceHoldersValues(string body, int module, int recordId)
        {
            var moduleFields = GetModuleFieldsByModule();
            if (moduleFields != null && moduleFields.Count > 0)
            {
                /*Replace placeholders by values for modules*/
                Dictionary<string, object> moduleFieldValues = new Dictionary<string, object>();
                switch (module)
                {
                    case 19:
                        moduleFieldValues = GetDocumentTemplateFieldValues(module, recordId, new Dictionary<string, string>());
                        break;
                }
                foreach (var moduleField in moduleFields)
                {
                    string placeholder = "{" + moduleField.Name + "}";
                    if (body.Contains(placeholder))
                    {
                        var keyValuePair = moduleFieldValues.FirstOrDefault(x => x.Key == moduleField.Name);
                        var valueToSet = keyValuePair.Value != null ? keyValuePair.Value.ToString() : "";
                        valueToSet = valueToSet.Replace(System.Environment.NewLine, "<br/>");
                        body = body.Replace(placeholder, valueToSet);
                    }
                }
            }
            return body;
        }

        private List<DocumentContent> GetModuleFieldsByModule()
        {
            // NEED TO CHECK THIS PATH LOGIC, WHETHER IT IS GIVING CORRECT PATH FOR THE FILE TO BE READ!!!!
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory + @"DocumentTemplates\Appointment.txt");
            List<DocumentContent> moduleFields = new List<DocumentContent>();
            if (File.Exists(filePath))
            {
                var fileContent = File.ReadAllText(filePath);
                if (!string.IsNullOrEmpty(fileContent))
                {
                    if (fileContent.Contains("\r"))
                    {
                        fileContent = fileContent.Replace("\r", string.Empty);
                    }
                    if (fileContent.Contains("\n"))
                    {
                        fileContent = fileContent.Replace("\n", string.Empty);
                    }
                    var variables = JsonConvert.DeserializeObject<List<DocumentContent>>(fileContent);
                    moduleFields = variables.ToList();
                }
            }
            return moduleFields;
        }

        private Dictionary<string, object> GetDocumentTemplateFieldValues(int module, int recordId, Dictionary<string, string> properties)
        {
            var moduleFieldValues = new Dictionary<string, object>();
            switch (module)
            {
                case 19: //Appointments
                    {
                        var obj = _appointmentManipulations.GetById(recordId);
                        if (obj != null)
                        {
                            moduleFieldValues = CommonHelper.ToDictionary<object>(obj);
                            // CustomerName
                            string customerName = string.Empty;
                            if (obj.OrderId != null && obj.OrderId > 0)
                            {
                                var orderObj = _orderManipulations.GetSingle(x => x.Id == obj.OrderId);
                                if (orderObj != null && orderObj.CustomerId != 0)
                                {
                                    var customerObj = _customerManipulations.GetSingle(x => x.Id == orderObj.CustomerId);
                                    if (customerObj != null)
                                    {
                                        customerName = customerObj.Name;
                                    }
                                }
                            }
                            moduleFieldValues["CustomerName"] = customerName;

                            // Number
                            string orderNumber = string.Empty;
                            if (obj.OrderId != null && obj.OrderId > 0)
                            {
                                var orderObj = _orderManipulations.GetSingle(x => x.Id == obj.OrderId);
                                if (orderObj != null && orderObj.Number != 0)
                                {
                                    orderNumber = orderObj.Number.ToString();
                                }
                            }
                            moduleFieldValues["Number"] = orderNumber;

                            // Status
                            string statusName = string.Empty;
                            var statusObj = _calendarMeetingStateManipulations.GetSingle(x => x.Id == obj.Status);
                            if (statusObj != null)
                            {
                                statusName = statusObj.Name;
                            }
                            moduleFieldValues["Status"] = statusName;

                            // Type
                            string typeName = string.Empty;
                            var typeObj = _calendarMeetingTypeManipulations.GetSingle(x => x.Id == obj.Type);
                            if (typeObj != null)
                            {
                                typeName = typeObj.Name;
                            }
                            moduleFieldValues["AppointmentType"] = typeName;

                            // Startdate format
                            if (obj.StartDate != null)
                            {
                                moduleFieldValues["StartDate"] = obj.StartDate.Value.Date.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture);
                            }

                            // Duration
                            string appointStartsAt = string.IsNullOrEmpty(obj.StartAt) ? "00:00" : obj.StartAt;
                            string appointEndsAt = string.IsNullOrEmpty(obj.EndAt) ? "23:00" : obj.EndAt;
                            string appointmentDate = obj.StartDate.Value.Date.ToString("dd-MM-yyyy");
                            var startDateTime = DateTime.ParseExact(appointmentDate + " " + appointStartsAt, "dd-MM-yyyy HH:mm", CultureInfo.InvariantCulture);
                            var endDateTime = DateTime.ParseExact(appointmentDate + " " + appointEndsAt, "dd-MM-yyyy HH:mm", CultureInfo.InvariantCulture);
                            TimeSpan timeSpan = endDateTime - startDateTime;
                            moduleFieldValues["Duration"] = timeSpan.TotalHours;
                        }
                    }
                    break;
            }

            // do the template filling action here
            foreach (var item in properties)
            {
                if (!moduleFieldValues.ContainsKey(item.Key))
                {
                    moduleFieldValues[item.Key] = item.Value;
                }
            }

            foreach (var item in moduleFieldValues)
            {
                if (item.Value != null && item.Value.GetType() == typeof(DateTime))
                {
                    moduleFieldValues[item.Key] = ((DateTime)item.Value).ToString("dd.MM.yyyy");
                }
            }
            return moduleFieldValues;
        }
    }
}
