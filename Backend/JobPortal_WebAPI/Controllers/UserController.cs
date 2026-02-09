using JobPortal_WebAPI.DTOs;
using JobPortal_WebAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace JobPortal_WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly ILogger<UserController> _logger;

        public UserController(IUserService userService, ILogger<UserController> logger)
        {
            _userService = userService;
            _logger = logger;
        }

        [HttpPost("CreateUser")]
        public async Task<IActionResult> RegisterUser([FromBody] CreateUserDto userDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _userService.CreateUserAsync(userDto);
            return CreatedAtAction(nameof(RegisterUser), new { id = result.Id }, result);
        }
    }
}