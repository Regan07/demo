using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class BuildingContactsController : ControllerBase
    {
        private readonly IDBRepository<BuildingContact> _dBRepository;
        public BuildingContactsController(IDBRepository<BuildingContact> dBRepository)
        {
            _dBRepository = dBRepository;
        }

        [HttpGet]
        public async Task<IEnumerable<BuildingContact>> Get()
        {
            return await _dBRepository.GetAll();
        }

        [HttpGet]
        [Route("get_by_building/{building_id}")]
        public async Task<IEnumerable<BuildingContact>> GetByBuilding(int building_id)
        {
            return await _dBRepository.GetMultiple(x => x.Building_Id == building_id);
        }

        [HttpGet]
        [Route("get_by_contact/{contact_id}")]
        public async Task<IEnumerable<BuildingContact>> GetByContact(int contact_id)
        {
            return await _dBRepository.GetMultiple(x => x.Contact_Id == contact_id);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BuildingContact>> Get(int id)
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
        [HttpPost]
        [Route("set_as_main_customer/{id}/{contactId}")]
        public async Task<ActionResult<ResultBase>> SetAsMainCustomer(int id, int contactId)//Building id
        {
            try
            {
                var existingRecords = await _dBRepository.GetMultiple(x => x.Building_Id == id);
                foreach (var item in existingRecords)
                {
                    if (item.Id == contactId)
                    {
                        item.IsMainContact = true;
                    }
                    else
                    {
                        item.IsMainContact = false;
                    }
                    await _dBRepository.Update(item);
                }
                return new ResultBase { status = true, errorCode =0, errorMessage ="saved" };
            }
            catch (Exception ex)
            {

                return new ResultBase { status = false, errorCode = 1, errorMessage =ex.Message};
            }
        }
        [HttpPost]
        [Route("bulk_save/{id}")]
        public async Task<IEnumerable<BuildingContact>> BulkSave(int id, BulkSave model)//Building id
        {
            var existingRecords = await _dBRepository.GetMultiple(x => x.Building_Id == id);
            var ids = new List<int>();
            if (model != null && model.Ids != null)
            {
                ids = model.Ids;
            }
            List<int> existingIds = new List<int>();
            if (existingRecords != null)
            {
                existingIds = existingRecords.Select(x => x.Contact_Id).ToList();
            }

            List<int> insertableValues = new List<int>();
            List<int> deletableValues = new List<int>();
            foreach (var item in ids)
            {
                if (!existingIds.Contains(item))
                {
                    //need to be inserted
                    insertableValues.Add(item);
                }
            }

            foreach (var item in existingIds)
            {
                if (!ids.Contains(item))
                {
                    //needs to be deleted
                    deletableValues.Add(item);
                }
            }

            //insert new values
            foreach (var item in insertableValues)
            {
                BuildingContact record = new BuildingContact();
                record.Building_Id = id;
                record.Contact_Id = item;

                await _dBRepository.Add(record);
            }

            //delete removable values
            if (deletableValues != null && deletableValues.Count > 0)
            {
                await _dBRepository.DeleteMultiple(x => x.Building_Id == id && deletableValues.Contains(x.Contact_Id));
            }

            return await _dBRepository.GetMultiple(x => x.Building_Id == id);
        }

    }
}