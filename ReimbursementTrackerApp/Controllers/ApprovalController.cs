
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReimbursementTrackerApp.Interfaces;
using ReimbursementTrackerApp.Models.Common;
using ReimbursementTrackerApp.Models.DTOs;

namespace ReimbursementTrackerApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ApprovalController : ControllerBase
    {
        private readonly IApprovalService _approvalService;

        public ApprovalController(IApprovalService approvalService)
        {
            _approvalService = approvalService;
        }

        // ======================================================
        // 1️⃣ Manager Approval / Rejection
        // ======================================================
        [HttpPost("manager")]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> ManagerApproval([FromBody] CreateApprovalRequestDto request)
        {
            try
            {
                var result = await _approvalService.ManagerApproval(request);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An unexpected error occurred.", details = ex.Message });
            }
        }

        // ======================================================
        // 2️⃣ Finance Approval (Payment)
        // ======================================================
        //[HttpPost("finance")]
        //[Authorize(Roles = "Finance")]
        //public async Task<IActionResult> FinanceApproval([FromQuery] string expenseId, [FromQuery] string financeId)
        //{
        //    try
        //    {
        //        var result = await _approvalService.FinanceApproval(expenseId, financeId);
        //        return Ok(result);
        //    }
        //    catch (KeyNotFoundException ex)
        //    {
        //        return NotFound(new { message = ex.Message });
        //    }
        //    catch (InvalidOperationException ex)
        //    {
        //        return BadRequest(new { message = ex.Message });
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new { message = "An unexpected error occurred.", details = ex.Message });
        //    }
        //}

        // ======================================================
        // 3️⃣ Admin View All Approvals
        // ======================================================
        [HttpGet("all")]
        [Authorize(Roles = "Admin")]
     
        public async Task<IActionResult> GetAllApprovals([FromQuery] PaginationParams paginationParams)
        {
            try
            {
               
                var approvals = await _approvalService.GetAllApprovals(paginationParams);
                return Ok(approvals);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An unexpected error occurred.", details = ex.Message });
            }
        }
    }
}