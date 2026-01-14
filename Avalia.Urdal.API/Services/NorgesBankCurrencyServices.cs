using Avalia.Urdal.DAL.AdminModels;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Threading.Tasks;
using System.Threading;
using System;
using Avalia.Urdal.BLL.Models;
using Azure.Core;
using Avalia.Urdal.API.Services.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using Avalia.Urdal.DAL.Models;
using System.Text;
using Microsoft.Graph;
using System.Linq;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Text;
using System.Globalization;
using PdfSharp.Charting;
using Avalia.Urdal.DAL.Interfaces;
using Microsoft.Extensions.Configuration;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL;

namespace Avalia.Urdal.API.Services
{
    public class NorgesBankCurrencyServices : INorgesBankCurrencyServices
    {
        private readonly INorgesBankAPIConfiguration _norgesBankConfiguration;
        private readonly IDBRepository<CurrencyList> _currencyListManipulations;
        private readonly IDBRepository<Currency> _currencyRepository;
        private IConfiguration _configuration;
        private IConnectionStringProvider _connectionStringProvider;
        private IDBBackgroundActionsManager _backgroundActionsManager;
        private ILoggerManager _loggerManager;
        private Tenant _tenant;

        public NorgesBankCurrencyServices(INorgesBankAPIConfiguration norgesBankConfiguration,
            IDBRepository<CurrencyList> currencyListManipulations,
            IDBRepository<Currency> currencyRepository)
        {
            _norgesBankConfiguration = norgesBankConfiguration;
            _currencyListManipulations = currencyListManipulations;
            _currencyRepository = currencyRepository;
        }

        public NorgesBankCurrencyServices(IConfiguration configuration, IConnectionStringProvider connectionStringProvider, IDBBackgroundActionsManager backgroundActionsManager, ILoggerManager loggerManager, Tenant tenant, INorgesBankAPIConfiguration norgesBankConfiguration)
        {
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
            _loggerManager = loggerManager;
            _tenant = tenant;

            _norgesBankConfiguration = norgesBankConfiguration;
            _currencyListManipulations = new DBRepository<CurrencyList>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _currencyRepository = new DBRepository<Currency>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
        }

