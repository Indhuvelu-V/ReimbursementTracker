

//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using ReimbursementTrackerApp.Interfaces;
//using ReimbursementTrackerApp.Models.DTOs;
//using System.Security.Claims;

//namespace ReimbursementTrackerApp.Controllers
//{
//    [ApiController]
//    [Route("api/[controller]")]
//    public class NotificationController : ControllerBase
//    {
//        private readonly INotificationService _service;

//        public NotificationController(INotificationService service)
//        {
//            _service = service;
//        }

//        // =====================================================
//        // 🔹 1️⃣ MANAGER: CREATE NOTIFICATION
//        // =====================================================
//        [HttpPost("manager")]
//        [Authorize(Roles = "Manager")]
//        public async Task<IActionResult> CreateNotification([FromBody] CreateNotificationRequestDto request)
//        {
//            //if (!ModelState.IsValid)
//            //    return BadRequest(ModelState);

//            try
//            {
//                var result = await _service.CreateNotification(request);
//                return Ok(result);
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, new
//                {
//                    message = "Failed to create notification.",
//                    details = ex.Message
//                });
//            }
//        }

//        // =====================================================
//        // 🔹 2️⃣ EMPLOYEE: GET MY NOTIFICATIONS
//        // =====================================================
//        [HttpGet("employee")]
//        [Authorize(Roles = "Employee")]
//        public async Task<IActionResult> GetMyNotifications()
//        {
//            try
//            {
//                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
//                if (string.IsNullOrEmpty(userId))
//                    return Unauthorized("User ID not found in token.");

//                var result = await _service.GetNotificationsByUser(userId);
//                return Ok(result);
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, new
//                {
//                    message = "Failed to fetch notifications.",
//                    details = ex.Message
//                });
//            }
//        }

//        // =====================================================
//        // 🔹 3️⃣ EMPLOYEE: REPLY TO NOTIFICATION
//        // =====================================================
//        [HttpPost("employee/reply")]
//        [Authorize(Roles = "Employee")]
//        public async Task<IActionResult> ReplyNotification([FromBody] ReplyNotificationRequestDto request)
//        {
//            try
//            {
//                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
//                if (string.IsNullOrEmpty(userId))
//                    return Unauthorized("User ID not found in token.");

//                var result = await _service.ReplyNotification(request, userId);

//                if (result == null)
//                    return NotFound("Notification not found or cannot reply to this notification.");

//                return Ok(result);
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, new
//                {
//                    message = "Failed to reply to notification.",
//                    details = ex.Message
//                });
//            }
//        }

//        // =====================================================
//        // 🔹 4️⃣ OPTIONAL: MARK NOTIFICATION AS READ
//        // =====================================================
//        [HttpPost("employee/read/{notificationId}")]
//        [Authorize(Roles = "Employee")]
//        public async Task<IActionResult> MarkAsRead(string notificationId)
//        {
//            try
//            {
//                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
//                if (string.IsNullOrEmpty(userId))
//                    return Unauthorized("User ID not found in token.");

//                var notification = await _service.ReplyNotification(new ReplyNotificationRequestDto
//                {
//                    NotificationId = notificationId,
//                    Reply = null // no reply, just mark as read
//                }, userId);

//                if (notification == null)
//                    return NotFound("Notification not found.");

//                notification.ReadStatus = "Read";
//                return Ok(notification);
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, new
//                {
//                    message = "Failed to mark notification as read.",
//                    details = ex.Message
//                });
//            }
//        }
//    }
//}
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReimbursementTrackerApp.Interfaces;
using ReimbursementTrackerApp.Models.DTOs;
using System.Security.Claims;

namespace ReimbursementTrackerApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NotificationController : ControllerBase
    {
        private readonly INotificationService _service;

        public NotificationController(INotificationService service)
        {
            _service = service;
        }

        // =====================================================
        // 1️⃣ MANAGER: CREATE NOTIFICATION (manual message to employee)
        // POST /api/Notification/manager
        // =====================================================
        [HttpPost("AllUsersCreate")]
        [Authorize(Roles = "Manager,Finance,Admin,Employee")]
        public async Task<IActionResult> CreateNotification([FromBody] CreateNotificationRequestDto request)
        {
            try
            {
                var result = await _service.CreateNotification(request);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to create notification.", details = ex.Message });
            }
        }

        // =====================================================
        // 2️⃣ GET MY NOTIFICATIONS (Employee + Manager)
        // GET /api/Notification/my
        // Used by the bell component (polls every 15s) and notifications page.
        // ✅ Changed: added Manager to Authorize so the bell works for both roles.
        // =====================================================
        [HttpGet("GetMyNotifications")]
        [Authorize(Roles = "Employee,Manager,Admin,Finance")]
        public async Task<IActionResult> GetMyNotifications()
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized(new { message = "User ID not found in token." });

                var result = await _service.GetNotificationsByUser(userId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to fetch notifications.", details = ex.Message });
            }
        }

        // Backward-compatible alias — keeps old route working
        // GET /api/Notification/employee
        [HttpGet("GetUsersNotifications")]
        [Authorize(Roles = "Manager,Finance,Admin,Employee")]
        public async Task<IActionResult> GetMyNotificationsLegacy()
            => await GetMyNotifications();

        // =====================================================
        // 3️⃣ EMPLOYEE: REPLY TO NOTIFICATION
        // POST /api/Notification/employee/reply
        // Only works for Manager-sent notifications (SenderRole == "Manager").
        // =====================================================
        [HttpPost("Users/reply")]
        [Authorize(Roles ="Manager,Finance,Admin,Employee")]
        public async Task<IActionResult> ReplyNotification([FromBody] ReplyNotificationRequestDto request)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized(new { message = "User ID not found in token." });

                var result = await _service.ReplyNotification(request, userId);

                if (result == null)
                    return NotFound(new { message = "Notification not found or replies are not allowed for this notification." });

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to reply to notification.", details = ex.Message });
            }
        }

        // =====================================================
        // 4️⃣ MARK NOTIFICATION AS READ  ✅ FIXED
        // POST /api/Notification/employee/read/{notificationId}
        //
        // WHAT WAS WRONG BEFORE:
        //   - Called ReplyNotification(Reply = null) which returned null (blocked by SenderRole check)
        //   - Set notification.ReadStatus = "Read" on the returned DTO object — never saved to DB
        //
        // WHAT IS FIXED:
        //   - Calls the new dedicated MarkAsRead service method
        //   - Correctly updates the DB entity and saves
        // =====================================================
        [HttpPost("Users/read/{notificationId}")]
        [Authorize(Roles = "Employee,Manager,Finance,Admin")]
        public async Task<IActionResult> MarkAsRead(string notificationId)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized(new { message = "User ID not found in token." });

                var result = await _service.MarkAsRead(notificationId, userId);

                if (result == null)
                    return NotFound(new { message = "Notification not found." });

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to mark notification as read.", details = ex.Message });
            }
        }
    }
}
