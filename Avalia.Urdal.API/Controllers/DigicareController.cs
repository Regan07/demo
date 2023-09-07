using Avalia.Urdal.API.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Formats.Asn1;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DigicareController : ControllerBase
    {
        private readonly string _authToken = "erqadfderdfgghhcxxdklsdjfklsdfsdfklsdajflkewiruiwerwrewkrjwelkrwekrjwejrkwlenkasdadasdoaeiwkrwefsdfkerwrkljzxcoeirewrwwrweroiwerwerkljfskldworweriwejfskjf====";



        [HttpPost]
        [Route("auth")]
        public  ActionResult<string> Auth(LoginModel model)
        {
            if(model.UserName == "avalia@avalia.no" && model.Password == "@valia9919!")
            {
                return _authToken;
            }
            return Unauthorized();
        }

        //[HttpGet]
        //[Route("get_receipts")]
    }
}
