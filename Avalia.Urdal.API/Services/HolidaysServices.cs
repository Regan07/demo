using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.AdminModels;

namespace Avalia.Urdal.API.Services
{
    public class HolidaysServices : IHolidaysServices
    {
        private readonly IDBRepository<Holiday> _holidaysRepository;
        private readonly IHolidayAPIConfiguration _holidayAPIConfiguration;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        public HolidaysServices(IDBRepository<Holiday> holidaysRepository,
            IHolidayAPIConfiguration holidayAPIConfiguration,
            IConnectionStringProvider  connectionStringProvider,
            IDBBackgroundActionsManager backgroundActionsManager)
        {
            _holidaysRepository = holidaysRepository;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
            _holidayAPIConfiguration = holidayAPIConfiguration;
        }

        public HolidaysServices(
            IConfiguration configuration,
            IConnectionStringProvider connectionStringProvider,
            IDBBackgroundActionsManager backgroundActionsManager,
            Tenant tenant,
            IHolidayAPIConfiguration holidayAPIConfiguration)
        {
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
            _holidaysRepository = new DBRepository<Holiday>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _holidayAPIConfiguration = holidayAPIConfiguration;
        }

        public async Task SyncHolidays(string countryCode)
        {

            string allCountries = _holidayAPIConfiguration.EligibleCountriesForSync;
            List<string> countries = allCountries.Split(',').ToList();
            if (countries.Contains(countryCode))
            {
                int year = DateTime.Now.Year;
                var existingRecords = await _holidaysRepository.GetMultiple(x => x.Year == year);
                if (existingRecords == null || existingRecords.Count() == 0)
                {
                    var holidays = getHolidaysOfTheYear(year, countryCode);
                    if (holidays != null)
                    {
                        foreach (var item in holidays)
                        {
                            Holiday entity = new Holiday();
                            entity.Year = year;
                            entity.En_Name = item.englishName;
                            entity.No_Name = item.localName;
                            entity.Date = new DateTime(item.date.year, item.date.month, item.date.day);
                            await _holidaysRepository.Add(entity);
                        }
                    }
                }
            }

        }

        private List<HolidayModel> getHolidaysOfTheYear(int year, string country)
        {
            try
            {
                StringBuilder url = new StringBuilder(_holidayAPIConfiguration.ApiUrl);
                string query = $"&year={year}&country={country}";
                url.Append(query);
                WebRequest request = WebRequest.Create(url.ToString());
                var response = request.GetResponse();
                var serializer = new JsonSerializer();

                var responseStream = response.GetResponseStream();
                var responseString = new StreamReader(responseStream).ReadToEnd();
                if (!string.IsNullOrEmpty(responseString))
                {
                    var holidaysResult = JsonConvert.DeserializeObject<List<HolidayModel>>(responseString);
                    return holidaysResult;
                }
                else
                {
                    return null;
                }
            }
            catch
            {
                return null;
            }
        }
    }
}