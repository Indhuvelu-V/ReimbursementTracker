

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReimbursementTrackerApp.Interfaces;
using ReimbursementTrackerApp.Models.Common;
using ReimbursementTrackerApp.Models.DTOs;
using System.Security.Claims;

namespace ReimbursementTrackerApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        // =====================================================
        // 🔹 1️⃣ REGISTER USER (Anyone)
        // =====================================================
        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody]CreateUserRequestDto request)
        {
            try
            {
                var result = await _userService.CreateUser(request);
                if (result == null)
                    return BadRequest("User already exists or duplicate insertion");

                return Ok(result);
            }
            catch (Exception ex)
            {
                // Log exception here if needed
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // =====================================================
        // 🔹 2️⃣ GET USER BY ID (Any authenticated user)
        // =====================================================
        [Authorize]
        [HttpGet("{userId}")]
        public async Task<IActionResult> GetUserById(string userId)
        {
            try
            {
                var result = await _userService.GetUserById(userId);
                if (result == null)
                    return NotFound("User not found");

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // =====================================================
        // 🔹 3️⃣ GET ALL USERS (Admin Only)
        // =====================================================
        [Authorize(Roles = "Admin")]
        [HttpPost("allusers")]
        public async Task<IActionResult> GetAllUsers([FromQuery] PaginationParams paginationParams)
        {
            var users = await _userService.GetAllUsers(paginationParams);
            return Ok(users);
        }
       ////EmployeeDashboard dashboard
       // [HttpGet("dashboard")]
       // [Authorize(Roles = "Employee")]
       // public async Task<IActionResult> GetDashboard()
       // {
            
       //     var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

       //     if (string.IsNullOrWhiteSpace(userId))
       //         return Unauthorized();

       //     var result = await _userService.GetEmployeeDashboard(userId);

       //     if (result == null)
       //         return NotFound("User not found");

       //     return Ok(result);
       // }
    }
}