        public async Task<List<NorgesBankResponseModel>> ReadCurrencyRates()
        {
            var allCurrencies = await _currencyListManipulations.GetAll();

            List<NorgesBankResponseModel> data = new List<NorgesBankResponseModel>();

            string url = _norgesBankConfiguration.Url;
            url = url.Replace("**currency_list**", String.Join("+", allCurrencies.Select(x => x.Name).ToArray()));

            var responseString = await MakeAPIRequest("GET", url, string.Empty);

            if (!string.IsNullOrEmpty(responseString))
            {
                NorgesBankJson result = JsonConvert.DeserializeObject<NorgesBankJson>(responseString);

                long dimFreqIndex = 0;
                long dimBaseCurrencyIndex = 0;
                long dimQuoteCurrencyIndex = 0;
                long dimTenorIndex  = 0;
                var dimensions = result.Data.Structure.Dimensions;
                foreach (var dimension in dimensions.Series.Select((x, i) => new { Value = x, Index = i }))
                {
                    if (dimension.Value.Id == "FREQ") dimFreqIndex = dimension.Index;
                    if (dimension.Value.Id == "BASE_CUR") dimBaseCurrencyIndex = dimension.Index;
                    if (dimension.Value.Id == "QUOTE_CUR") dimQuoteCurrencyIndex = dimension.Index;
                    if (dimension.Value.Id == "TENOR") dimTenorIndex = dimension.Index;
                }

                // Get last updated date
                var lastUpdatedDate = DateTime.Now.AddDays(-1);
                foreach (var observation in dimensions.Observation.Select((x, i) => new { Value = x, Index = i }))
                {
                    if (observation.Value.Id == "TIME_PERIOD")
                    {
                        var timePeriodValue = observation.Value.Values[0] ?? null;
                        if (timePeriodValue != null)
                        {
                            lastUpdatedDate = timePeriodValue.Start.DateTime;
                        }
                    }
                }

                long attrDecimalIndex = 0;
                long attrCalculatedIndex = 0;
                long attrMultiplierIndex = 0;
                long attrCollectionIndex = 0;
                var attributes = result.Data.Structure.Attributes;
                foreach (var attribute in attributes.Series.Select((x, i) => new { Value = x, Index = i }))
                {
                    if (attribute.Value.Id == "DECIMALS") attrDecimalIndex = attribute.Index;
                    if (attribute.Value.Id == "CALCULATED") attrCalculatedIndex = attribute.Index;
                    if (attribute.Value.Id == "UNIT_MULT") attrMultiplierIndex = attribute.Index;
                    if (attribute.Value.Id == "COLLECTION") attrCollectionIndex = attribute.Index;
                }

                // Get rates
                foreach (var dataset in result.Data.DataSets)
                {
                    foreach(var series in dataset.Series)
                    {
                        long[] currencyDimension = series.Key.Split(":").Select(long.Parse).ToArray();
                        long freqIndex = currencyDimension[dimFreqIndex];
                        long baseCurrencyIndex = currencyDimension[dimBaseCurrencyIndex];
                        long quoteCurrencyIndex = currencyDimension[dimQuoteCurrencyIndex];
                        long tenorIndex = currencyDimension[dimTenorIndex];

                        long[] currencyAttribute = series.Value.Attributes;
                        long decimalIndex = currencyAttribute[attrDecimalIndex];
                        long calculatedIndex = currencyAttribute[attrMultiplierIndex];
                        long multiplierIndex = currencyAttribute[attrMultiplierIndex];
                        long collectionIndex = currencyAttribute[attrCollectionIndex];

                        string multiplier = attributes.Series[attrMultiplierIndex].Values[multiplierIndex].Name ?? "Units"; // Multipler (Units, Hundreds)
                        string baseCurrency = dimensions.Series[dimBaseCurrencyIndex].Values[baseCurrencyIndex].Id ?? "";

                        if (series.Value.Observations.Count > 0)
                        {
                            string[] observations = series.Value.Observations.First().Value;
                            if (observations.Count() > 0)
                            {
                                string sRate = observations.First(); // Observations contains the rates
                                if (!string.IsNullOrEmpty(sRate) && !string.IsNullOrEmpty(baseCurrency))
                                {
                                    var currencyObj = allCurrencies.Where(x => x.Name == baseCurrency).First();
                                    if (currencyObj != null)
                                    {
                                        var list = await _currencyRepository.GetMultiple(x => x.CurrencyId == currencyObj.Id);
                                        var orderedList = list.OrderByDescending(x => x.ValidFrom).ToList();
                                        var activeCurrency = orderedList.FirstOrDefault(x => x.ValidFrom <= DateTime.Today);

                                        if (activeCurrency != null)
                                        {
                                            decimal dRate = Decimal.Parse(sRate, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture);
                                            if (multiplier == "Hundreds")
                                            {
                                                dRate = dRate / 100;
                                            }
                                            data.Add(new NorgesBankResponseModel()
                                            {
                                                CurrencyId = currencyObj.Id,
                                                CurrencyName = currencyObj.Name,
                                                ExchangeRate = dRate,
                                                ValidFrom = DateTime.Now,
                                                NorgesBankLastUpdatedDate = lastUpdatedDate
                                            });
                                        }
                                    }
                                }
                            }                            
                        }
                    }
                }
            }

            return data;
        }


        private async Task<string> MakeAPIRequest(string method, string url, object formData)
        {
            try
            {
                HttpClient httpClient = new HttpClient();
                httpClient.DefaultRequestHeaders.Add("Accept", "application/json");

                HttpResponseMessage response = new HttpResponseMessage();
                var uri = url;

                var jsonData = JsonConvert.SerializeObject(formData);
                StringContent content = new StringContent(jsonData, Encoding.UTF8, "application/json");

                switch (method)
                {
                    case "GET":
                        response = await httpClient.GetAsync(uri);
                        break;
                    case "POST":
                        response = await httpClient.PostAsync(uri, content);
                        break;
                    case "PUT":
                        response = await httpClient.PutAsync(uri, content);
                        break;
                    case "DELETE":
                        await httpClient.DeleteAsync(uri);
                        break;
                }
                var responseBody = await response.Content.ReadAsStringAsync();
                if (!response.IsSuccessStatusCode)
                {
                    return null;
                }

                return responseBody;
            }
            catch (WebException ex)
            {

                throw new Exception("Norges bank currency error: " + ex.ToString() + "  Error Message: " + ex.Message);
            }
        }
    }
}
