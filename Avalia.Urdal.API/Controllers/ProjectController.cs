using System;
using System.Collections.Generic;
using System.Linq;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectController : ControllerBase
    {
        private readonly IDBRepository<Project> _project;
        private readonly IErrorTrackerService _errorTrackerService;
        private readonly ISharePointFolderServices _sharePointFolderServices;
        IAuthServices _authServices;
        public ProjectController(IDBRepository<Project> project
            , IPowerOfficeServices powerOfficeServices, IAuthServices authServices, IErrorTrackerService errorTrackerService
            , ISharePointFolderServices sharePointFolderServices
            )
        {
            _project = project;
            _authServices = authServices;
            _errorTrackerService = errorTrackerService;
            _sharePointFolderServices = sharePointFolderServices;
        }

        [HttpGet]
        public ActionResult<List<Project>> Get()
        {
            return _project.GetAll().OrderBy(x => x.Name).ToList();
        }

        [HttpGet("{id}")]
        public ActionResult<Project> Get(int id)
        {
            var obj = _project.GetSingle(x => x.Id == id);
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
        [Route("query")]
        public ActionResult<dynamic> Query([FromServices] IPDOData<Project> pDOData, PDOQuery query)//, Query query
        {
            var result = pDOData.Run(query);
            return result;
        }

        [HttpPost]
        public ActionResult<Project> Post(Project obj)
        {
            try
            {
                var allExistingObjs = _project.GetAll();
                if (allExistingObjs.Any(x => x.Number == obj.Number))
                {
                    throw new Exception("Prosjekter med samme nummer eksisterer allerede!");
                }
                obj.Updated_By = _authServices.GetUserId();
                obj.Updated_On = DateTime.Now;
                obj.Created_By = _authServices.GetUserId();
                obj.Created_On = DateTime.Now;
                obj.Number = getNumber();
                var newObj = _project.Add(obj);
                //SharePoint Folder
                SyncProjectFolder(newObj);
                return newObj;
            }
            catch (Exception ex)
            {
                _errorTrackerService.LogError(ex, this.GetType().Name + " at POST ", ErrorPriority.Severe);
                throw;
            }
        }

        private int getNumber()
        {
            int numStarts = 10000;

            var allRecords = _project.GetAll();
            if (allRecords != null && allRecords.Count > 0)
            {
                numStarts = allRecords.Max(x => x.Number );
            }

            numStarts = numStarts + 1;

            return numStarts;
        }

        [HttpPut("{id}")]
        public ActionResult<Project> Put(int id, Project obj)
        {
            try
            {
                var allExistingObjs = _project.GetAll();
                if (allExistingObjs.Any(x => x.Id != id && x.Number == obj.Number))
                {
                    throw new Exception("Prosjekter med samme nummer eksisterer allerede!");
                }
                var existingObj = _project.GetSingle(x => x.Id == id);
                if (obj != null)
                {
                    obj.Updated_By = _authServices.GetUserId();
                    obj.Updated_On = DateTime.Now;
                    var newObj = _project.Update(obj);
                    //SharePoint Folder
                    SyncProjectFolder(newObj);
                    return newObj;
                }
                else
                {
                    return NotFound();
                }
            }
            catch (Exception ex)
            {
                _errorTrackerService.LogError(ex, this.GetType().Name + " at PUT ", ErrorPriority.Severe);
                throw;
            }
        }
        private Project SyncProjectFolder(Project request)
        {
            if (string.IsNullOrEmpty(request.SharePoint_Id))
            {
                request = _sharePointFolderServices.SyncProjectFolder(request);
                _project.Update(request);
            }

            return request;
        }
        [HttpDelete("{id}")]
        public ActionResult<bool> Delete(int id)
        {
            var obj = _project.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                return _project.Delete(obj);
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
                return _project.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }

       
    }
}
