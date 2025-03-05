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

namespace Avalia.Urdal.API.Services
{
    public class NorgesBankCurrencyServices : INorgesBankCurrencyServices
    {
        private readonly INorgesBankAPIConfiguration _configuration;
        private readonly IDBRepository<CurrencyList> _currencyListManipulations;

        public NorgesBankCurrencyServices(INorgesBankAPIConfiguration configuration,
            IDBRepository<CurrencyList> currencyListManipulations)
        {
            _configuration = configuration;
            _currencyListManipulations = currencyListManipulations;
        }

        public async Task<List<NorgesBankResponseModel>> ReadCurrencyRates()
        {
            var allCurrencies = await _currencyListManipulations.GetAll();

            List<NorgesBankResponseModel> data = new List<NorgesBankResponseModel>();

            string url = _configuration.Url;
            url = url.Replace("**currency_list**", String.Join("+", allCurrencies.Select(x => x.Name).ToArray()));

            var responseString = await MakeAPIRequest("GET", url, string.Empty);

            if (!string.IsNullOrEmpty(responseString))
            {
                NorgesBankJson result = JsonConvert.DeserializeObject<NorgesBankJson>(responseString);

                // Get currencies
                List<NorgesBankFluffyValue> currencies = new List<NorgesBankFluffyValue>();
                foreach(var series in result.Data.Structure.Dimensions.Series)
                {
                    if (series.Id == "BASE_CUR" && series.Values.Count() > 0)
                    {
                        foreach (var value in series.Values)
                        {
                            currencies.Add(value);
                        }
                    }
                }

                // Get rates
                foreach (var dataset in result.Data.DataSets)
                {
                    var index = 0;
                    foreach(var series in dataset.Series)
                    {
                        if (series.Value.Observations.Count > 0)
                        {
                            string[] observations = series.Value.Observations.First().Value;
                            if (observations.Count() > 0)
                            {
                                string currencyName = currencies[index].Id ?? string.Empty;
                                string sRate = observations.First();
                                if (!string.IsNullOrEmpty(sRate) && !string.IsNullOrEmpty(currencyName))
                                {
                                    var currencyObj = allCurrencies.Where(x => x.Name == currencyName).First();
                                    if (currencyObj != null)
                                    {
                                        decimal dRate = Decimal.Parse(sRate, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture);
                                        data.Add(new NorgesBankResponseModel()
                                        {
                                            CurrencyId = currencyObj.Id,
                                            CurrencyName = currencyObj.Name,
                                            ExchangeRate = dRate,
                                            ValidFrom = DateTime.Now
                                        });
                                    }
                                }
                            }                            
                        }
                        index++;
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
