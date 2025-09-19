using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class BoligmappaConfigurationController : ControllerBase
    {

        private readonly IDBRepository<BoligmappaConfiguration> _commonManipulations;
        private readonly IBoligmappaAPIConfiguration _boligmappaAPIConfiguration;
        private readonly IBoligmappaServices _boligmappaServices;
        public BoligmappaConfigurationController(
            IDBRepository<BoligmappaConfiguration> commonManipulations,
            IBoligmappaAPIConfiguration boligmappaAPIConfiguration,
            IBoligmappaServices boligmappaServices)
        {
            _boligmappaAPIConfiguration = boligmappaAPIConfiguration;
            _commonManipulations = commonManipulations;
            _boligmappaServices = boligmappaServices;
        }


        [HttpPost]
        [Route("get_oauth_url")]
        public ActionResult<string> GetOAuthUrl(BoligmappaConfiguration obj)
        {
            if (obj == null) 
            {
                throw new Exception("BoligmappaConfiguration not found");
            }

            string url = $"{_boligmappaAPIConfiguration.AuthUrl}auth?client_id={_boligmappaAPIConfiguration.ClientId}&scope=openid&redirect_uri={_boligmappaAPIConfiguration.RedirectUrl}&response_type=code";
            return url;
        }

        [HttpGet]
        public async Task<ActionResult<BoligmappaConfiguration>> Get()
        {
            var obj = await _commonManipulations.GetSingle(x => x.Id != 0);
            if (obj == null)
            {
                obj = new BoligmappaConfiguration();
            }
            //if (!string.IsNullOrEmpty(obj.RefreshToken) && obj.ExpiresIn <= DateTime.Now)
            //{
            //    obj = await _boligmappaServices.GetAccessTokenFromRefreshToken(obj);
            //}
            return obj;
        }


        [HttpPost]
        public async Task<ActionResult<BoligmappaConfiguration>> Post(BoligmappaConfiguration obj)
        {
            var existingObj = await _commonManipulations.GetSingle(x => x.Id != 0);
            if (existingObj != null)
            {
                obj.Id = existingObj.Id;
            }

            obj = await _boligmappaServices.SaveTokensUsingCredentials(obj);

            obj.LastLoggedInAt = DateTime.Now;

            if (obj.Id == 0)
            {
                obj = await _commonManipulations.Add(obj);
            } 
            else
            {
                obj = await _commonManipulations.Update(obj);
            }

            
            return obj;
        }

        [HttpGet]
        [Route("read_plants")]
        public async Task<ActionResult<List<BoligmappaPlant>>> GetPlants()
        {
            return await _boligmappaServices.GetPlants();
        }

        [HttpGet]
        [Route("read_chapter_tags")]
        public async Task<ActionResult<List<BoligmappaChapterTag>>> GetChapterTags()
        {
            return await _boligmappaServices.GetChapterTags();
        }

        [HttpGet]
        [Route("read_document_types")]
        public async Task<ActionResult<List<BoligmappaRecordBasicInfo>>> GetDocumentTypes()
        {
            return await _boligmappaServices.GetDocumentTypes();
        }

        [HttpGet]
        [Route("get_rooms/{boligmappa_number}")]
        public async Task<ActionResult<List<BoligmappaRoom>>> GetDocumentTypes(string boligmappa_number)
        {
            return await _boligmappaServices.GetRooms(boligmappa_number);
        }

        [HttpGet]
        [Route("get_files/{boligmappa_number}")]
        public async Task<ActionResult<List<BoligmappaFile>>> GetFiles(string boligmappa_number)
        {
            if (string.IsNullOrEmpty(boligmappa_number))
            {
                return BadRequest("Boligmappa number is required");
            }

            var result = await _boligmappaServices.GetFiles(boligmappa_number);
            return result;
        }

        [HttpDelete]
        [Route("delete_file/{boligmappa_number}/{file_id}")]
        public async Task<ActionResult<bool>> DeleteFile(string boligmappa_number, int file_id)
        {
            if (string.IsNullOrEmpty(boligmappa_number))
            {
                return BadRequest("Boligmappa number is required");
            }

            if (file_id <= 0)
            {
                return BadRequest("Valid file ID is required");
            }

            var result = await _boligmappaServices.DeleteFile(boligmappa_number, file_id);
            
            if (!result)
            {
                return NotFound("File not found or could not be deleted");
            }

            return Ok(result);
        }

        [HttpGet]
        [Route("download_file/{file_id}")]
        public async Task<ActionResult<string>> DownloadFile(int file_id, string fileName)
        {
            try
            {

                // Download file and store in temp storage
                var tempFileName = await _boligmappaServices.DownloadFile(file_id, fileName);

                if (string.IsNullOrEmpty(tempFileName))
                {
                    return NotFound("File could not be downloaded");
                }
                
                return Path.GetFileName(tempFileName);
            }
            catch
            {
                return StatusCode(500, $"Could not download file with ID {file_id}");
            }
        }

        [HttpGet]
        [Route("search_street")]
        public async Task<ActionResult<List<BoligmappaStreet>>> SearchStreetsByName(string streetName)
        {
            var result = await _boligmappaServices.SearchStreetsByName(streetName);

            return result;
        }

        [HttpGet]
        [Route("get_addresses/{streetId}")]
        public async Task<ActionResult<List<BoligmappaAddress>>> GetAddressesByStreet(string streetId)
        {
            var result = await _boligmappaServices.GetAddressesByStreetId(streetId);

            return result;
        }


        [HttpGet]
        [Route("get_properties/{addressId}")]
        public async Task<ActionResult<List<BoligmappaProperty>>> GetPropertiesByAddress(string addressId)
        {
            var result = await _boligmappaServices.GetPropertiesByAddressId(addressId);

            return result;
        }

        [HttpGet]
        [Route("create_plant/{boligmappa_number}")]
        public async Task<ActionResult<BoligmappaProperty>> CreatePlant(string boligmappa_number)
        {
            var result = await _boligmappaServices.CreatePlant(boligmappa_number);

            return result;
        }

    }
}
