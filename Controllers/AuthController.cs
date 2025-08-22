using BCrypt.Net;
using Microsoft.AspNetCore.Mvc;
using UsersTasksApi.DTOs;
using UsersTasksApi.Models;
using UsersTasksApi.Repositories.Interfaces;
using UsersTasksApi.Services;

namespace UsersTasksApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUserRepository _users;
        private readonly TokenService _tokens;

        public AuthController(IUserRepository users, TokenService tokens)
        {
            _users = users;
            _tokens = tokens;
        }

        /// <summary>
        /// Register a new user (no auth required).
        /// </summary>
        [HttpPost("register")]
        public async Task<ActionResult<UserDto>> Register([FromBody] RegisterRequest request)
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

            return Ok(new UserDto { Id = user.Id, Username = user.Username, Email = user.Email });
        }

        /// <summary>
        /// Obtain a JWT token.
        /// </summary>
        [HttpPost("login")]
        public async Task<ActionResult<object>> Login([FromBody] LoginRequest request)
        {
            User? user = await _users.GetByUsernameAsync(request.UsernameOrEmail) 
                      ?? await _users.GetByEmailAsync(request.UsernameOrEmail);

            if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
                return Unauthorized("Invalid credentials.");

            var token = _tokens.CreateToken(user);
            return Ok(new { token });
        }
    }
}
