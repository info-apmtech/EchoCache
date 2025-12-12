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
        [HttpGet("GetUsersById/{id}")]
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
        [HttpGet("GetAutoAttendants")]
        public async Task<IActionResult> GetAutoAttendants()
        {
            try
            {
                var result = await _tataAuthService.GetAutoAttendantsAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        [HttpGet("GetAutoAttendant/{id}")]
        public async Task<IActionResult> GetAutoAttendant(string id)
        {
            try
            {
                var result = await _tataAuthService.GetAutoAttendantByIdAsync(id);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        [HttpGet("GetCallRecords")]
        public async Task<IActionResult> GetCallRecords()
        {
            try
            {
                var records = await _tataAuthService.GetCallRecordsAsync();
                return Ok(records);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        [HttpGet("GetAllSystemRecordings")]
        public async Task<IActionResult> GetRecordings()
        {
            try
            {
                var data = await _tataAuthService.GetSystemRecordingsAsync();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("GetLiveCalls")]
        public async Task<IActionResult> GetLiveCalls()
        {
            try
            {
                var calls = await _tataAuthService.GetLiveCallsAsync();
                return Ok(calls);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        [HttpGet("GetCallNotes/{clientNumber}")]
        public async Task<IActionResult> GetCallNotes(string clientNumber)
        {
            try
            {
                var notes = await _tataAuthService.GetCallNotesAsync(clientNumber);
                return Ok(notes);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }


    }
}
