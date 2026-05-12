using E_CommerceWebSite.Application.Interface;
using E_CommerceWebsite.Core.Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace E_CommerceWebsite.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var users = await _userService.GetAllUsersAsync();
            return Ok(users);
        }

        // GET: api/user/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var users = await _userService.GetUserByIdAsync(id);
            return Ok(users);
        }

        // GET: api/user/email/test@gmail.com
        [HttpGet("email/{email}")]
        public async Task<IActionResult> GetByEmail(string email)
        {
            var users = await _userService.GetUserByEmailAsync(email);
            return Ok(users);
        }

        // POST: api/user
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] User user)
        {
            await _userService.AddUserAsync(user);
            return Ok("User created successfully");
        }

        // PUT: api/user
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] User user)
        {
            await _userService.UpdateUserAsync(user);
            return Ok("User updated successfully");
        }

        // DELETE: api/user/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _userService.DeleteUserAsync(id);
            return Ok("User deleted successfully");
        }
    }
}