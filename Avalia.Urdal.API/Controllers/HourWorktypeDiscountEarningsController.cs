using AutoMapper;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class HourWorktypeDiscountEarningsController : ControllerBase
    {
        private readonly IDBRepository<HourWorktypeDiscountEarning> _commonManipulations;
        public HourWorktypeDiscountEarningsController(IDBRepository<HourWorktypeDiscountEarning> commonManipulations)
        {
            _commonManipulations = commonManipulations;
        }

        [HttpGet]
        public async Task<IEnumerable<HourWorktypeDiscountEarning>> Get()
        {
            var result = await _commonManipulations.GetAll();
            return result.ToList();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<HourWorktypeDiscountEarning>> Get(int id)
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
            [FromServices] IPDOData<HourWorktypeDiscountEarning> pDOData, PDOQuery query)
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<HourWorktypeDiscountEarning>> Post(HourWorktypeDiscountEarning obj)
        {
            if (obj.Id == 0)
            {
                var existingObjs = await _commonManipulations.GetSingle(x => x.Worktype_Id == obj.Worktype_Id && x.CustomerPriority_Id == obj.CustomerPriority_Id);

                if (existingObjs != null)
                {
                    throw new Exception("This combination of group and customer already exists!");
                }
                var newObj = await _commonManipulations.Add(obj);
                return newObj;
            }
            else
            {
                var existingObjs = await _commonManipulations.GetSingle(x => x.Id != obj.Id && x.Worktype_Id == obj.Worktype_Id && x.CustomerPriority_Id == obj.CustomerPriority_Id);
                if (existingObjs != null)
                {
                    throw new Exception("This combination of group and customer already exists!");
                }

                var existingObj = await _commonManipulations.GetById(obj.Id);
                if (existingObj != null)
                {
                    var newObj = await _commonManipulations.Update(obj);
                    return newObj;
                }
                else
                {
                    return NotFound();
                }
            }
        }

        [HttpPost]
        [Route("bulk_save")]
        public async Task<ActionResult<bool>> BulkSave([FromBody] List<HourWorktypeDiscountEarning> objs,
            [FromServices] ICustomerService customerServices,
            [FromServices] IMapper mapper)
        {
            var existingObjs = await _commonManipulations.GetAll();
            var isUpdated = false;
            if (objs != null && objs.Count > 0)
            {
                foreach (var obj in objs)
                {
                    if (obj.Id == 0)
                    {
                        if (existingObjs.Any(x => x.Worktype_Id == obj.Worktype_Id && x.CustomerPriority_Id == obj.CustomerPriority_Id))
                        {
                            // No update - throw new Exception("This combination of group and customer already exists!");
                        }
                        else
                        {
                            var newObj = await _commonManipulations.Add(obj);
                        }
                    }
                    else
                    {
                        if (existingObjs.Any(x => x.Id != obj.Id && x.Worktype_Id == obj.Worktype_Id && x.CustomerPriority_Id == obj.CustomerPriority_Id))
                        {
                            // No update - throw new Exception("This combination of group and customer already exists!");
                        }
                        else
                        {
                            var existingObj = await _commonManipulations.GetById(obj.Id);
                            if (existingObj != null)
                            {
                                var newObj = await _commonManipulations.Update(obj);
                            }
                        }
                    }
                }
                isUpdated = true;

                // Update customer earning and discount of matching group
                var listOfGroups = mapper.Map<List<ProdcutHourDiscountEarningCommonModel>>(objs);
                await customerServices.UpdateDiscountAndEarning(listOfGroups, Constants.HOUR);
            }
            return isUpdated;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<HourWorktypeDiscountEarning>> Put(int id, HourWorktypeDiscountEarning obj)
        {
            var existingObjs = await _commonManipulations.GetSingle(x => x.Id != id && x.Worktype_Id == obj.Worktype_Id && x.CustomerPriority_Id == obj.CustomerPriority_Id);
            if (existingObjs != null)
            {
                throw new Exception("This combination of group and customer already exists!");
            }
            var existingObj = await _commonManipulations.GetById(id);
            if (existingObj != null)
            {
                obj.Id = id;
                var newObj = await _commonManipulations.Update(existingObj);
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