using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Models;
using Azure.Core;
using Humanizer;
using Microsoft.Graph;
using Microsoft.SharePoint.Client.RecordsRepository;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Spire.Doc;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class ReginnServices : IReginnServices
    {
        private readonly IReginnAPIConfiguration _configuration;
        private string _accessToken;
        private string _sessionId;
        private List<int> _mreg;

        public ReginnServices(IReginnAPIConfiguration configuration)
        {
            _configuration = configuration;
            _accessToken = null;
            _sessionId = null;
            _mreg = null;
        }

        public async Task<List<ReginnManufacturer_Manufacturer_Result>> GetManufacturers()
        {
            var records = new List<ReginnManufacturer_Manufacturer_Result>();
            string url = $"mreg/manufacturers/list";
            var response = await MakeAPIRequest("POST", $"{url}", null);

            if (response.IsSuccess)
            {
                var data = new ReginnManufacturer_Response();
                data = JsonConvert.DeserializeObject<ReginnManufacturer_Response>(response.Data);

                if (data != null && data.Result != null && data.Result.Result_Data != null)
                {
                    records = data.Result.Result_Data.Manufacturers_Results;
                }
                return records;
            } else
            {
                throw new Exception(response.Data);
            }
        }

        public async Task<List<ReginnCategoryGroup_Category_Group_Result>> GetCategoryGroups()
        {
            var records = new List<ReginnCategoryGroup_Category_Group_Result>();
            string url = $"mreg/categorygroups/list";
            var response = await MakeAPIRequest("POST", $"{url}", null);

            if (response.IsSuccess)
            {
                var data = new ReginnCategoryGroup_Response();
                data = JsonConvert.DeserializeObject<ReginnCategoryGroup_Response>(response.Data);

                if (data != null && data.Result != null && data.Result.Result_Data != null)
                {
                    records = data.Result.Result_Data.Category_Group_Results;
                }
                return records;
            }
            else
            {
                throw new Exception(response.Data);
            }
        }

        public async Task<List<ReginnCategory_Categories_Result>> GetCategories(List<int> categoryGroupIds)
        {
            var records = new List<ReginnCategory_Categories_Result>();
            if (categoryGroupIds == null || categoryGroupIds.Count == 0) return records;

            object formData = new
            {
                categoryGroupIds = categoryGroupIds
            };

            string url = $"mreg/categories/list";
            var response = await MakeAPIRequest("POST", $"{url}", formData);

            if (response.IsSuccess)
            {
                var data = new ReginnCategory_Response();
                data = JsonConvert.DeserializeObject<ReginnCategory_Response>(response.Data);

                if (data != null && data.Result != null && data.Result.Result_Data != null)
                {
                    records = data.Result.Result_Data.Categories_Results;
                }
                return records;
            }
            else
            {
                throw new Exception(response.Data);
            }
        }

        public async Task<List<ReginnModel_Model_Result>> GetModels(List<int> categoryIds)
        {
            var records = new List<ReginnModel_Model_Result>();
            if (categoryIds == null || categoryIds.Count == 0) return records;

            object formData = new
            {
                categoryIds = categoryIds
            };

            string url = $"mreg/models/list";
            var response = await MakeAPIRequest("POST", $"{url}", formData);

            if (response.IsSuccess)
            {
                var data = new ReginnModel_Response();
                data = JsonConvert.DeserializeObject<ReginnModel_Response>(response.Data);

                if (data != null && data.Result != null && data.Result.Result_Data != null)
                {
                    records = data.Result.Result_Data.Model_Results;
                }
                return records;
            }
            else
            {
                throw new Exception(response.Data);
            }
        }

        public async Task<List<ReginnOwnership_Ownership_Result>> GetOwnerships(
            int? machineId = null,
            string srRegistrationTag = null,
            string serialNumber = null
        )
        {
            var records = new List<ReginnOwnership_Ownership_Result>();

            // Build the formData dynamically based on which parameter is provided
            var formData = new Dictionary<string, object>();
            if (machineId.HasValue)
                formData["machineId"] = machineId.Value;
            if (!string.IsNullOrWhiteSpace(srRegistrationTag))
                formData["srRegistrationTag"] = srRegistrationTag;
            if (!string.IsNullOrWhiteSpace(serialNumber))
                formData["serialNumber"] = serialNumber;

            if (formData.Count == 0)
                throw new ArgumentException("At least one of machineId, srRegistrationTag, or serialNumber must be provided.");

            string url = $"mreg/ownership/list";
            var response = await MakeAPIRequest("POST", $"{url}", formData);

            if (response.IsSuccess)
            {
                var data = JsonConvert.DeserializeObject<ReginnOwnership_Response>(response.Data);

                if (data != null && data.Result != null && data.Result.Result_Data != null)
                {
                    records = data.Result.Result_Data.Machine_Ownership_Results;
                }
                return records;
            }
            else
            {
                throw new Exception(response.Data);
            }
        }

        public async Task<ReginnMachine_Machine_Result> UpdateOwnership(ReginnMachineCreate_MachineData machineData)
        {
            object formData = new
            {
                machineData = machineData
            };
            string url = $"mreg/machines/create";
            var response = await MakeAPIRequest("POST", $"{url}", formData);

            if (response.IsSuccess)
            {
                var data = new ReginnMachine_Machine_Result();
                data = JsonConvert.DeserializeObject<ReginnMachine_Machine_Result>(response.Data);

                return data;
            }
            else
            {
                throw new Exception(response.Data);
            }
        }
        public async Task<List<ReginnMachine_Machine_Result>> GetMachines()
        {
            var records = new List<ReginnMachine_Machine_Result>();
            string url = $"mreg/machines/list";
            var response = await MakeAPIRequest("POST", $"{url}", null);

            if (response.IsSuccess)
            {
                var data = new ReginnMachine_Response();
                data = JsonConvert.DeserializeObject<ReginnMachine_Response>(response.Data);

                if (data != null && data.Result != null && data.Result.Result_Data != null)
                {
                    records = data.Result.Result_Data.Machine_Results;
                }
                return records;
            }
            else
            {
                throw new Exception(response.Data);
            }
        }

        public async Task<ReginnMachine_Machine_Result> GetMachine(int id)
        {
            object formData = new
            {
                machineId = id
            };
            string url = $"mreg/machines/get";
            var response = await MakeAPIRequest("POST", $"{url}", formData);

            if (response.IsSuccess)
            {
                var data = new ReginnMachine_Response();
                data = JsonConvert.DeserializeObject<ReginnMachine_Response>(response.Data);

                if (data != null && data.Result != null && data.Result.Result_Data != null)
                {
                    var records = data.Result.Result_Data.Machine_Results;
                    if (records.Any() && records.Count > 0) return records.First();
                }
                return null;
            }
            else
            {
                throw new Exception(response.Data);
            }
        }

        public async Task<ReginnMachine_Machine_Result> FindMachine(string registrationTag, string serialNumber)
        {
            ReginnMachineFindModel model = new ReginnMachineFindModel();
            model.srRegistrationTag = registrationTag;
            model.serialNumber = serialNumber;

            string url = $"mreg/machines/get";
            var response = await MakeAPIRequest("POST", $"{url}", model);

            if (response.IsSuccess)
            {
                var data = new ReginnMachine_Response();
                data = JsonConvert.DeserializeObject<ReginnMachine_Response>(response.Data);

                if (data != null && data.Result != null && data.Result.Result_Data != null)
                {
                    var records = data.Result.Result_Data.Machine_Results;
                    if (records.Any() && records.Count > 0) return records.First();
                }
                return null;
            }
            else
            {
                // throw new Exception(response.Data);
                return null;
            }
        }

        public async Task<ReginnMachine_Machine_Result> CreateMachine(ReginnMachineCreate_MachineData machineData)
        {
            object formData = new
            {
                machineData = machineData
            };
            string url = $"mreg/machines/create";
            var response = await MakeAPIRequest("POST", $"{url}", formData);

            if (response.IsSuccess)
            {
                var data = new ReginnMachine_Response();
                data = JsonConvert.DeserializeObject<ReginnMachine_Response>(response.Data);

                if (data != null && data.Result != null && data.Result.Result_Data != null)
                {
                    var records = data.Result.Result_Data.Machine_Results;
                    if (records.Any() && records.Count > 0) return records.First();
                }

                return null;
            }
            else
            {
                throw new Exception(response.Data);
            }
        }

        public async Task<ReginnMachine_Machine_Result> UpdateMachine(int machineId, ReginnMachineCreate_MachineData machineData)
        {
            object formData = new
            {
                machineId = machineId,
                machineData = machineData
            };
            string url = $"mreg/machines/update";
            var response = await MakeAPIRequest("POST", $"{url}", formData);

            if (response.IsSuccess)
            {
                var data = new ReginnMachine_Response();
                data = JsonConvert.DeserializeObject<ReginnMachine_Response>(response.Data);

                if (data != null && data.Result != null && data.Result.Result_Data != null)
                {
                    var records = data.Result.Result_Data.Machine_Results;
                    if (records.Any() && records.Count > 0) return records.First();
                }

                return null;
            }
            else
            {
                throw new Exception(response.Data);
            }
        }

        public async Task<ReginnOwnership_Ownership_Result> UpdateOwnership(ReginnOwnershipUpdate_MachineData machineData)
        {
            string url = $"mreg/ownership/update";
            var response = await MakeAPIRequest("POST", $"{url}", machineData);

            if (response.IsSuccess)
            {
                var data = new ReginnOwnership_Ownership_Result();
                data = JsonConvert.DeserializeObject<ReginnOwnership_Ownership_Result>(response.Data);

                return data;
            }
            else
            {
                throw new Exception(response.Data);
            }
        }

        public async Task<List<ReginnInspection_Inspection_Result>> GetInspections(int machineId)
        {
            object formData = new
            {
                machineId = machineId
            };
            var records = new List<ReginnInspection_Inspection_Result>();
            string url = $"mreg/inspections/list";
            var response = await MakeAPIRequest("POST", $"{url}", formData);

            if (response.IsSuccess)
            {
                var data = new ReginnInspection_Response();
                data = JsonConvert.DeserializeObject<ReginnInspection_Response>(response.Data);

                if (data != null && data.result != null && data.result.result_data != null)
                {
                    records = data.result.result_data.inspection_result;
                }
                return records;
            }
            else
            {
                throw new Exception(response.Data);
            }
        }

        public async Task<ReginnInspection_Inspection_Result> GetInspection(string uuid)
        {
            object formData = new
            {
                inspectionUuid = uuid
            };
            string url = $"mreg/inspections/get";
            var response = await MakeAPIRequest("POST", $"{url}", formData);

            if (response.IsSuccess)
            {
                var data = new ReginnInspection_Response();
                data = JsonConvert.DeserializeObject<ReginnInspection_Response>(response.Data);

                if (data != null && data.result != null && data.result.result_data != null)
                {
                    var records = data.result.result_data.inspection_result;
                    if (records.Any() && records.Count > 0) return records.First();
                }
                return null;
            }
            else
            {
                throw new Exception(response.Data);
            }
        }

        public async Task<ReginnInspection_Inspection_Result> CreateInspection(ReginnInspection_Create_Data inspectionData)
        {
            object formData = new
            {
                inspectionData = inspectionData
            };
            string url = $"mreg/inspections/create";
            var response = await MakeAPIRequest("POST", $"{url}", formData);

            if (response.IsSuccess)
            {
                var data = new ReginnInspection_Response();
                data = JsonConvert.DeserializeObject<ReginnInspection_Response>(response.Data);

                if (data != null && data.result != null && data.result.result_data != null)
                {
                    var records = data.result.result_data.inspection_result;
                    if (records.Any() && records.Count > 0) return records.First();
                }

                return null;
            }
            else
            {
                throw new Exception(response.Data);
            }
        }

        public async Task<ReginnInspection_Inspection_Result> UpdateInspection(int inspectionUuid, ReginnInspection_Update_Data inspectionData)
        {
            object formData = new
            {
                inspectionUuid = inspectionUuid,
                inspectionData = inspectionData
            };
            string url = $"mreg/inspections/update";
            var response = await MakeAPIRequest("POST", $"{url}", formData);

            if (response.IsSuccess)
            {
                var data = new ReginnInspection_Response();
                data = JsonConvert.DeserializeObject<ReginnInspection_Response>(response.Data);

                if (data != null && data.result != null && data.result.result_data != null)
                {
                    var records = data.result.result_data.inspection_result;
                    if (records.Any() && records.Count > 0) return records.First();
                }

                return null;
            }
            else
            {
                throw new Exception(response.Data);
            }
        }

        private async Task<ReginnAuthVariableResponse> GetBearerToken()
        {
            var config = _configuration;
            if (string.IsNullOrEmpty(config.ApiKey) || string.IsNullOrEmpty(config.ApiSecret))
            {
                throw new Exception("Reginn key/secret is missing...");
            }

            string url = config.BaseUrl + "auth/session/get";
            string epoch = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();
            string key = ComputeSha512Hash(config.ApiKey + config.ApiSecret + epoch);

            var body = new
            {
                apiSecret = config.ApiSecret,
                epoch = epoch,
                key = key
            };

            var jsonBody = JsonConvert.SerializeObject(body);
            using var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

            HttpClient httpClient = new HttpClient();
            HttpResponseMessage response = await httpClient.PostAsync(url, content);

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadAsStringAsync();
                ReginnAuthRoot resultObj = JsonConvert.DeserializeObject<ReginnAuthRoot>(result);

                if (!string.IsNullOrEmpty(resultObj.Result.Result_Data.Access_Token))
                {
                    _accessToken = resultObj.Result.Result_Data.Access_Token;
                    _sessionId = resultObj.Session_Id;
                    _mreg = resultObj.Result.Result_Data.User_Data.Permission_Data.System_Contexts.Mreg;

                    var data = new ReginnAuthVariableResponse();
                    data.Access_Token = _accessToken;  
                    data.Session_Id = _sessionId;
                    data.Mreg = _mreg;
                    return data;
                }

                return null;
            }
            else
            {
                throw new Exception($"Reginn error: {response.StatusCode} : {await response.Content.ReadAsStringAsync()}");
            }
        }

        private async Task<ReginnResponse> MakeAPIRequest(string method, string url, object formData, bool addContext = false)
        {
            try
            {
                var config = _configuration;

                if (string.IsNullOrEmpty(config.ApiKey) || string.IsNullOrEmpty(config.ApiSecret))
                {
                    throw new Exception("Reginn key/secret is missing...");
                }

                ReginnAuthVariableResponse tokens = await GetBearerToken();
                if (tokens == null)
                {
                    throw new Exception("Reginn sessionid/accesstoken is missing...");
                }

                var uri = new Uri(config.BaseUrl + url);
                string epoch = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();
                string key = ComputeSha512Hash(tokens.Access_Token + tokens.Session_Id + epoch);

                var body = new {
                    epoch = epoch,
                    key = key,
                    sessionId = tokens.Session_Id,
                    contexts = tokens.Mreg.ToArray()
                };
                Dictionary<string, object> merged = MergeObjects(formData, body);

                HttpClient httpClient = new HttpClient();
                HttpResponseMessage response = new HttpResponseMessage();

                var jsonData = JsonConvert.SerializeObject(merged);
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
                var responseObj = new ReginnResponse();
                responseObj.StatusCode = response.StatusCode;
                responseObj.IsSuccess = response.IsSuccessStatusCode;

                if (response.IsSuccessStatusCode)
                {
                    responseObj.Data = responseBody;
                } else
                {
                    responseObj.Data = GetErrorMessage(responseBody);
                }

                return responseObj;
            }
            catch (WebException ex)
            {

                throw new Exception("Reginn error: " + ex.ToString() + "  Error Message: " + ex.Message);
            }
        }

        private static dynamic MergeObjects(object obj1, object obj2)
        {
            var data = new Dictionary<string, object>();

            if (obj1 != null)
            {
                var dict1 = obj1.GetType()
                            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                            .ToDictionary(prop => prop.Name, prop => prop.GetValue(obj1));

                foreach (var kvp in dict1)
                {
                    data.Add(kvp.Key, kvp.Value);
                }
            }
            
            if (obj2 != null)
            {
                var dict2 = obj2.GetType()
                            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                            .ToDictionary(prop => prop.Name, prop => prop.GetValue(obj2));
                foreach (var kvp in dict2)
                {
                    data.Add(kvp.Key, kvp.Value);
                }
            }
            

            return data;
        }

        private static string ComputeSha512Hash(string rawData)
        {
            // Create a SHA512 instance
            using (SHA512 sha512Hash = SHA512.Create())
            {
                // Convert the input string to a byte array and compute the hash
                byte[] bytes = sha512Hash.ComputeHash(Encoding.UTF8.GetBytes(rawData));

                // Convert the byte array to a hexadecimal string
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }

        private static string GetErrorMessage(string json)
        {
            try
            {
                using var document = JsonDocument.Parse(json);
                var root = document.RootElement;

                if (root.TryGetProperty("result", out JsonElement result) &&
                    result.TryGetProperty("result_state", out JsonElement state) &&
                    state.GetString() == "FAILED" &&
                    result.TryGetProperty("error_message", out JsonElement errorMessage))
                {
                    return errorMessage.GetString();
                }

                return "No error message found or result state is not FAILED.";
            }
            catch (Newtonsoft.Json.JsonException ex)
            {
                return $"Invalid JSON format: {ex.Message}";
            }
        }
    }
}
