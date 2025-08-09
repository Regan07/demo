using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using Avalia.Urdal.API.Filters;
using System.Linq;
using ProcessDrive.Libs.PDOData.Models;
using ProcessDrive.Libs.PDOData;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models.Ticketing;

namespace Avalia.Urdal.API.Controllers.Ticketing
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class TicketCustomFieldsController : ControllerBase
    {
        private readonly IDBRepository<TicketCustomField> _dBRepository;

        private int _userId = 0;
        private readonly IAuthServices _authServices;

        public TicketCustomFieldsController(IDBRepository<TicketCustomField> dBRepository, IAuthServices authServices)
        {
            _dBRepository = dBRepository;
            _authServices = authServices;
            _userId = _authServices.GetUserId();
        }

        [HttpGet]
        public async Task<ActionResult<List<TicketCustomField>>> GetAll()
        {
            var result = await _dBRepository.GetAll();
            result = result.OrderBy(x => x.Tab_Order).ToList();
            return result.ToList();

        }

        [HttpPost]
        public async Task<ActionResult<TicketCustomField>> Post(TicketCustomField obj)
        {
            if (obj == null)
            {
                return obj;
            }
            obj.Created_By = _userId;
            obj.Created_At = DateTime.Now;
            return await _dBRepository.Add(obj);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TicketCustomField>> GetById(int id)
        {
            var obj = await _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                return obj;
            }
            else
            {
                return NotFound();
            }
        }


        [HttpPut("{id}")]
        public async Task<ActionResult<TicketCustomField>> Put(int id, TicketCustomField obj)
        {
            var record = await _dBRepository.GetSingle(x => x.Id == id);
            if (record != null)
            {
                obj.Modified_By = _userId;
                obj.Modified_At = DateTime.Now;
                var newObj = await _dBRepository.Update(obj);
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }


        [HttpPut]
        [Route("set_of_field_update")]
        public async Task<ActionResult<bool>> SetOfFieldUpdate(List<SpecificField> specificFields)
        {
            if (specificFields != null && specificFields.Count > 0)
            {
                foreach (var field in specificFields)
                {
                    var newObj = await _dBRepository.GetSingle(x => x.Id == field.Id);
                    if (newObj != null)
                    {
                        newObj.Tab_Order = field.Tab_Order;
                    }
                    var updatedData = await _dBRepository.Update(newObj);
                }
            }
            return true;
        }

        [HttpPost]
        [Route("bulk_save/{form_id}")] // form_id
        public async Task<ActionResult<List<TicketCustomField>>> BulkSave(string form_id, BulkSaveTicketCustomFields model, bool disableTabOrderChange)
        {
            List<TicketCustomField> result = new List<TicketCustomField>();
            bool CanChangeTabOrder = true;
            if (disableTabOrderChange) CanChangeTabOrder = false;
            if (model != null && model.Items != null && model.Items.Count > 0)
            {
                for (int i = 0; i < model.Items.Count; i++)
                {
                    var prop = model.Items[i];
                    if (CanChangeTabOrder) prop.Tab_Order = i;
                    if (prop.Id != 0)
                    {
                        prop.Created_By = _userId;
                        prop.Created_At = DateTime.Now;
                        var newObj = await _dBRepository.Add(prop);
                        result.Add(newObj);
                    }
                    else
                    {
                        prop.Modified_By = _userId;
                        prop.Modified_At = DateTime.Now;
                        var newObj = await _dBRepository.Update(prop);
                        result.Add(newObj);
                    }
                }
            }
            return result;
        }


        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var obj = await _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                return await _dBRepository.Delete(obj);
            }
            else
            {
                return NotFound();
            }
        }


        [HttpDelete]
        [Route("delete_multiple")]
        public async Task<ActionResult<bool>> DeleteMultiple(MultipleIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                var objs = await _dBRepository.GetMultiple(x => ids.ids.Contains(x.Id));
                if (objs != null && objs.Count() > 0)
                {
                    foreach (var obj in objs)
                    {
                        await _dBRepository.Delete(obj);
                    }
                    return true;
                }
                return false;
            }
            else
            {
                return NotFound();
            }
        }

    }
}
