using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Graph;
using NuGet.Packaging;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class PlaceholdersController : ControllerBase
    {
        private readonly IDBRepository<Placeholder> _placeholderRepository;
        private readonly IDBRepository<Inspection> _inspectionRepository;
        private readonly IDBProcedureRepository _dbProcedureRepository;

        public PlaceholdersController(IDBProcedureRepository dbProcedureRepository,
            IDBRepository<Placeholder> placeholderRepository,
            IDBRepository<Inspection> inspectionRepository) 
        {
            _dbProcedureRepository = dbProcedureRepository;
            _placeholderRepository = placeholderRepository;
            _inspectionRepository = inspectionRepository;
        }

        [HttpPost]
        [Route("get_placeholders_for_checklist_header_footer/{template_id}")]
        public async Task<Dictionary<string, string>> GetPlaceholdersForChecklist(int template_id, [FromBody] List<ModuleIdAndRecordId> module_and_record_ids)
        {
            Dictionary<string, string> resultSet = new Dictionary<string, string>();

            // check if InspectionId exists and equipmentId is null then set the equipmentid!
            var inspectionExist = module_and_record_ids.Find(x => x.ModuleId == (int)ModuleIdConstants.INSPECTION && x.RecordId > 0);
            if (inspectionExist != null)
            {
                var equipmentRef = module_and_record_ids.Find(x => x.ModuleId == (int)ModuleIdConstants.EQUIPMENT && x.RecordId == 0);
                if (equipmentRef != null)
                {
                    var inspectionObj = await _inspectionRepository.GetSingle(x => x.Id == inspectionExist.RecordId);
                    if (inspectionObj != null)
                    {
                        equipmentRef.RecordId = inspectionObj.EquipmentId ?? 0;
                    }
                }
            }

            foreach (var item in module_and_record_ids)
            {
                int module_id = item.ModuleId;
                var placeHolders = await _placeholderRepository.GetMultiple(x => x.Module == module_id);
                string paramName = string.Empty;
                if (module_id == -1)//this wont receive any record
                {
                    paramName = null;
                }
                if ((int)ModuleIdConstants.ORDER == module_id)
                {
                    paramName = "@OrderId";
                }
                if((int)ModuleIdConstants.EQUIPMENT == module_id)
                {
                    paramName = "@EquipmentId";
                }
                if((int)ModuleIdConstants.CUSTOMER == module_id)
                {
                    paramName = "@CustomerId";
                }
                if ((int)ModuleIdConstants.INSPECTION == module_id)
                {
                    paramName = "@InspectionId";
                }

                var values = await _dbProcedureRepository.GetPlaceHolders(placeHolders, paramName, item.RecordId);
                if(values != null && values.Count > 0)
                {
                    resultSet.AddRange(values);
                }
            }

            return resultSet;
        }

    }
}
