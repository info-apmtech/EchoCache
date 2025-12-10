using Domain.Entities;
using Domain.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EchoCacheAPIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TataAuthAPIController : ControllerBase
    {
        private readonly ITataAuthService _tataAuthService;

        public TataAuthAPIController(ITataAuthService tataAuthService)
        {
            _tataAuthService = tataAuthService;
        }

        [HttpPost("login")]
        //[ProducesResponseType(typeof(TataLoginResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> Login([FromBody] TataLoginRequest request)
        {
            var result = await _tataAuthService.LoginAsync(request);
            return Ok(result);
        }

        [HttpPost("generateToken")]
        //[ProducesResponseType(typeof(TataLoginResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> TokenGeneration()
        {
            var result = await _tataAuthService.GenerateTokenAsync();
            return Ok(result);
        }
        // Get single user by ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(string id)
        {
            try
            {
                var user = await _tataAuthService.GetUserByIdAsync(id);
                return Ok(user);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        // Get all users
        [HttpGet("GetAllUsers")]
        public async Task<IActionResult> GetUsers()
        {
            try
            {
                var users = await _tataAuthService.GetUsersAsync();
                return Ok(users);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
