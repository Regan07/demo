using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using Spire.Doc.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class EquipmentInspectionTypesController : ControllerBase
    {
        private readonly IDBRepository<EquipmentInspectionDetail> _commonManipulations;
        private readonly IDBRepository<InspectionControlType> _inspectionControlTypeRepo;
        public EquipmentInspectionTypesController(IDBRepository<EquipmentInspectionDetail> commonManipulations,
                                                IDBRepository<InspectionControlType> inspectionControlTypeRepo)
        {
            _commonManipulations = commonManipulations;
            _inspectionControlTypeRepo = inspectionControlTypeRepo;
        }

        [HttpGet]
        public async Task<IEnumerable<EquipmentInspectionDetail>> Get()
        {
            var result = await _commonManipulations.GetAll();
            return result;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<EquipmentInspectionDetail>> Get(int id)
        {
            var obj = await _commonManipulations.GetById(id);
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
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<EquipmentInspectionDetail> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<EquipmentInspectionDetail>> Post(EquipmentInspectionDetail obj)
        {
            var newObj = await _commonManipulations.Add(obj);
            return newObj;
        }

        [HttpGet]
        [Route("get_by_equipment/{equipment_id}")]
        public async Task<IEnumerable<EquipmentInspectionDetailViewModel>> GetByEquipment(
            [FromServices] IInspectionServices inspectionServices,
            int equipment_id)
        {
            var objs = await inspectionServices.ReadEquipmentInspectionDetails(equipment_id);
            
            return objs;
        }

        [HttpPost]
        [Route("bulk_save/{id}")]
        public async Task<ActionResult<List<EquipmentInspectionDetail>>> BulkUpdate(int id, [FromBody] List<EquipmentInspectionDetail> list)
        {
            var result = new List<EquipmentInspectionDetail>();
            if (list != null)
            {
                var controlTypes = await _inspectionControlTypeRepo.GetAll();

                for (int i = 0; i < list.Count; i++)
                {
                    if (list[i].EquipmentId != 0)
                    {
                        // set the interval type if it is not set
                        if (string.IsNullOrEmpty(list[i].IntervalType))
                        {
                            var controlType = controlTypes.FirstOrDefault(x => x.Id == list[i].ControlTypeId);
                            if (controlType != null)
                            {
                                list[i].IntervalType = controlType.IntervalType;
                            }
                        }

                        list[i].EquipmentId = id;
                        var obj = new EquipmentInspectionDetail();
                        if (list[i].Id != 0)
                        {
                            obj = await _commonManipulations.Update(list[i]);
                        }
                        else
                        {
                            obj = await _commonManipulations.Add(list[i]);
                        }
                        result.Add(obj);
                    }
                }
            }
            return result;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<EquipmentInspectionDetail>> Put(int id, [FromBody] Dictionary<string, object> parameters)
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

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                return await _commonManipulations.Delete(obj);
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
                return await _commonManipulations.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }
    }
}