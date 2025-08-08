using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;
using Avalia.Urdal.API.Helpers;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class HSEProcessDiagramsController : ControllerBase
    {
        private readonly IDBRepository<HSEProcessDiagram> _commonManipulations;
        private readonly IProcessDiagramApiServices _processDiagramApiServices;

        public HSEProcessDiagramsController(IDBRepository<HSEProcessDiagram> commonManipulations, IProcessDiagramApiServices processDiagramApiServices)
        {
            _commonManipulations = commonManipulations;
            _processDiagramApiServices = processDiagramApiServices;
        }

        [HttpGet]
        public async Task<IEnumerable<HSEProcessDiagram>> Get()
        {
            var circles = await _commonManipulations.GetAll();
            return circles.ToList();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<HSEProcessDiagramView>> Get(int id)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                HSEProcessDiagramView diagram = JsonConvert.DeserializeObject<HSEProcessDiagramView>(JsonConvert.SerializeObject(obj));
                if (obj.UseMermaidDiagram == true)
                {
                    return diagram;
                }
                else
                {
                    var diagramObj = await _processDiagramApiServices.GetDiagram(obj.DrawIO_Ref);
                    if (diagramObj != null)
                    {
                        diagram.xmlData = diagramObj.XmlData;
                        return diagram;
                    } else
                    {
                        return NotFound();
                    }
                }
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
            [FromServices] IPDOData<HSEProcessDiagram> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<HSEProcessDiagram>> Post([FromServices] IModuleFolderServices moduleFolderServices, HSEProcessDiagram obj)
        {
            if (obj.UseMermaidDiagram == true)
            {
                // sync to sharepoint
                obj = await moduleFolderServices.SyncProcessFolder(obj);
                obj.DrawIO_Ref = "mermaid_diagram";
                var newObj = await _commonManipulations.Add(obj);
                return newObj;
            }
            else
            {
                string xml = "<mxfile host='127.0.0.1' modified='2023-06-23T10:28:59.437Z' agent='Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/115.0.0.0 Safari/537.36' etag='wx3KHJzSP6IvaZCqckNY' version='21.5.0' type='browser'>"
                    + "\n<diagram name = 'Page-1' id = 'mfJwj-v6i-3nuyJmmdTn'>"
                    + "\n<mxGraphModel dx = '1391' dy = '192' grid = '1' gridSize = '10' guides = '1' tooltips = '1' connect = '1' arrows = '1' fold = '1' page = '1' pageScale = '1' pageWidth = '850' pageHeight = '1100' math = '0' shadow = '0'>"
                    + "\n<root><mxCell id = '0' /><mxCell id = '1' parent = '0'/>  </root> </mxGraphModel> </diagram></mxfile>";
                var diagramObj = await _processDiagramApiServices.CreateDiagram(xml);
                if (diagramObj != null)
                {
                    obj.DrawIO_Ref = diagramObj._Id;

                    // sync to sharepoint
                    obj = await moduleFolderServices.SyncProcessFolder(obj);

                    var newObj = await _commonManipulations.Add(obj);
                    return newObj;
                }
                else
                {
                    throw new Exception("Diagram creation failed...");
                }
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<HSEProcessDiagram>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                var newObj = await _commonManipulations.Update(obj, parameters);
                if (obj.UseMermaidDiagram != true)
                {
                    if (parameters.ContainsKey("xmldata"))
                    {
                        object value = parameters["xmldata"];
                        string stringValue = value.ToString();
                        await _processDiagramApiServices.UpdateDiagram(newObj.DrawIO_Ref, stringValue);
                    }
                }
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

        [HttpPost]
        [Route("clone")]
        public async Task<ActionResult<bool>> Clone(List<int> ids)
        {
            if (ids != null)
            {
                await _processDiagramApiServices.CloneDiagram(ids);
                return true;
            }
            else
            {
                return NotFound();
            }
        }
    }
}