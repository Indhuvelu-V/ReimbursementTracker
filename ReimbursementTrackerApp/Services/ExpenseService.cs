

using Microsoft.AspNetCore.Http;
using ReimbursementTrackerApp.Interfaces;
using ReimbursementTrackerApp.Models;
using ReimbursementTrackerApp.Models.Common;
using ReimbursementTrackerApp.Models.DTOs;
using ReimbursementTrackerApp.Models.Enums;
using ReimbursementTrackerApp.Models.helper;
using System.Security.Claims;

namespace ReimbursementTrackerApp.Services
{
    public class ExpenseService : IExpenseService
    {
        private readonly IRepository<string, Expense> _expenseRepo;
        private readonly IRepository<string, ExpenseCategory> _categoryRepo;
        private readonly IAuditLogService _auditLogService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ExpenseService(
            IRepository<string, Expense> expenseRepo,
            IRepository<string, ExpenseCategory> categoryRepo,
            IAuditLogService auditLogService,
            IHttpContextAccessor httpContextAccessor)
        {
            _expenseRepo = expenseRepo;
            _categoryRepo = categoryRepo;
            _auditLogService = auditLogService;
            _httpContextAccessor = httpContextAccessor;
        }

        // =====================================================
        // GET USER FROM TOKEN
        // =====================================================
        private (string userId, string userName, UserRole role) GetUserFromToken()
        {
            var user = _httpContextAccessor.HttpContext?.User;

            if (user == null || user.Identity == null || !user.Identity.IsAuthenticated)
                return ("Anonymous", "Anonymous", UserRole.Employee);

            var userId = user.FindFirstValue(ClaimTypes.NameIdentifier) ?? "Unknown";
            var userName = user.FindFirstValue(ClaimTypes.Name) ?? "Unknown";
            var roleStr = user.FindFirstValue(ClaimTypes.Role) ?? "Employee";

            Enum.TryParse<UserRole>(roleStr, out var role);

            return (userId, userName, role);
        }

        // =====================================================
        // CREATE EXPENSE
        // =====================================================
        public async Task<CreateExpenseResponseDto?> CreateExpense(CreateExpenseRequestDto request)
        {
            var (userId, userName, role) = GetUserFromToken();

            var category = await _categoryRepo.GetByIdAsync(request.CategoryId);
            if (category == null)
                throw new KeyNotFoundException("Expense category not found.");

            if (request.Amount > category.MaxLimit)
                throw new InvalidOperationException($"Amount exceeds limit for {category.CategoryName}");

            var expense = new Expense
            {
                ExpenseId = Guid.NewGuid().ToString(),
                UserId = userId,
                CategoryId = category.CategoryId,
                CategoryName = category.CategoryName.ToString(),
                Amount = request.Amount,
                ExpenseDate = request.ExpenseDate,
                DocumentUrls = request.DocumentUrls ?? new List<string>(),
                Status = ExpenseStatus.Draft
            };

            await _expenseRepo.AddAsync(expense);

            await _auditLogService.CreateLog(new CreateAuditLogsRequestDto
            {
                Action = $"Created Expense {expense.ExpenseId}",
                ExpenseId = expense.ExpenseId,
                Amount = expense.Amount,
                DocumentUrls = expense.DocumentUrls,
                Date = DateTime.UtcNow
            });

            return MapToDto(expense);
        }

        // =====================================================
        // UPDATE EXPENSE
        // =====================================================
        public async Task<(bool, string, CreateExpenseResponseDto?)> UpdateExpenseSafe(
            string expenseId, CreateExpenseRequestDto dto)
        {
            var (userId, userName, role) = GetUserFromToken();

            var existingExpense = await _expenseRepo.GetByIdAsync(expenseId);
            if (existingExpense == null)
                return (false, "Expense not found.", null);

            // ✅ FIXED
            if (existingExpense.UserId != userId && role != UserRole.Admin)
                return (false, "Not authorized.", null);

            if (existingExpense.Status != ExpenseStatus.Draft &&
                existingExpense.Status != ExpenseStatus.Submitted)
                return (false, "Only Draft/Submitted allowed.", null);

            var oldAmount = existingExpense.Amount;
            var oldDocs = existingExpense.DocumentUrls ?? new List<string>();

            existingExpense.Amount = dto.Amount;
            existingExpense.CategoryId = dto.CategoryId;
            existingExpense.CategoryName = dto.CategoryName;
            existingExpense.ExpenseDate = dto.ExpenseDate;
            existingExpense.DocumentUrls = dto.DocumentUrls?.ToList() ?? new List<string>();

            await _expenseRepo.UpdateAsync(expenseId, existingExpense);

            await _auditLogService.CreateLog(new CreateAuditLogsRequestDto
            {
                Action = $"Updated Expense {expenseId}",
                ExpenseId = expenseId,
                Amount = existingExpense.Amount,
                OldAmount = oldAmount,
                DocumentUrls = existingExpense.DocumentUrls,
                OldDocumentUrls = oldDocs,
                Date = DateTime.UtcNow
            });

            return (true, "Updated successfully", MapToDto(existingExpense));
        }

