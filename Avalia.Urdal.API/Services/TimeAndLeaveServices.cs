using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class TimeAndLeaveServices : ITimeAndLeaveServices
    {

        private readonly IDBRepository<User> _usersRepository;

        private TimeAndLeaveServices(IDBRepository<User> usersRepository)
        {
            _usersRepository = usersRepository;
        }

        public async Task NotifyOnLeaveApply(Hour hourObj)
        {
            var hrEmail = await getHrResponsibleEmail(hourObj);
        }

        private async Task<string> getHrResponsibleEmail(Hour hourObj)
        {
            string hrEmail = string.Empty;
            var userObj = await _usersRepository.GetById(hourObj.User_Id ?? 0);
            if (userObj != null && userObj.HR_ResponsibleId != null && userObj.HR_ResponsibleId != 0)
            {
                var hrUserObj = await _usersRepository.GetById((int)userObj.HR_ResponsibleId);
                if (hrUserObj != null && !string.IsNullOrEmpty(hrUserObj.Email))
                {
                    hrEmail = hrUserObj.Email;
                }
            }
            return hrEmail;
        }
    }
}
