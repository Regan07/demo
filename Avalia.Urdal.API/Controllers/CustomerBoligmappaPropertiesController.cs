using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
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
    public class CustomerBoligmappaPropertiesController : ControllerBase
    {
        private readonly IDBRepository<CustomerBoligmappaProperty> _dBRepository;
        private readonly IDBRepository<Customer> _customersRepository;
        private readonly IBoligmappaServices _boligmappaServices;

        public CustomerBoligmappaPropertiesController(
            IDBRepository<CustomerBoligmappaProperty> dBRepository,
            IDBRepository<Customer> customersRepository,
            IBoligmappaServices boligmappaServices)
        {
            _dBRepository = dBRepository;
            _customersRepository = customersRepository;
            _boligmappaServices = boligmappaServices;
        }


        [HttpGet("get_related_properties/{customerId}")]
        public async Task<ActionResult<IList<BoligmappaPlant>>> GetByCustomerId(int customerId)
        {
            var customerProperties = await _dBRepository.GetMultiple(x => x.CustomerId == customerId);
            var relatePlants = new List<BoligmappaPlant>();

            if (customerProperties != null && customerProperties.Any())
            {
                // Get the related plants for the customer properties
                var plants = await _boligmappaServices.GetPlants();
                var boligmappaNumbers = customerProperties.Select(cp => cp.BoligmappaNumber).ToList();

                relatePlants = plants.Where(p => boligmappaNumbers.Contains(p.boligmappaNumber)).ToList();
            }

            return relatePlants;
        }

        [HttpPost("relate_property/{customerId}/{boligmappaNumber}")]
        public async Task<ActionResult<bool>> CreateRelation(int customerId, string boligmappaNumber)
        {
            // Validate that customer exists
            var customer = await _customersRepository.GetById(customerId);
            if (customer == null)
            {
                return BadRequest("Customer not found");
            }

            // Check if the relationship already exists
            var existing = await _dBRepository.GetAll();
            var existingRelation = existing.FirstOrDefault(x => x.CustomerId == customerId && x.BoligmappaNumber == boligmappaNumber);

            if (existingRelation != null)
            {
                return Conflict("This customer is already related to this Boligmappa property");
            }

            var newRelation = new CustomerBoligmappaProperty
            {
                CustomerId = customerId,
                BoligmappaNumber = boligmappaNumber,
                CreatedAt = DateTime.UtcNow
            };

            var result = await _dBRepository.Add(newRelation);
            return true;
        }
        
        

        [HttpDelete("remove_property/{customerId}/{boligmappaNumber}")]
        public async Task<ActionResult<bool>> Delete(int customerId, string boligmappaNumber)
        {
            var obj = await _dBRepository.GetSingle(x => x.CustomerId == customerId && x.BoligmappaNumber == boligmappaNumber);
            if (obj != null)
            {
                return await _dBRepository.Delete(obj);
            }
            else
            {
                return NotFound("Relation between customer and Boligmappa property not found");
            }
        }

    }
}