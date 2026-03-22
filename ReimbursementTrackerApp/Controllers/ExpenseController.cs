

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReimbursementTrackerApp.Interfaces;
using ReimbursementTrackerApp.Models.Common;
using ReimbursementTrackerApp.Models.DTOs;
using ReimbursementTrackerApp.Services;
using System.Security.Claims;

namespace ReimbursementTrackerApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExpenseController : ControllerBase
    {
        private readonly IExpenseService _service;

        public ExpenseController(IExpenseService service)
        {
            _service = service;
        }

        // =====================================================
        // CREATE EXPENSE
        // =====================================================
       
        [HttpPost("Create")]
        [Authorize(Roles = "Employee,Manager,Finance,Admin")]
        public async Task<IActionResult> CreateExpense([FromForm] CreateExpenseRequestDto request)
        {
            try
            {
                // -----------------------------
                // Handle uploaded files
                // -----------------------------
                var documentUrls = new List<string>();

                if (request.Documents != null)
                {
                    foreach (var file in request.Documents)
                    {
                        var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
                        var path = Path.Combine("wwwroot/uploads", fileName);

                        // Ensure uploads folder exists
                        var dir = Path.GetDirectoryName(path);
                        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                            Directory.CreateDirectory(dir);

                        using var stream = new FileStream(path, FileMode.Create);
                        await file.CopyToAsync(stream);

                        documentUrls.Add("/uploads/" + fileName); // store relative URL
                    }
                }

                // Assign uploaded file URLs to DTO
                request.DocumentUrls = documentUrls;

                // Call service; service gets userId, userName, role from JWT itself
                var expense = await _service.CreateExpense(request);

                return Ok(new
                {
                    success = true,
                    expense
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { success = false, message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Unexpected error", details = ex.Message });
            }
        }
       

        // =====================================================
        // UPDATE EXPENSE
        // =====================================================
       
        [HttpPut("{expenseId}")]
        [Authorize(Roles = "Employee,Manager,Finance,Admin")]
        public async Task<IActionResult> UpdateExpense(string expenseId, [FromForm] CreateExpenseRequestDto dto)
        {
            try
            {
                // -----------------------------
                // Handle uploaded files (if any)
                // -----------------------------
                var documentUrls = dto.DocumentUrls ?? new List<string>();

                if (dto.Documents != null)
                {
                    foreach (var file in dto.Documents)
                    {
                        var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
                        var path = Path.Combine("wwwroot/uploads", fileName);

                        // Ensure uploads folder exists
                        var dir = Path.GetDirectoryName(path);
                        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                            Directory.CreateDirectory(dir);

                        using var stream = new FileStream(path, FileMode.Create);
                        await file.CopyToAsync(stream);

                        documentUrls.Add("/uploads/" + fileName); // store relative URL
                    }
                }

                dto.DocumentUrls = documentUrls;

                // Call service; service will handle user info from JWT
                var result = await _service.UpdateExpenseSafe(expenseId, dto);

                if (!result.IsSuccess)
                    return BadRequest(new { success = false, message = result.Message });

                return Ok(new
                {
                    success = true,
                    message = result.Message,
                    updatedExpense = result.Expense
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { success = false, message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Unexpected error", details = ex.Message });
            }
        }

        // =====================================================
        // SUBMIT EXPENSE
        // =====================================================
        [HttpPost("Submit/{expenseId}")]
        [Authorize(Roles = "Employee,Manager,Finance,Admin")]
        public async Task<IActionResult> SubmitExpense(string expenseId)
        {
            try
            {
                var result = await _service.SubmitExpense(expenseId);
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
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Unexpected error", details = ex.Message });
            }
        }

        // =====================================================
        // DELETE EXPENSE
        // =====================================================
        [HttpDelete("{expenseId}")]
        [Authorize]
        public async Task<IActionResult> DeleteExpense(string expenseId)
        {
            var result = await _service.DeleteExpenseSafe(expenseId);

            if (!result.IsSuccess)
            {
                return BadRequest(new
                {
                    success = false,
                    message = result.Message
                });
            }

            return Ok(new
            {
                success = true,
                message = result.Message,
                deletedExpense = result.Expense
            });
        }

        // =====================================================
        // GET EXPENSE BY ID
        // =====================================================
        [HttpGet("{expenseId}")]
        [Authorize(Roles = "Employee,Manager,Finance,Admin")]
        public async Task<IActionResult> GetExpenseById(string expenseId)
        {
            try
            {
                var expense = await _service.GetExpenseById(expenseId);

                if (expense == null)
                    return NotFound(new { message = "Expense not found or access denied." });

                return Ok(expense);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to fetch expense", details = ex.Message });
            }
        }

        // =====================================================
        // GET ALL EXPENSES
        // =====================================================
        [HttpPost("all")]
        [Authorize(Roles = "Manager,Finance,Admin")]
        public async Task<IActionResult> GetAllExpenses([FromQuery] PaginationParams paginationParams)
        {
            try
            {
                var expenses = await _service.GetAllExpenses(paginationParams);
                return Ok(expenses);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to fetch expenses", details = ex.Message });
            }
        }
        // =====================================================
        // GET user EXPENSES
        // =====================================================


        [HttpGet("userexpenses")]
        [Authorize] // 🔒 Any authenticated user
        public async Task<IActionResult> GetMyExpenses()
        {
            var result = await _service.GetMyExpenses();
            return Ok(result);
        }

        ////employee expense
        //[HttpGet("Users")]
        //[Authorize(Roles = "Employee,Admin,Manager,Finance")]
        //public async Task<IActionResult> GetMyExpenses()
        //{
        //    var result = await _service.GetMyExpenses();
        //    return Ok(result);
        //}
    }
}