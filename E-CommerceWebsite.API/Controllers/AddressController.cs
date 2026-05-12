using E_CommerceWebsite.Core.Domain.Models;
using E_CommerceWebSite.Application.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_CommerceWebsite.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AddressController : ControllerBase
    {
        private readonly IAddressService _service;

        public AddressController(IAddressService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var addresses = await _service.GetAllAddresses();
            return Ok(addresses);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var address = await _service.GetAddressById(id);
            return Ok(address);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Address address)
        {
            await _service.AddAddress(address);
            return Ok(address);
        }

        [HttpPut]
        public async Task<IActionResult> Update(Address address)
        {
            await _service.UpdateAddress(address);
            return Ok(address);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAddress(id);
            return Ok("Address Deleted");
        }
    }
}
