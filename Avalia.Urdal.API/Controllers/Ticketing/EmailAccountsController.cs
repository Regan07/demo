using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.API.Services.Ticketing.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers.Ticketing
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class EmailAccountsController : ControllerBase
    {
        private readonly IEmailAccountServices _emailAccountServices;

        private readonly IDBRepository<EmailAccount> _dBRepository;
        private readonly IAuthServices _authServices;
        public EmailAccountsController(IDBRepository<EmailAccount> dBRepository,
            IAuthServices authServices,
            IEmailAccountServices emailAccountServices)
        {
            _dBRepository = dBRepository;
            _authServices = authServices;
            _emailAccountServices = emailAccountServices;
        }

        [HttpGet]
        public async Task<IEnumerable<EmailAccount>> Get()
        {
            return await _dBRepository.GetAll();
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<EmailAccount>> GetById(int id)
        {
            var obj = await _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                return obj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet("get_email_suggesstion")]
        public async Task<ActionResult<List<EmailAccount>>> GetEmailSuggestion(string searchTerm,
            [FromServices] IEmailAccountServices emailAccountServices)
        {
            return await emailAccountServices.GetEmailSuggestion(searchTerm);
        }

        [HttpPost]
        public async Task<ActionResult<EmailAccount>> Post(EmailAccount emailObj)
        {
            if (emailObj != null && !string.IsNullOrEmpty(emailObj.EmailAddress))
            {
                emailObj.EmailAddress = emailObj.EmailAddress.ToLower();
                var existingEmail = _dBRepository.GetSingle(x => x.EmailAddress.ToLower().Equals(emailObj.EmailAddress));
                if (existingEmail == null) // Mail not exists in the list already we can store it
                {
                    return await _dBRepository.Add(emailObj);
                }
                else return null;
            }
            else return null;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<EmailAccount>> Put(int id, EmailAccount emailObj)
        {
            var obj = await _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                emailObj.Modified_At = System.DateTime.Now;
                var newObj = await _dBRepository.Update(emailObj);
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("bulk_save")]
        public async Task<ActionResult<List<EmailAccount>>> BulkSave(List<EmailAccount> mailAddresses)
        {
            return await _emailAccountServices.BulkSave(mailAddresses);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var obj = await _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                return await _dBRepository.Delete(obj);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public async Task<ActionResult<bool>> DeleteMultiple(MultipleIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                return await _dBRepository.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }
    }
}
