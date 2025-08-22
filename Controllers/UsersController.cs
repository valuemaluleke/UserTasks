using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UsersTasksApi.DTOs;
using UsersTasksApi.Models;
using UsersTasksApi.Repositories.Interfaces;

namespace UsersTasksApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly IUserRepository _users;

        public UsersController(IUserRepository users)
        {
            _users = users;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserDto>>> GetAll()
        {
            var list = await _users.GetAllAsync();
            return Ok(list.Select(u => new UserDto { Id = u.Id, Username = u.Username, Email = u.Email }));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<UserDto>> Get(int id)
        {
            var user = await _users.GetByIdAsync(id);
            if (user == null) return NotFound();
            return Ok(new UserDto { Id = user.Id, Username = user.Username, Email = user.Email });
        }

        [HttpPost]
        public async Task<ActionResult<UserDto>> Create([FromBody] RegisterRequest request)
        {
            var existing = await _users.GetByUsernameAsync(request.Username) ?? await _users.GetByEmailAsync(request.Email);
            if (existing != null) return Conflict("Username or email already exists.");

            var user = new User
            {
                Username = request.Username,
                Email = request.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password)
            };
            await _users.AddAsync(user);

            return CreatedAtAction(nameof(Get), new { id = user.Id }, new UserDto { Id = user.Id, Username = user.Username, Email = user.Email });
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] RegisterRequest request)
        {
            var user = await _users.GetByIdAsync(id);
            if (user == null) return NotFound();

            user.Username = request.Username;
            user.Email = request.Email;
            if (!string.IsNullOrWhiteSpace(request.Password))
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

            await _users.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _users.GetByIdAsync(id);
            if (user == null) return NotFound();
            await _users.DeleteAsync(user);
            return NoContent();
        }
    }
}
