using AutoMapper;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Projections;
using GoApi.Party;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IDBRepository<User> _commonManipulations;
        private readonly IAuthServices _authServices;
        private readonly IMapper _mapper;
        private readonly IModuleFolderServices _sharePointFolderServices;
        private readonly IDBRepository<Permission> _permissionsRepository;
        private readonly IUserServices _userServices;
        private readonly IConfiguration _configuration;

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
             ISmtpMailboxServices smtpMailboxServices,
            IConfiguration configuration,
            IWebHostEnvironment hostingEnvironment,
            IMapper mapper,
            IModuleFolderServices sharePointFolderServices,
            IDBRepository<Permission> permissionsRepository,
            IDBRepository<UserSignature> userSignatureRepository,
            IUserServices userServices,
            IAzureBlobServices azureBlobServices
            )
        {
            _commonManipulations = commonManipulations;
            _authServices = authServices;
            _mapper = mapper;
            _sharePointFolderServices = sharePointFolderServices;
            _permissionsRepository = permissionsRepository;
            _userServices = userServices;
            _configuration = configuration;
        }

        [HttpGet]
        public async Task<IEnumerable<User>> Get()
        {
            var result = await _commonManipulations.GetMultiple(x => x.IsSystemUser == null || !(bool)x.IsSystemUser);
            return result.OrderBy(x => x.Name);
        }

        [HttpGet]
        [Route("get_order_employees/{order_id}")]
        public async Task<IEnumerable<User>> GetOrderEmployees(
            [FromServices] IDBRepository<Order> ordersRepository,
            [FromServices] IDBRepository<Hour> hoursRepository,
            int order_id)
        {
            var orderObj = await ordersRepository.GetById(order_id);

            List<int> orderUsers = new List<int>();
            /* Check if user not having permission for other users */
            /*-Check for the timer module permission for others-*/
            var user = await _commonManipulations.GetById(_authServices.GetUserId());
            List<string> permissions = new List<string>();
            if (user != null)
            {
                var permissionRecords = await _permissionsRepository.GetMultiple(x => x.RoleId == user.Role_Id);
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
                var hours = await hoursRepository.GetMultiple(x => x.Order_Id == order_id && x.User_Id != null);
                if (hours != null && hours.Count() > 0)
                {
                    var userids = hours.Select(x => (int)x.User_Id).ToList();
                    orderUsers.AddRange(userids);
                }
                orderUsers = orderUsers.Distinct().ToList();
            }
            return await _commonManipulations.GetMultiple(x => orderUsers.Contains(x.Id) && (x.IsSystemUser == null || !(bool)x.IsSystemUser));
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpPost]
        [Route("get_employees_with_orders_count")]
        public async Task<ActionResult<List<EmployeeViewModel>>> GetEmployees(
            [FromServices] IDBRepository<Order> ordersRepository,
            [FromServices] IDBRepository<UserRole> userRolesRepository,
            [FromServices] IDBRepository<Department> departmentRepository,
            EmployeeViewFilter filter)
        {
            List<EmployeeViewModel> viewModels = new List<EmployeeViewModel>();
            var employeesEnumList = await _commonManipulations.GetMultiple(x => x.Is_Employee != null && (bool)x.Is_Employee && (x.IsSystemUser == null || !(bool)x.IsSystemUser));
            var employees = employeesEnumList.OrderBy(x => x.Name).ToList();

            var employeesClone = CommonHelper.Clone(employees);

            
            IEnumerable<DTO_OrderSimplifiedModelWithParticipantsAndSharePointIdAndTypeIdAndStartDate> allOrders = new List<DTO_OrderSimplifiedModelWithParticipantsAndSharePointIdAndTypeIdAndStartDate>();
            if (filter.ShowOrdersCount)
            {
                allOrders = await ordersRepository.GetAllWithProjection<DTO_OrderSimplifiedModelWithParticipantsAndSharePointIdAndTypeIdAndStartDate>();
            }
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
                if (filter.status == 1)//active
                {
                    employees = employees.Where(x => x.Is_Active != null && (bool)x.Is_Active).ToList();
                }
                else if (filter.status == 2)//inactive
                {
                    employees = employees.Where(x => x.Is_Active == null || !(bool)x.Is_Active).ToList();
                }

                if (filter.Period == 1)//Current
                {
                    allOrders = allOrders.Where(x => x.StartDate <= DateTime.Now.Date && x.EndDate >= DateTime.Now.Date).ToList();
                }
                else if (filter.Period == 3)//This year
                {
                    allOrders = allOrders.Where(x => x.StartDate >= new DateTime(DateTime.Now.Year, 1, 1) && x.EndDate <= new DateTime(DateTime.Now.Year, 12, 31)).ToList();
                }
                else if (filter.Period == 4)//Last year
                {
                    allOrders = allOrders.Where(x => x.StartDate >= new DateTime(DateTime.Now.Year - 1, 1, 1) && x.EndDate <= new DateTime(DateTime.Now.Year - 1, 12, 31)).ToList();
                }

                if (filter.Start != null)
                {
                    allOrders = allOrders.Where(x => x.StartDate >= filter.Start.Value.Date).ToList();
                }

                if (filter.End != null)
                {
                    allOrders = allOrders.Where(x => x.EndDate <= filter.End.Value.Date).ToList();
                }
            }

            var allDepartments = await departmentRepository.GetAll();
            var allUserRoles = await userRolesRepository.GetAll();
            foreach (var employee in employees)
            {
                EmployeeViewModel employeeView = _mapper.Map<EmployeeViewModel>(employee);

                if (employee.Employee_DepartmentId != null && employee.Employee_DepartmentId != 0)
                {
                    var userDepartment = allDepartments.FirstOrDefault(x => x.Id == employee.Employee_DepartmentId);

                    if (userDepartment != null)
                    {
                        employeeView.Department_Name = userDepartment.Name;
                    }
                }

                if (!string.IsNullOrEmpty(employeeView.HR_ResponsibleIds))
                {
                    var hrResponsibleIds = new List<int>();
                    try
                    {
                        hrResponsibleIds = JsonConvert.DeserializeObject<List<int>>(employeeView.HR_ResponsibleIds);
                    }
                    catch
                    {
                        hrResponsibleIds = new List<int>();
                    }

                    if (hrResponsibleIds != null && hrResponsibleIds.Any())
                    {
                        var hrResponsibles = employeesClone.Where(x => hrResponsibleIds.Contains(x.Id));

                        if (hrResponsibles != null && hrResponsibles.Any())
                        {
                            employeeView.Hr_Responsible_Name = string.Join(",", hrResponsibles.Select(x => x.Name));
                        }
                    }
                }

                if (employee.Role_Id != null && employee.Role_Id > 0)
                {
                    var roleObj = allUserRoles.FirstOrDefault(x => x.Id == employee.Role_Id);
                    if (roleObj != null)
                    {
                        employeeView.UserRole_Name = roleObj.Name;
                    }
                }

                if (filter.ShowOrdersCount)
                {

                    var employeeOrders = allOrders.Where(x => x.ProjectLead_Id == employee.Id || x.Responsible_Id == employee.Id ||
                        (!string.IsNullOrEmpty(x.Participant) && (JsonConvert.DeserializeObject<List<int>>(x.Participant) != null && JsonConvert.DeserializeObject<List<int>>(x.Participant).Contains(employee.Id))));

                    employeeView.Ongoing_Orders = employeeOrders.Where(x => x.Status == Constants.CUSTOMER_ORDER_STATUS_ON_GOING).Count();
                    employeeView.Completed_Orders = employeeOrders.Where(x => x.Status == Constants.CUSTOMER_ORDER_STATUS_COMPLETED).Count();
                    employeeView.Invoiced_Orders = employeeOrders.Where(x => x.Status == Constants.CUSTOMER_ORDER_STATUS_INVOICED).Count();
                    employeeView.To_Be_Assigned_Orders = employeeOrders.Where(x => x.Status == Constants.CUSTOMER_ORDER_STATUS_TO_BE_ASSIGNED).Count();
                }

                viewModels.Add(employeeView);
            }

            return viewModels;
        }


        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpGet("{id}")]
        public async Task<ActionResult<UserWithSignature>> Get(
            [FromServices] IDBRepository<UserSignature> userSignatureRepository,
            [FromServices] IAdminDBRepository<SystemUser> systemUserRepository,
            int id)
        {
            var obj = await _userServices.GetById(id);
            if (obj != null)
            {
                //Create folder if not created 
                obj = await SyncEmployeeFolder(obj);

                UserWithSignature userWithSignature = JsonConvert.DeserializeObject<UserWithSignature>(JsonConvert.SerializeObject(obj));

                var userSignature = await userSignatureRepository.GetSingle(x => x.UserId == obj.Id);

                if (userSignature != null)
                {
                    if (!string.IsNullOrEmpty(userSignature.SignatureUrl))
                    {
                        userWithSignature.UserSignature = userSignature.SignatureUrl;
                    }
                    else
                    {
                        userWithSignature.UserSignature = userSignature.Signature;
                    }
                }

                var systemUserObj = await systemUserRepository.GetSingle(x => x.UserName != null && x.UserName.ToLower().Trim() == obj.UserName.ToLower().Trim());
                if(systemUserObj != null)
                {
                    userWithSignature.SendMailWithO365 = systemUserObj.SendMailWithO365;
                }

                return userWithSignature;
            }
            else
            {
                return NotFound();
            }
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpGet]
        [Route("get_current_user")]
        public async Task<ActionResult<User>> GetCurrentUser()
        {
            var id = _authServices.GetUserId();
            var obj = await _userServices.GetById(id);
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
        public async Task<ActionResult<User>> GetUserByEmail(string authCode, string email)
        {
            if (authCode == "avalia-secret-key-**&&##%%")
            {
                var obj = await _commonManipulations.GetSingle(x => x.Email == email);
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
        public async Task<ActionResult<User>> GetByOTP(string otp)
        {
            var obj = await _commonManipulations.GetSingle(x => x.Password != null && x.Password.Equals(otp));
            if (obj != null)
            {
                return obj;
            }
            else
            {
                return NotFound();
            }
        }

        //[HttpPost]
        //[Route("reset_password")]
        //public async Task<ActionResult<bool>> ResetPassword(ResetPassword resetPassword)
        //{
        //    var obj = await _commonManipulations.GetSingle(x => x.Password != null && x.Password.Equals(resetPassword.Token) && x.UserName != null && x.UserName.Equals(resetPassword.Username));
        //    if (obj != null)
        //    {
        //        obj.Password = EncryptDecryptHelper.Encrypt(resetPassword.Password);
        //        await _userServices.Update(obj, new Dictionary<string, object>());
        //        return true;
        //    }
        //    else
        //    {
        //        return NotFound();
        //    }
        //}

        //[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        //[HttpPost]
        //[Route("send_reset_password_link/{id}")]
        //public async Task<ActionResult<bool>> SendResetPasswordLink(int id)//user id
        //{
        //    var userObj = await _commonManipulations.GetById(id);
        //    if (userObj != null)
        //    {
        //        var otp = CommonHelper.GenerateCode();
        //        userObj.Password = otp;

        //        await _userServices.Update(userObj, new Dictionary<string, object>());

        //        await SendPasswordSetLink(userObj, _configuration["PasswordSetLink"]);
        //        return true;
        //    }
        //    else
        //    {
        //        return NotFound();
        //    }
        //}

        //[HttpPost]
        //[Route("forgot_password")]
        //public async Task<ActionResult<bool>> ForgotPassword(string email, bool fromPwa)//user id
        //{
        //    var userObj = await _commonManipulations.GetSingle(x => x.Email != null && x.Email.Equals(email));
        //    if (userObj != null)
        //    {
        //        var otp = CommonHelper.GenerateCode();
        //        userObj.Password = otp;

        //        await _userServices.Update(userObj, new Dictionary<string, object>());
        //        string link = _configuration["PasswordSetLink"];
        //        if (fromPwa)
        //        {
        //            link = _configuration["PWA_PasswordSetLink"];
        //        }
        //        await SendPasswordSetLink(userObj, link);
        //        return true;
        //    }
        //    else
        //    {
        //        return NotFound();
        //    }
        //}

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<User> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpGet]
        [Route("get_active_users")]
        public async Task<IEnumerable<User>> GetActiveUsers()
        {
            return await _userServices.GetAllActiveUsers();        
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpPost]
        public async Task<ActionResult<User>> Post(
            [FromServices] IAdminDBRepository<SystemUser> systemUserRepository,
            [FromServices] IAuthServices authServices,
            [FromServices] IAdminDBRepository<Tenant> tenantsRepository,
            User obj)
        {
            var tenantObj = await tenantsRepository.GetSingle(x => x.Domain == authServices.GetDomain());
            if (tenantObj == null)
            {
                throw new Exception("No tenant found!");
            }
            var systemUser = await systemUserRepository.GetSingle(x => x.UserName == obj.UserName);
            if (systemUser == null)
            {
                throw new Exception($"No system user is found for '{obj.UserName}'");
            }
            var anyExistingUser = await _commonManipulations.GetSingle(x => x.UserName != null && x.UserName.Equals(obj.UserName));
            if (anyExistingUser != null)
            {
                obj.Id = anyExistingUser.Id;

                obj = await SyncEmployeeFolder(obj);
                return await _userServices.Update(obj);
            }
            else
            {
                var otp = CommonHelper.GenerateCode();
                obj.Password = otp;

                if (obj != null && !string.IsNullOrEmpty(obj.UserName) && Constants.SuperAdmins.Contains(obj.UserName))
                {
                    obj.IsSystemUser = true;//if the user is a superadmin, then set him as system user by default to reduce we having go inside each tenant and set it always
                }

                var userObj = await _userServices.Add(obj);

                userObj = await SyncEmployeeFolder(userObj);

                List<string> availableTenants = new List<string>();
                if (!string.IsNullOrEmpty(systemUser.Tenants))
                {
                    availableTenants = JsonConvert.DeserializeObject<List<string>>(systemUser.Tenants);
                }

                string currentTenantCustomerDomain = tenantObj.CustomerSubDomain;
                if (!availableTenants.Contains(currentTenantCustomerDomain))
                {
                    availableTenants.Add(currentTenantCustomerDomain);
                }
                systemUser.Tenants = JsonConvert.SerializeObject(availableTenants);
                await systemUserRepository.Update(systemUser);

                //need to send confirmation mail

                return userObj;
            }
        }

        private async Task<User> SyncEmployeeFolder(User userObj)
        {
            if (string.IsNullOrEmpty(userObj.SharePoint_Id))
            {
                userObj = await _sharePointFolderServices.SyncEmployeeFolder(userObj);
                await _userServices.Update(userObj);
            }

            return userObj;
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpPut("{id}")]
        public async Task<ActionResult<User>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _userServices.GetById(id);
            if (obj != null)
            {
                var cloneOjb = CommonHelper.Clone(obj);
                
                var newObj = await _userServices.Update(obj, parameters);

                // Delete user image
                if (string.IsNullOrEmpty(newObj.ImageUrl) && !string.IsNullOrEmpty(cloneOjb.ImageUrl))
                {
                    var rootDirectory = _configuration["FilesStorageLocation"];
                    string fullPath = Path.Combine(rootDirectory, cloneOjb.ImageUrl);
                    System.IO.File.Delete(fullPath);
                }

                //Create folder if not created 
                newObj = await SyncEmployeeFolder(newObj);
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpPost("save_image/{userid}")]
        public async Task<ActionResult<User>> SaveImage(int userid)
        {
            var obj = await _userServices.GetById(userid);
            if (obj != null)
            {
                var rootDirectory = _configuration["FilesStorageLocation"];
                var files = Request.Form.Files;

                if (files != null && files.Any())
                {
                    var file = files[0];
                    string storagePath = CommonHelper.GetTempFolderPath();

                    if (file.Length > 0)
                    {
                        string fileName = ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Trim('"');
                        string fullPath = Path.Combine(storagePath, $"{obj.Id}_{DateTime.Now.ToString("yyyyMMdd")}_{fileName}");
                        using (var stream = new FileStream(fullPath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }

                        string finalFileName = Guid.NewGuid() + Path.GetExtension(fileName);
                        string uploadImagePath = ModuleImagesHelper.GetModuleImageFolderPath(_authServices.GetDomain(), rootDirectory, finalFileName);
                        CommonHelper.CopyFile(fullPath, uploadImagePath, true);
                        System.IO.File.Delete(fullPath);

                        obj.ImageUrl = uploadImagePath.Replace(rootDirectory, "");
                        return await _userServices.Update(obj);
                    }
                }
            }
            return obj;
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpPost("save_signature/{userid}")]
        public async Task<ActionResult<UserSignature>> SaveSign(
            [FromServices] IInspectionServices inspectionServices,
            int userid, [FromBody] UserSignature model)
        {
            var obj = await _userServices.GetById(userid);
            if (obj != null)
            {
                var signature = model.Signature;
                model.UserId = obj.Id;

                var userSignature = await inspectionServices.SyncUserSignature(obj.Id, signature);

                return userSignature;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPut]
        [Route("update_specific_properties/{id}")]
        public async Task<ActionResult<User>> UpdateSpecific(int id, Dictionary<string, object> parameters)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                var newObj = await _commonManipulations.Update(obj, parameters);
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var obj = await _userServices.GetById(id);
            if (obj != null)
            {
                return await _userServices.Delete(obj, _authServices.GetDomain());
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public async Task<ActionResult<bool>> DeleteMultiple(MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                return await _userServices.DeleteMultiple(ids, _authServices.GetDomain());
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("send_sms")]
        public async Task<ActionResult<bool>> SendSmsToEquipmentCustomers(
            [FromServices] ISmsServices smsServices,
            [FromServices] IDefaultMailContentServices defaultMailContentServices,
            EquipmentCustomerSendSmsModel model)
        {
            if (model.ids != null && model.ids.Any())
            {
                var users = await _commonManipulations.GetMultiple(x => model.ids.Contains(x.Id));
                if (users != null && users.Any())
                {
                    var smsList = new List<SmsSendModel>();
                    foreach (var user in users)
                    {
                        var phoneNumber = user.Mobile;
                        var dialCode = string.IsNullOrEmpty(user.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : user.Phone_Dialcode;
                        if (string.IsNullOrEmpty(phoneNumber)) {
                            phoneNumber = user.WorkPhone;
                            dialCode = string.IsNullOrEmpty(user.WorkPhone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : user.WorkPhone_Dialcode;
                        }

                        if (!string.IsNullOrEmpty(phoneNumber))
                        {
                            var smsModel = new SmsSendModel
                            {
                                PhoneNumbers = new List<string>() { $"{dialCode}{phoneNumber}" },
                                SmsContent = model.Body,
                                ModuleId = (int)ModuleIdConstants.EMPLOYEE,
                                RecordId = user.Id
                            };
                            smsList.Add(smsModel);
                        }
                    }

                    if (smsList.Any())
                    {
                        await smsServices.SendMessage(smsList);
                    }
                }
            }
            return true;
        }
    }
}