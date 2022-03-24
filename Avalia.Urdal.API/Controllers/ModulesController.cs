using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
        [ServiceFilter(typeof(WebVersionCheckingFilter))]
        [Route("api/[controller]")]
        [ApiController]
        public class ModulesController : ControllerBase
        {
            private readonly IDBRepository<Module> _commonManipulations;
            public ModulesController(IDBRepository<Module> commonManipulations)
            {
                _commonManipulations = commonManipulations;
            }

            [HttpGet]
            public ActionResult<List<Module>> Get()
            {
                return _commonManipulations.GetAll().Where(x=>x.Type==2).ToList();
            }

            [HttpGet("{id}")]
            public ActionResult<Module> Get(int id)
            {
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

            [HttpPost]
            [Route("query")]
            public ActionResult<dynamic> Query(
                [FromServices] ITenantProvider tenantProvider,
                [FromServices] IPDOData<Module> pDOData, PDOQuery query)//, Query query
            {
                var result = pDOData.Run(tenantProvider.GetDBName(), query);
                return result;
            }

            [HttpPost]
            public ActionResult<Module> Post(Module obj)
            {
                var newObj = _commonManipulations.Add(obj);
                /*UpdateDefaultListItem(newObj);*/
                return newObj;
            }

            [HttpPut("{id}")]
            public ActionResult<Module> Put(int id, [FromBody] Dictionary<string, object> parameters)
            {
                var obj = _commonManipulations.GetSingle(x => x.Id == id);
                if (obj != null)
                {
                    var newObj = _commonManipulations.Update(obj, parameters);
                    /*UpdateDefaultListItem(newObj);*/
                    return newObj;
                }
                else
                {
                    return NotFound();
                }
            }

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

            [HttpPost]
            [Route("bulk_save")]
            public ActionResult<bool> BulkUpdate([FromBody] List<Module> list)
            {
                if (list != null)
                {
                    for (int i = 0; i < list.Count; i++)
                    {
                        if (list[i].Id != 0)
                        {
                            _commonManipulations.Update(list[i]);
                        }
                        else
                        {
                        _commonManipulations.Add(list[i]);
                        }
                    }
                }
                return true;
            }

        /*private void UpdateDefaultListItem(OrderType obj)
        {
        }*/
    }
}
