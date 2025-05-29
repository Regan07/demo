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
            var record = await _clickSendOwnNumberRepository.GetSingle(x => x.EmployeeId == empId && x.Status == "Approved");
            return record;
        }

        public async Task<ApiClickSendResponse> RequestPhoneVerificationAsync(User employee)
        {
            var config = await _clickSendConfigRepository.GetSingle(x => x.Id != 0);
            if (config == null) throw new Exception("No ClickSend Configuration found!");

            string phoneNumber = employee.Mobile;
            string label = employee.Name;
            string country = "NO";
            int employeeId = employee.Id;

            var payload = new
            {
                phone_number = phoneNumber,
                label = label,
                country = country
            };

            var _http = apiConfigForClickSend(config.UserName, config.Password);
            var resp = await _http.PostAsync("own-numbers/verifications", new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json"));
            resp.EnsureSuccessStatusCode();

            var json = await resp.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<ApiClickSendResponse>(json);

            var now = DateTime.Now;
            var record = await _clickSendOwnNumberRepository.GetSingle(x =>x.EmployeeId == employeeId && x.PhoneNumber == phoneNumber);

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

        public async Task<ApiClickSendResponse> VerifyPhoneOtpAsync(string verificationId, string phoneNumber, string code)
        {
            var payload = new
            {
                phone_number = phoneNumber,
                code = code
            };


            var config = await _clickSendConfigRepository.GetSingle(x => x.Id != 0);
            if (config == null) throw new Exception("No ClickSend Configuration found!");
            var _http = apiConfigForClickSend(config.UserName, config.Password);
            var resp = await _http.PostAsync(
                $"own-numbers/verifications/{verificationId}/verify",
                new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json")
            );

            resp.EnsureSuccessStatusCode();
            var json = await resp.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<ApiClickSendResponse>(json);

            // — Fetch and update your DB record —
            var now = DateTime.UtcNow;
            var record = await _clickSendOwnNumberRepository.GetSingle(x => x.VerificationId == verificationId);
            if (record == null)
                throw new InvalidOperationException("No matching verification record found.");

            record.Status = result.Status;
            record.UpdatedAt = now;

            if (result.Status == "APPROVED")
            {
                record.ExpiresAt = now.AddMonths(12);
            }

            await _clickSendOwnNumberRepository.Update(record);
            return result;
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
