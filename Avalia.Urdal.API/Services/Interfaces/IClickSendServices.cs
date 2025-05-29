using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IClickSendServices
    {
        Task<ClickSendOwnNumber> GetEmployeeMobileToSendSMS(int empId);
        Task<ApiClickSendResponse> RequestPhoneVerificationAsync(User employee);
        Task<ApiClickSendResponse> VerifyPhoneOtpAsync(string verificationId, string phoneNumber, string code);
    }
}
