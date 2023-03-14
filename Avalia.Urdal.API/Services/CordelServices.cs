using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class CordelServices : ICordelServices
    {
        private readonly IDBRepository<CordelConfiguration> _cordelConfigRepository;
        private readonly IDBRepository<WorkType> _workTypesRepository;
        private readonly IDBRepository<Customer> _customerRepository;
        private readonly ILoggerManager _logger;

        public CordelServices(
            IDBRepository<CordelConfiguration> cordelConfigRepository,
            IDBRepository<WorkType> workTypesRepository,
            IDBRepository<Customer> customerRepository,
            ILoggerManager logger)
        {
            _cordelConfigRepository = cordelConfigRepository;
            _workTypesRepository = workTypesRepository;
            _customerRepository = customerRepository;
            _logger = logger;
        }

        public async Task<List<CordelWorkingHourCategory>> GetWorkingHourCategoriesList()
        {
            var result = new List<CordelWorkingHourCategory>();
            var response = await MakeAPIRequest("GET", "WorkingHourCategories", null);
            var workingHourCategoryList = JsonConvert.DeserializeObject<List<CordelWorkingHourCategory>>(response);
            
            if (workingHourCategoryList != null  && workingHourCategoryList.Count > 0)
            {
                result = workingHourCategoryList;
            }

            return result;
        }

        public async Task<bool> SyncAllWorkingHourCategories()
        {
            var workingHourCategoryList = await GetWorkingHourCategoriesList();
            var allWorkTypes = await _workTypesRepository.GetAll();

            foreach (var workingHourCategory in workingHourCategoryList)
            {
                var workType = allWorkTypes.FirstOrDefault(x => x.Cordel_Id == workingHourCategory.Id);
                if (workType == null) workType = new WorkType();
                workType = mapFromCordelWorkingHourCategory(workingHourCategory, workType);

                if (workType.Id > 0)
                {
                    workType = await _workTypesRepository.Update(workType);
                }
                else
                {
                    workType = await _workTypesRepository.Add(workType);
                }
            }
            return true;

        }

        private WorkType mapFromCordelWorkingHourCategory(CordelWorkingHourCategory cordelWorkingHourCategory, WorkType workType)
        {

            if (workType.Id == 0)
            {
                workType.Active = true;
            }

            workType.Cordel_Id = cordelWorkingHourCategory.Id;
            workType.Name = cordelWorkingHourCategory.Description;
            workType.Price = (float)cordelWorkingHourCategory.Price;
            workType.Sale_Price = (float)cordelWorkingHourCategory.Price;

            return workType;
        }



        private async Task<string> MakeAPIRequest(string method, string url, object formData)
        {
            try
            {
                var cordelConfig = await _cordelConfigRepository.GetSingle(x => x.Id > 0);
                if (cordelConfig == null)
                {
                    throw new Exception("Cordel configuration not found !");
                }


                if (!cordelConfig.BaseUrl.EndsWith("/")) cordelConfig.BaseUrl = cordelConfig.BaseUrl + "/";
                string baseUrl = $"{cordelConfig.BaseUrl}api/{cordelConfig.APIKey}/";

                HttpClient httpClient = new HttpClient();

                HttpResponseMessage response = new HttpResponseMessage();
                var uri = new Uri(baseUrl + url);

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
                return await response.Content.ReadAsStringAsync();
            }
            catch (WebException ex)
            {
                throw new Exception("UniMicro error: " + ex.ToString() + "  Error Message: " + ex.Message);
            }
        }
    
    }
}

