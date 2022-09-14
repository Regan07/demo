using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IDBRepository<User> _commonManipulations;
        private readonly IAuthServices _authServices;
        private readonly ISmtpConfiguration _smtpConfiguration;
        private readonly IHostingEnvironment _hostingEnvironment;
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;
        private readonly ISharePointFolderServices _sharePointFolderServices;
        private readonly IDBRepository<Permission> _permissionsRepository;

        private readonly List<string> TimerOthersPermissions = new List<string>
        {
            "timer_full_access",
            "timer_view_hours_others",
            "timer_approve_hours_others",
            "timer_deliver_hours_others",
            "timer_log_hours_others"
        };

        public UsersController(IDBRepository<User> commonManipulations,
            IAuthServices authServices,
            ISmtpConfiguration smtpConfiguration,
            IHostingEnvironment hostingEnvironment,
            IConfiguration configuration,
            IMapper mapper,
            ISharePointFolderServices sharePointFolderServices,
            IDBRepository<Permission> permissionsRepository
            )
        {
            _commonManipulations = commonManipulations;
            _authServices = authServices;
            _smtpConfiguration = smtpConfiguration;
            _hostingEnvironment = hostingEnvironment;
            _configuration = configuration;
            _mapper = mapper;
            _sharePointFolderServices = sharePointFolderServices;
            _permissionsRepository = permissionsRepository;
        }

        [Authorize]
        [HttpGet]
        public ActionResult<List<User>> Get()
        {
            return _commonManipulations.GetAll().OrderBy(x => x.Name).ToList();
        }

        [Authorize]
        [HttpGet]
        [Route("get_order_employees/{order_id}")]
        public ActionResult<List<User>> GetOrderEmployees(
            [FromServices] IDBRepository<Order> ordersRepository,
            [FromServices] IDBRepository<Hour> hoursRepository,
            int order_id)
        {
            var orderObj = ordersRepository.GetSingle(x => x.Id == order_id);
            
            List<int> orderUsers = new List<int>();
            /* Check if user not having permission for other users */
            /*-Check for the timer module permission for others-*/
            var user = _commonManipulations.GetById(_authServices.GetUserId());
            List<string> permissions = new List<string>();
            if (user != null)
            {
                var permissionRecords = _permissionsRepository.GetMultiple(x => x.RoleId == user.Role_Id);
                if (permissionRecords != null && permissionRecords.Count() > 0)
                {
                    permissions = permissionRecords.Select(x => x.Action).ToList();
                }
            }
            bool hasPermissionForOthers = permissions.Select(x => x)
                      .Intersect(TimerOthersPermissions)
                      .Any();
            /*--*/
            if (!_authServices.IsAdmin() && orderObj != null && orderObj.ProjectLead_Id != _authServices.GetUserId() && !hasPermissionForOthers)
            {
                orderUsers.Add(_authServices.GetUserId());
            }
            else
            {
                if (orderObj != null)
                {
                    if (orderObj.ProjectLead_Id != null)
                    {
                        orderUsers.Add((int)orderObj.ProjectLead_Id);
                    }
                    if (orderObj.Responsible_Id != null)
                    {
                        orderUsers.Add((int)orderObj.Responsible_Id);
                    }
                    if (!string.IsNullOrEmpty(orderObj.Participant))
                    {
                        var participants = JsonConvert.DeserializeObject<List<int>>(orderObj.Participant);
                        if (participants != null && participants.Count > 0)
                        {
                            orderUsers.AddRange(participants);
                        }

                    }
                }
                var hours = hoursRepository.GetMultiple(x => x.Order_Id == order_id && x.User_Id != null);
                if (hours != null && hours.Count > 0)
                {
                    var userids = hours.Select(x => (int)x.User_Id).ToList();
                    orderUsers.AddRange(userids);
                }
                orderUsers = orderUsers.Distinct().ToList();
            }
            return _commonManipulations.GetMultiple(x => orderUsers.Contains(x.Id));
        }

        [Authorize]
        [HttpPost]
        [Route("get_employees")]
        public ActionResult<List<EmployeeViewModel>> GetEmployees(
            [FromServices]IDBRepository<Order> ordersRepository,
            EmployeeViewFilter filter)
        {
            List<EmployeeViewModel> viewModels = new List<EmployeeViewModel>();
            var employees = _commonManipulations.GetMultiple(x =>x.Is_Employee != null && (bool)x.Is_Employee).OrderBy(x => x.Name).ToList();
            var allOrders = ordersRepository.GetAll();
            if (filter != null)
            {
                if (!string.IsNullOrEmpty(filter.Search))
                {
                    string search = filter.Search.ToLower();
                    employees = employees.Where(x =>
                                                    x.Name.ToLower().Contains(search)
                                                    || x.UserName.ToLower().Contains(search)
                                                ).ToList();
                }
                if(filter.status == 1)//active
                {
                    employees = employees.Where(x => x.Is_Active != null && (bool)x.Is_Active).ToList();
                }
                else if (filter.status == 2)//inactive
                {
                    employees = employees.Where(x => x.Is_Active == null || !(bool)x.Is_Active).ToList();
                }

                if(filter.Period == 1)//Current
                {
                    allOrders = allOrders.Where(x => x.StartDate <= DateTime.Now.Date && x.EndDate >= DateTime.Now.Date).ToList();
                }
                else if (filter.Period == 3)//This year
                {
                    allOrders = allOrders.Where(x => x.StartDate >= new DateTime(DateTime.Now.Year, 1, 1) && x.EndDate <= new DateTime(DateTime.Now.Year, 12, 31)).ToList();
                }
                else if (filter.Period == 4)//Last year
                {
                    allOrders = allOrders.Where(x => x.StartDate >= new DateTime(DateTime.Now.Year-1, 1, 1) && x.EndDate <= new DateTime(DateTime.Now.Year-1, 12, 31)).ToList();
                }

                if(filter.Start != null)
                {
                    allOrders = allOrders.Where(x => x.StartDate >= filter.Start.Value.Date).ToList();
                }

                if (filter.End != null)
                {
                    allOrders = allOrders.Where(x => x.EndDate <= filter.End.Value.Date).ToList();
                }
            }
            foreach (var employee in employees)
            {
                EmployeeViewModel employeeView = _mapper.Map<EmployeeViewModel>(employee);

                var employeeOrders = allOrders.Where(x => x.ProjectLead_Id == employee.Id || x.Responsible_Id == employee.Id || 
                    (!string.IsNullOrEmpty(x.Participant) && (JsonConvert.DeserializeObject<List<int>>(x.Participant) != null && JsonConvert.DeserializeObject<List<int>>(x.Participant).Contains(employee.Id)) ) );
                
                employeeView.Ongoing_Orders = employeeOrders.Where(x => x.Status == Constants.CUSTOMER_ORDER_STATE_ONGOING).Count();
                employeeView.Completed_Orders = employeeOrders.Where(x => x.Status == Constants.CUSTOMER_ORDER_STATE_COMPLETED).Count();
                employeeView.Invoiced_Orders = employeeOrders.Where(x => x.Status == Constants.CUSTOMER_ORDER_STATE_INVOICED).Count();
                employeeView.To_Be_Assigned_Orders = employeeOrders.Where(x => x.Status == Constants.CUSTOMER_ORDER_STATE_TO_BE_ASSIGNED).Count();

                viewModels.Add(employeeView);
            }

            return viewModels;
        }

        /* [Authorize]
         [HttpGet]
         [Route("get_by_department/{id}")]
         public ActionResult<List<User>> GetByDepartment(int id)//department Id
         {
             if(id == 0)
             {
                 return _commonManipulations.GetAll().OrderBy(x => x.FirstName).ToList();
             }
             else
             {
                 return _commonManipulations.GetMultiple(x => x.DepartmentId == id).OrderBy(x => x.FirstName).ToList();
             }

         }
         */
        [Authorize]
        [HttpGet("{id}")]
        public ActionResult<User> Get(int id)
        {
            var obj = _commonManipulations.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                //Create folder if not created 
                obj = SyncEmployeeFolder(obj);
                return obj;
            }
            else
            {
                return NotFound();
            }
        }

        [Authorize]
        [HttpGet]
        [Route("get_current_user")]
        public ActionResult<User> GetCurrentUser()
        {
            var id = _authServices.GetUserId();
            var obj = _commonManipulations.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                return obj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet]
        [Route("get_user_by_email")]
        public ActionResult<User> GetUserByEmail(string authCode, string email)
        {
            if(authCode == "avalia-secret-key-**&&##%%")
            {
                var obj = _commonManipulations.GetSingle(x => x.Email == email);
                if (obj != null)
                {
                    return obj;
                }
                else
                {
                    return NotFound();
                }
            }
            else
            {
                return Unauthorized();
            }
        }

        [HttpGet]
        [Route("get_by_otp")]
        public ActionResult<User> GetByOTP(string otp)
        {
            var obj = _commonManipulations.GetSingle(x => x.Password != null && x.Password.Equals(otp));
            if (obj != null)
            {
                return obj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("reset_password")]
        public ActionResult<bool> ResetPassword(ResetPassword resetPassword)
        {
            var obj = _commonManipulations.GetSingle(x => x.Password != null && x.Password.Equals(resetPassword.Token) && x.UserName != null && x.UserName.Equals(resetPassword.Username));
            if (obj != null)
            {
                obj.Password = EncryptDecryptHelper.Encrypt(resetPassword.Password);
                _commonManipulations.Update(obj, new Dictionary<string, object>());
                return true;
            }
            else
            {
                return NotFound();
            }
        }

        [Authorize]
        [HttpPost]
        [Route("send_reset_password_link/{id}")]
        public ActionResult<bool> SendResetPasswordLink(int id)//user id
        {
            var userObj = _commonManipulations.GetSingle(x => x.Id == id);
            if(userObj != null)
            {
                var otp = CommonHelper.GenerateCode();
                userObj.Password = otp;

                _commonManipulations.Update(userObj, new Dictionary<string, object>());

                SendPasswordSetLink(userObj,  _configuration["PasswordSetLink"]);
                return true;
            }
            else
            {
                return NotFound();
            }
        }
        
        [HttpPost]
        [Route("forgot_password")]
        public ActionResult<bool> ForgotPassword(string email, bool fromPwa)//user id
        {
            var userObj = _commonManipulations.GetSingle(x => x.Email != null && x.Email.Equals(email));
            if (userObj != null)
            {
                var otp = CommonHelper.GenerateCode();
                userObj.Password = otp;

                _commonManipulations.Update(userObj, new Dictionary<string, object>());
                string link = _configuration["PasswordSetLink"];
                if (fromPwa)
                {
                    link = _configuration["PWA_PasswordSetLink"];
                }
                SendPasswordSetLink(userObj, link);
                return true;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("query")]
        public ActionResult<dynamic> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<User> pDOData, PDOQuery query)//, Query query
        {
            var result = pDOData.Run(tenantProvider.GetDBName(), query);
            return result;
        }

        [Authorize]
        [HttpPost]
        public ActionResult<User> Post(User obj)
        {
            var anyExistingUser = _commonManipulations.GetSingle(x => x.UserName != null && x.UserName.Equals(obj.UserName));
            if(anyExistingUser != null)
            {
                obj.Id = anyExistingUser.Id;

                obj = SyncEmployeeFolder(obj);
                return _commonManipulations.Update(obj);
            }
            else
            {
                var otp = CommonHelper.GenerateCode();
                obj.Password = otp;

                var userObj = _commonManipulations.Add(obj);

                userObj = SyncEmployeeFolder(userObj);
                //SendPasswordSetLink(userObj, _configuration["PWA_PasswordSetLink"]);
                return userObj;
            }

        }

        private User SyncEmployeeFolder(User userObj)
        {
            if (string.IsNullOrEmpty(userObj.SharePoint_Id))
            {
                userObj = _sharePointFolderServices.SyncEmployeeFolder(userObj);
                _commonManipulations.Update(userObj);
            }

            return userObj;
        }

        [Authorize]
        [HttpPut("{id}")]
        public ActionResult<User> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = _commonManipulations.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                 _commonManipulations.Update(obj, parameters);

                //Create folder if not created 
                obj = SyncEmployeeFolder(obj);
                return obj;
            }
            else
            {
                return NotFound();
            }
        }

        [Authorize]
        [HttpDelete("{id}")]
        public ActionResult<bool> Delete(int id)
        {
            var obj = _commonManipulations.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                return _commonManipulations.Delete(obj);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public ActionResult<bool> DeleteMultiple(MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                return _commonManipulations.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }


        private void SendPasswordSetLink(User user, string passwordSettingLink)
        {
            if (!string.IsNullOrEmpty(user.Email) && !string.IsNullOrEmpty(user.UserName))
            {
                string webRootPath = _hostingEnvironment.WebRootPath;
                string templateFile = webRootPath + "/MailTemplates/PasswordSet.txt";
                string body;
                //Read License template file 
                using (var sr = new StreamReader(templateFile))
                {
                    body = sr.ReadToEnd();
                }
                body = body.Replace("{{name}}", $"{user.Name}");
                body = body.Replace("{{username}}", user.UserName);
                string link = passwordSettingLink;
                link = $"{link}?token={user.Password}";
                body = body.Replace("{{link}}", link);

                List<string> to = new List<string> { user.Email };
                MailSender.SendMailAsync(_smtpConfiguration, _smtpConfiguration.From, to, null, null, "Urdal set password", body, null);

            }
        }
    }
}