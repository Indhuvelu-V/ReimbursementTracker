

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReimbursementTrackerApp.Interfaces;
using ReimbursementTrackerApp.Models.Common;
using ReimbursementTrackerApp.Models.DTOs;
using System;
using System.Threading.Tasks;

namespace ReimbursementTrackerApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuditLogsController : ControllerBase
    {
        private readonly IAuditLogService _auditLogService;

        public AuditLogsController(IAuditLogService auditLogService)
        {
            _auditLogService = auditLogService;
        }

      
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreateLog(CreateAuditLogsRequestDto request)
        {
            try
            {
                var result = await _auditLogService.CreateLog(request);
                return Ok(result);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to create audit log.", details = ex.Message });
            }
        }

       
        [HttpPost("paged")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetPagedLogs([FromBody] PaginationParams paginationParams)
        {
            try
            {
                var result = await _auditLogService.GetAllLogs(paginationParams);
                return Ok(result);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to fetch audit logs.", details = ex.Message });
            }
        }

        
        [HttpDelete("{logId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteLog(string logId)
        {
            try
            {
                var result = await _auditLogService.DeleteLog(logId);
                if (!result)
                    return NotFound(new { message = "Audit log not found." });

                return Ok(new { message = "Audit log deleted successfully", success = true });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error deleting audit log.", details = ex.Message });
            }
        }
    }
}