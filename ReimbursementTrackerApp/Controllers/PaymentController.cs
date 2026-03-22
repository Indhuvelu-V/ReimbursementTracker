
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using ReimbursementTrackerApp.Interfaces;
//using ReimbursementTrackerApp.Models.Common;
//using ReimbursementTrackerApp.Models.DTOs;
//using System.Security.Claims;

//namespace ReimbursementTrackerApp.Controllers
//{
//    [ApiController]
//    [Route("api/[controller]")]
//    public class PaymentController : ControllerBase
//    {
//        private readonly IPaymentService _service;

//        public PaymentController(IPaymentService service)
//        {
//            _service = service;
//        }

//        // =====================================================
//        // 🔹 Complete Payment (Finance Only)
//        // =====================================================

//        [HttpPost("CompletePayment/{expenseId}")]
//        [Authorize(Roles = "Finance")]
//        public async Task<IActionResult> CompletePayment(string expenseId, [FromBody] CompletePaymentRequestDto request)
//        {
//            try
//            {
//                //var financeUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
//                var result = await _service.CompletePayment(expenseId, request.ReferenceNo, request.PaymentMode);
//                return Ok(new { success = true, payment = result });
//            }
//            catch (KeyNotFoundException ex)
//            {
//                return NotFound(new { success = false, message = ex.Message });
//            }
//            catch (InvalidOperationException ex)
//            {
//                return BadRequest(new { success = false, message = ex.Message });
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, new { success = false, message = "Unexpected error while completing payment.", details = ex.Message });
//            }
//        }

//        // =====================================================
//        // 🔹 Get Payment by ExpenseId
//        // =====================================================
//        [HttpGet("{expenseId}")]
//        [Authorize(Roles = "Employee,Finance,Admin,Manager")]
//        public async Task<IActionResult> GetPaymentByExpenseId(string expenseId)
//        {
//            try
//            {
//                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
//                var role = User.FindFirstValue(ClaimTypes.Role);

//                var payment = await _service.GetPaymentByExpenseId(expenseId, userId, role);

//                if (payment == null)
//                    return NotFound(new { message = "Payment not found or access denied." });

//                return Ok(payment);
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, new { message = "Failed to fetch payment.", details = ex.Message });
//            }
//        }

//        // =====================================================
//        // 🔹 Get All Payments (Admin/Finance)
//        // =====================================================
//        [HttpPost]
//        [Authorize(Roles = "Finance,Admin")]

//        public async Task<IActionResult> GetAllPayments([FromQuery] PaginationParams paginationParams)
//        {
//            try
//            {
//                var payments = await _service.GetAllPayments(paginationParams);
//                return Ok(payments);
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, new { message = "Failed to fetch payments.", details = ex.Message });
//            }
//        }
//    }
//}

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
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService _service;

        public PaymentController(IPaymentService service)
        {
            _service = service;
        }

        // =====================================================
        // 🔹 Complete Payment (Finance Only)
        // =====================================================
        [HttpPost("CompletePayment/{expenseId}")]
        [Authorize(Roles = "Finance")]
        public async Task<IActionResult> CompletePayment(string expenseId, [FromBody] CompletePaymentRequestDto request)
        {
            try
            {
                var result = await _service.CompletePayment(expenseId, request.ReferenceNo, request.PaymentMode);
                return Ok(new { success = true, payment = result });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { success = false, message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Unexpected error while completing payment.", details = ex.Message });
            }
        }

        // =====================================================
        // 🔹 Get Payment by ExpenseId
        // =====================================================
        [HttpGet("{expenseId}")]
        [Authorize(Roles = "Employee,Finance,Admin,Manager")]
        public async Task<IActionResult> GetPaymentByExpenseId(string expenseId)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var role = User.FindFirstValue(ClaimTypes.Role);

                var payment = await _service.GetPaymentByExpenseId(expenseId, userId, role!);

                if (payment == null)
                    return NotFound(new { message = "Payment not found or access denied." });

                return Ok(payment);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to fetch payment.", details = ex.Message });
            }
        }

        // =====================================================
        // 🔹 Get All Payments (Admin/Finance) with Pagination
        // =====================================================
        [HttpPost]
        [Authorize(Roles = "Finance,Admin")]
        public async Task<IActionResult> GetAllPayments([FromQuery] PaginationParams paginationParams)
        {
            try
            {
                var payments = await _service.GetAllPayments(paginationParams);
                return Ok(payments);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to fetch payments.", details = ex.Message });
            }
        }
    }
}