        // =====================================================
        // DELETE EXPENSE
        // =====================================================
        public async Task<(bool, string, CreateExpenseResponseDto?)> DeleteExpenseSafe(string expenseId)
        {
            var (userId, userName, role) = GetUserFromToken();

            var expense = await _expenseRepo.GetByIdAsync(expenseId);
            if (expense == null)
                return (false, "Not found", null);

            // ✅ FIXED
            if (expense.UserId != userId && role != UserRole.Admin)
                return (false, "Not authorized", null);

            if (expense.Status != ExpenseStatus.Draft &&
                expense.Status != ExpenseStatus.Submitted)
                return (false, "Cannot delete after manager approved", null);

            var response = MapToDto(expense);

            await _expenseRepo.DeleteAsync(expenseId);

            await _auditLogService.CreateLog(new CreateAuditLogsRequestDto
            {
                Action = $"Deleted Expense {expenseId}",
                ExpenseId = expenseId,
                Amount = expense.Amount,
                DocumentUrls = expense.DocumentUrls,
                Date = DateTime.UtcNow
            });

            return (true, "Deleted successfully", response);
        }

        // =====================================================
        // GET BY ID
        // =====================================================
        public async Task<CreateExpenseResponseDto?> GetExpenseById(string expenseId)
        {
            var (userId, userName, role) = GetUserFromToken();

            var expense = await _expenseRepo.GetByIdAsync(expenseId);
            if (expense == null) return null;

            // ✅ FIXED
            if (role == UserRole.Employee && expense.UserId != userId)
                return null;

            return MapToDto(expense);
        }

        // =====================================================
        // GET ALL
        // =====================================================
        public async Task<PagedResponse<CreateExpenseResponseDto>> GetAllExpenses(PaginationParams paginationParams)
        {
            var (userId, userName, role) = GetUserFromToken();

            var expenses = await _expenseRepo.GetAllAsync() ?? new List<Expense>();

            var query = expenses.AsQueryable();

            // ✅ FIXED
            if (role == UserRole.Employee)
                query = query.Where(e => e.UserId == userId);

            var total = query.Count();

            var data = query
                .Skip((paginationParams.PageNumber - 1) * paginationParams.PageSize)
                .Take(paginationParams.PageSize)
                .Select(MapToDto)
                .ToList();

            return new PagedResponse<CreateExpenseResponseDto>(
                data, total, paginationParams.PageNumber, paginationParams.PageSize);
        }

        //// =====================================================
        //// GET MY EXPENSES (User)
        //// =====================================================

        public async Task<List<CreateExpenseResponseDto>> GetMyExpenses()
        {
            var (userId, userName, role) = GetUserFromToken();

            // ✅ No role restriction — every logged-in user can access THEIR data only
            var expenses = await _expenseRepo.GetAllAsync() ?? new List<Expense>();

            return expenses
                .Where(e => e.UserId == userId) // 🔒 user-level filtering
                .Select(MapToDto)
                .ToList();
        }

        /// <param name="expenseId"></param>
        /// <returns></returns>
        /// <exception cref="KeyNotFoundException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        //public async Task<List<CreateExpenseResponseDto>> GetMyExpenses()
        //{
        //    var (userId, userName, role) = GetUserFromToken();

        //    // 🔒 Only Employee should use this
        //    if (role != UserRole.Employee)
        //        throw new UnauthorizedAccessException("Only employees can access their expenses.");

        //    var expenses = await _expenseRepo.GetAllAsync() ?? new List<Expense>();

        //    return expenses
        //        .Where(e => e.UserId == userId)
        //        .Select(MapToDto)
        //        .ToList();
        //}

        // =====================================================
        // SUBMIT
        // =====================================================
        public async Task<CreateExpenseResponseDto?> SubmitExpense(string expenseId)
        {
            var expense = await _expenseRepo.GetByIdAsync(expenseId);

            if (expense == null)
                throw new KeyNotFoundException("Expense not found.");

            if (expense.Status != ExpenseStatus.Draft)
                throw new InvalidOperationException("Only Draft allowed");

            expense.Status = ExpenseStatus.Submitted;

            await _expenseRepo.UpdateAsync(expenseId, expense);

            return MapToDto(expense);
        }
     
        // =====================================================
        // MAP
        // =====================================================
        //CanEdit = e.Status == ExpenseStatus.Draft
        private CreateExpenseResponseDto MapToDto(Expense e)
        {
            var (userId, _, role) = GetUserFromToken();

            return new CreateExpenseResponseDto
            {
                ExpenseId = e.ExpenseId ?? "",
                CategoryId = e.CategoryId ?? "",
                CategoryName = e.Category?.CategoryName.ToString() ?? e.CategoryName,
                Amount = e.Amount,
                AmountInRupees = CurrencyHelper.FormatRupees(e.Amount),
                ExpenseDate = e.ExpenseDate.ToString("dd-MM-yyyy"),
                Status = e.Status.ToString(),
                DocumentUrls = e.DocumentUrls ?? new List<string>(),

                // ✅ FIXED LOGIC
                CanEdit = (e.UserId == userId || role == UserRole.Admin) &&
                          (e.Status == ExpenseStatus.Draft || e.Status == ExpenseStatus.Submitted)
            };
        }
    }
}
