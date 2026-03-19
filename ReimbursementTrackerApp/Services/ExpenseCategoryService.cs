
using ReimbursementTrackerApp.Data;
using ReimbursementTrackerApp.Interfaces;
using ReimbursementTrackerApp.Models;
using ReimbursementTrackerApp.Models.DTOs;
using ReimbursementTrackerApp.Models.Enums;

namespace ReimbursementTrackerApp.Services
{
    public class ExpenseCategoryService : IExpenseCategoryService
    {
        private readonly IRepository<string, ExpenseCategory> _repository;
        private readonly IAuditLogService _auditLogService;

        public ExpenseCategoryService(
            IRepository<string, ExpenseCategory> repository,
            IAuditLogService auditLogService)
        {
            _repository = repository;
            _auditLogService = auditLogService;
        }

        // Update the MaxLimit of an existing category
        public async Task<CreateExpenseCategoryResponseDto> UpdateCategoryLimit(CreateExpenseCategoryRequestDto request)
        {
            var categories = await _repository.GetAllAsync();
            var category = categories?.FirstOrDefault(c => c.CategoryName == request.CategoryName);

            if (category == null)
                throw new KeyNotFoundException("Category not found.");

            if (request.MaxLimit <= 0)
                throw new ArgumentException("MaxLimit must be greater than zero.");

            var oldMaxLimit = category.MaxLimit;
            category.MaxLimit = request.MaxLimit;

            await _repository.UpdateAsync(category.CategoryId, category);

            // Audit log
            await _auditLogService.CreateLog(new CreateAuditLogsRequestDto
            {
                Action = $"Updated Expense Category '{category.CategoryName}'",
                CategoryId = category.CategoryId,
                MaxLimit = category.MaxLimit,
                OldMaxLimit = oldMaxLimit
            });

            return new CreateExpenseCategoryResponseDto
            {
                CategoryId = category.CategoryId,
                CategoryName = category.CategoryName,
                MaxLimit = category.MaxLimit
            };
        }

        // Get all categories
        public async Task<List<CreateExpenseCategoryResponseDto>> GetAllCategories()
        {
            var categories = await _repository.GetAllAsync();

            // Audit log
            await _auditLogService.CreateLog(new CreateAuditLogsRequestDto
            {
                Action = "Fetched all expense categories"
            });

            return categories?.Select(c => new CreateExpenseCategoryResponseDto
            {
                CategoryId = c.CategoryId,
                CategoryName = c.CategoryName,
                MaxLimit = c.MaxLimit
            }).ToList() ?? new List<CreateExpenseCategoryResponseDto>();
        }

        // Get single category by type
        public async Task<CreateExpenseCategoryResponseDto> GetCategoryByType(ExpenseCategoryType categoryType)
        {
            var categories = await _repository.GetAllAsync();
            var category = categories?.FirstOrDefault(c => c.CategoryName == categoryType);

            if (category == null)
                throw new KeyNotFoundException("Category not found.");

            // Audit log
            await _auditLogService.CreateLog(new CreateAuditLogsRequestDto
            {
                Action = $"Fetched expense category by type '{categoryType}'",
                CategoryId = category.CategoryId,
                MaxLimit = category.MaxLimit
            });

            return new CreateExpenseCategoryResponseDto
            {
                CategoryId = category.CategoryId,
                CategoryName = category.CategoryName,
                MaxLimit = category.MaxLimit
            };
        }
    }
}