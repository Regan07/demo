using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Threading.Tasks;
using System;
using System.Text;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;

namespace Avalia.Urdal.API.Services
{
    public class ClickSendServices : IClickSendServices
    {
        private readonly IDBRepository<ClickSendOwnNumber> _clickSendOwnNumberRepository;
        private readonly IDBRepository<ClickSendConfiguration> _clickSendConfigRepository;

        public ClickSendServices(IDBRepository<ClickSendOwnNumber> clickSendOwnNumberRepository,
            IDBRepository<ClickSendConfiguration> clickSendConfigRepository)
        {
            _clickSendOwnNumberRepository = clickSendOwnNumberRepository;
            _clickSendConfigRepository = clickSendConfigRepository;
        }

        public async Task<ClickSendOwnNumber> GetEmployeeMobileToSendSMS(int empId)
        {
            var record = await _clickSendOwnNumberRepository.GetSingle(x => x.EmployeeId == empId && x.Status == "APPROVED" && x.ExpiresAt > DateTime.Now);
            return record;
        }

        public async Task<ApiClickSendResponse> RequestPhoneVerificationAsync(string displayName, string countryCode, User employee)
        {
            var config = await _clickSendConfigRepository.GetSingle(x => x.Id != 0);
            if (config == null) throw new Exception("No ClickSend Configuration found!");
            string empName = string.IsNullOrEmpty(displayName) ? employee.Name : displayName;
            string phoneNumber = $"{employee.Phone_Dialcode}{employee.Mobile}";
            string label = empName;
            string country = countryCode;
            int employeeId = employee.Id;

            var payload = new
            {
                phone_number = phoneNumber,
                label = label,
                country = country
            };

            var _http = apiConfigForClickSend(config.UserName, config.Password);
            HttpResponseMessage resp;
            string json;
            try
            {
                resp = await _http.PostAsync("own-numbers/verifications", new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json"));
                json = await resp.Content.ReadAsStringAsync();
                if (!resp.IsSuccessStatusCode)
                {
                    try
                    {
                        dynamic errorObj = JsonConvert.DeserializeObject(json);
                        string message = errorObj?.message ?? "ClickSend error";
                        string reason = errorObj?.details != null && errorObj.details.HasValues ? errorObj.details[0]?.reason?.ToString() : null;
                        throw new InvalidOperationException($"{message}{(reason != null ? ": " + reason : "")}");
                    }
                    catch
                    {
                        throw new InvalidOperationException("ClickSend error: " + resp.StatusCode);
                    }
                }
            }
            catch (HttpRequestException ex)
            {
                throw new InvalidOperationException("Error at ClickSend: " + ex.Message, ex);
            }

            var result = JsonConvert.DeserializeObject<ApiClickSendResponse>(json);

            var now = DateTime.Now;
            var record = await _clickSendOwnNumberRepository.GetSingle(x => x.EmployeeId == employeeId);

            if (record == null)
            {
                record = new ClickSendOwnNumber
                {
                    EmployeeId = employeeId,
                    PhoneNumber = phoneNumber,
                    ClickSendOwnNumberId = result.OwnNumberId,
                    VerificationId = result.VerificationId,
                    Status = result.Status,
                    CreatedAt = now,
                    UpdatedAt = now
                };
                await _clickSendOwnNumberRepository.Add(record);
            }
            else
            {
                record.ClickSendOwnNumberId = result.OwnNumberId;
                record.VerificationId = result.VerificationId;
                record.Status = result.Status;
                record.UpdatedAt = now;
                await _clickSendOwnNumberRepository.Update(record);
            }

            return result;
        }

        public async Task<ApiClickSendResponse> VerifyPhoneOtpAsync(string phoneNumber, string verificationId, string code)
        {
            var payload = new
            {
                phone_number = phoneNumber,
                code = code
            };

            var config = await _clickSendConfigRepository.GetSingle(x => x.Id != 0);
            if (config == null) throw new Exception("No ClickSend Configuration found!");
            var _http = apiConfigForClickSend(config.UserName, config.Password);
            var resp = await _http.PostAsync($"own-numbers/verifications/{verificationId}/verify", new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json"));

            resp.EnsureSuccessStatusCode();
            var json = await resp.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<ApiClickSendResponse>(json);

            if (result == null) throw new InvalidOperationException("Invalid response from ClickSend.");

            if (!string.Equals(result.Status, "APPROVED", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(result.Message ?? "Verification rejected by ClickSend.");
            }

            var now = DateTime.Now;
            var record = await _clickSendOwnNumberRepository.GetSingle(x => x.VerificationId == verificationId);
            if (record == null) throw new InvalidOperationException("No matching verification record found.");

            record.Status = result.Status;
            record.UpdatedAt = now;

            if (result.Status == "APPROVED")
            {
                record.ExpiresAt = now.AddMonths(12);
            }

            await _clickSendOwnNumberRepository.Update(record);
            return result;
        }

        public async Task<VerificationExpiryStatusResult> CheckVerificationExpiryStatus(int employeeId, int daysBeforeExpiry = 7)
        {
            var record = await _clickSendOwnNumberRepository.GetSingle(x => x.EmployeeId == employeeId);
            if (record == null || record.ExpiresAt == null)
            {
                return new VerificationExpiryStatusResult
                {
                    Code = VerificationStatusCodes.NotFound
                };
            }

            var now = DateTime.Now;
            var expiresAt = record.ExpiresAt.Value;

            if (expiresAt < now)
            {
                return new VerificationExpiryStatusResult
                {
                    Code = VerificationStatusCodes.Expired
                };
            }

            var daysToExpiry = (expiresAt - now).Days;
            if ((expiresAt - now).TotalDays <= daysBeforeExpiry)
            {
                return new VerificationExpiryStatusResult
                {
                    Code = VerificationStatusCodes.Approaching,
                    DaysToExpiry = daysToExpiry
                };
            }

            return new VerificationExpiryStatusResult
            {
                Code = VerificationStatusCodes.Valid
            };
        }

        private HttpClient apiConfigForClickSend(string userName, string apiKey)
        {
            HttpClient _http = new HttpClient
            {
                BaseAddress = new Uri("https://rest.clicksend.com/v3/")
            };
            var auth = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{userName}:{apiKey}"));
            _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", auth);
            _http.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            return _http;
        }
    }
}
