using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IClickSendServices
    {
        Task<ClickSendOwnNumber> GetEmployeeMobileToSendSMS(int empId);
        Task<ApiClickSendResponse> RequestPhoneVerificationAsync(string displayName, User employee);
        Task<ApiClickSendResponse> VerifyPhoneOtpAsync(string verificationId, string phoneNumber, string code);
        Task<VerificationExpiryStatusResult> CheckVerificationExpiryStatus(int employeeId, int daysBeforeExpiry = 7);
    }
}
