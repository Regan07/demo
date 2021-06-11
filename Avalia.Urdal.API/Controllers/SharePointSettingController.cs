using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Avalia.Urdal.API.Filters;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class SharePointSettingController : ControllerBase
    {
        private readonly IDBRepository<SharePointSetting> _dBRepository;

        public SharePointSettingController(
            IDBRepository<SharePointSetting> dBRepository)
        {
            _dBRepository = dBRepository;
        }

        [Authorize]
        [HttpGet]
        public ActionResult<SharePointSetting> Get()
        {
            var obj = _dBRepository.GetSingle(x => x.Id != 0);
            if (obj != null)
            {
                obj.Password = EncryptDecryptHelper.Decrypt(obj.Password);
                return obj;
            }
            else
            {
                return new SharePointSetting();
            }
        }

        [HttpGet]
        [Route("get_for_addin")]
        public ActionResult<SharePointSetting> GetForAddin(string authCode)
        {
            if (authCode == "avalia-secret-key-**&&##%%")
            {
                var obj = _dBRepository.GetSingle(x => x.Id != 0);
                if (obj != null)
                {
                    return obj;
                }
                else
                {
                    return new SharePointSetting();
                }
            }
            else
            {
                return Unauthorized();
            }
        }

        [Authorize]
        [HttpPost]
        public ActionResult<SharePointSetting> Post(SharePointSetting sharePointSetting)
        {
            var obj = _dBRepository.GetSingle(x => x.Id != 0);
            if (obj == null)
            {
                obj = new SharePointSetting();
                obj.UserName = sharePointSetting.UserName;
                obj.Password = EncryptDecryptHelper.Encrypt(sharePointSetting.Password);
                obj.BaseUrl = sharePointSetting.BaseUrl;
                obj.SiteUrl = sharePointSetting.SiteUrl;
                obj.List_Name = sharePointSetting.List_Name;
                obj.Crm_Base_Folder_Id = sharePointSetting.Crm_Base_Folder_Id;
                obj.Properties = sharePointSetting.Properties;
                obj.ContentType = sharePointSetting.ContentType;
                obj = _dBRepository.Add(obj);
            }
            else
            {
                obj.UserName = sharePointSetting.UserName;
                obj.Password = EncryptDecryptHelper.Encrypt(sharePointSetting.Password);
                obj.BaseUrl = sharePointSetting.BaseUrl;
                obj.SiteUrl = sharePointSetting.SiteUrl;
                obj.List_Name = sharePointSetting.List_Name;
                obj.Crm_Base_Folder_Id = sharePointSetting.Crm_Base_Folder_Id;
                obj.Properties = sharePointSetting.Properties;
                obj.ContentType = sharePointSetting.ContentType;
                _dBRepository.Update(obj);
            }
            return obj;
        }

        [Authorize]
        [HttpPost]
        [Route("get_lists")]
        public ActionResult<List<SharePointIdAndNameModel>> GetLists(
            [FromServices]ISharePointServices sharePointServices,
            SharePointSetting sharePointSetting)
        {
            return sharePointServices.GetLists(sharePointSetting,
                sharePointSetting.UserName, sharePointSetting.Password);
        }

        [Authorize]
        [HttpPost]
        [Route("get_root_folders")]
        public ActionResult<SharePointRootFoldersAndContentTypes> GetRoot(
            [FromServices]ISharePointServices sharePointServices,
            SharePointSetting sharePointSetting)
        {
            SharePointRootFoldersAndContentTypes result = new SharePointRootFoldersAndContentTypes();

            var sharePointInstance = sharePointServices.InitializeSP(sharePointSetting, 
                sharePointSetting.UserName, sharePointSetting.Password);
            var folders = sharePointServices.GetRootFolders(sharePointInstance);

            result.RootFolders = folders;
            result.ContentTypes = sharePointServices.GetContentTypes(sharePointInstance);
            return result;
        }

        [Authorize]
        [HttpPost]
        [Route("get_children_folders_and_fields")]
        public ActionResult<SharePointFoldersAndFields> GetChildren(
            [FromServices] ISharePointServices sharePointServices,
            SharePointSetting sharePointSetting)
        {
            var sharePointInstance = sharePointServices.InitializeSP(sharePointSetting,
                sharePointSetting.UserName, sharePointSetting.Password);
            var folders = new List<SharePointFolder>();// sharePointServices.GetChildrenFolders(sharePointInstance, sharePointSetting.Hse_Base_Folder_Id);
            var fields = sharePointServices.GetAllFields(sharePointInstance, sharePointSetting.ContentType);
            SharePointFoldersAndFields sharePointFoldersAndFields = new SharePointFoldersAndFields();
            sharePointFoldersAndFields.Folders = folders;
            sharePointFoldersAndFields.Fields = fields;
            return sharePointFoldersAndFields;
        }

    }
}