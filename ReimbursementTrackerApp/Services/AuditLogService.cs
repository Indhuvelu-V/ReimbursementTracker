

using ReimbursementTrackerApp.Interfaces;
using ReimbursementTrackerApp.Models;
using ReimbursementTrackerApp.Models.Common;
using ReimbursementTrackerApp.Models.DTOs;
using ReimbursementTrackerApp.Models.Enums;
using System.Security.Claims;

namespace ReimbursementTrackerApp.Services
{
    public class AuditLogService : IAuditLogService
    {
        private readonly IRepository<string, AuditLog> _auditLogRepo;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuditLogService(IRepository<string, AuditLog> auditLogRepo, IHttpContextAccessor httpContextAccessor)
        {
            _auditLogRepo = auditLogRepo;
            _httpContextAccessor = httpContextAccessor;
        }

        // Extract user info from JWT token
        private (string userId, string userName, UserRole role) GetUserFromToken()
        {
            var user = _httpContextAccessor.HttpContext?.User;
            if (user == null)
                throw new UnauthorizedAccessException("User not authenticated.");

            var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
            var userName = user.FindFirstValue(ClaimTypes.Name);
            var roleStr = user.FindFirstValue(ClaimTypes.Role);

            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(userName) || string.IsNullOrEmpty(roleStr))
                throw new UnauthorizedAccessException("Invalid token.");

            if (!Enum.TryParse<UserRole>(roleStr, out var role))
                throw new UnauthorizedAccessException("Invalid role in token.");

            return (userId, userName, role);
        }

        // Create a new audit log
        public async Task<CreateAuditLogsResponseDto> CreateLog(CreateAuditLogsRequestDto request)
        {
            var (userId, userName, role) = GetUserFromToken();

            var log = new AuditLog
            {
                LogId = Guid.NewGuid().ToString(),
                UserId = userId,
                UserName = userName,
                Role = role,
                Action = request.Action,
                ExpenseId = request.ExpenseId,
                Amount = request.Amount,
                OldAmount = request.OldAmount,
                DocumentUrls = request.DocumentUrls ?? new List<string>(),
                OldDocumentUrls = request.OldDocumentUrls ?? new List<string>(),
                Date = request.Date
            };

            await _auditLogRepo.AddAsync(log);

            return new CreateAuditLogsResponseDto
            {
                LogId = log.LogId,
                UserId = log.UserId,
                UserName = log.UserName,
                Role = log.Role,
                Action = log.Action,
                ExpenseId = log.ExpenseId,
                Amount = log.Amount,
                OldAmount = log.OldAmount,
                DocumentUrls = log.DocumentUrls,
                OldDocumentUrls = log.OldDocumentUrls,
                Date = log.Date,
                Description = $"Action performed: {log.Action}"
            };
        }

        // Get paged logs
        public async Task<PagedResponse<CreateAuditLogsResponseDto>> GetAllLogs(PaginationParams paginationParams)
        {
            var allLogs = await _auditLogRepo.GetAllAsync();
            var totalRecords = allLogs?.Count() ?? 0;

            var logs = allLogs?
                .OrderByDescending(l => l.Date)
                .Skip((paginationParams.PageNumber - 1) * paginationParams.PageSize)
                .Take(paginationParams.PageSize)
                .Select(log => new CreateAuditLogsResponseDto
                {
                    LogId = log.LogId,
                    UserId = log.UserId ?? string.Empty,
                    UserName = log.UserName,
                    Role = log.Role,
                    Action = log.Action,
                    ExpenseId = log.ExpenseId,
                    Amount = log.Amount,
                    OldAmount = log.OldAmount,
                    DocumentUrls = log.DocumentUrls,
                    OldDocumentUrls = log.OldDocumentUrls,
                    Date = log.Date,
                    Description = $"Action performed: {log.Action}"
                })
                .ToList();

            return new PagedResponse<CreateAuditLogsResponseDto>(
                logs ?? new List<CreateAuditLogsResponseDto>(),
                totalRecords,
                paginationParams.PageNumber,
                paginationParams.PageSize
            );
        }

        // Delete a log (only Admin role)
        public async Task<bool> DeleteLog(string logId)
        {
            var (userId, userName, role) = GetUserFromToken();
            if (role != UserRole.Admin)
                throw new UnauthorizedAccessException("Only admins can delete audit logs.");

            var log = await _auditLogRepo.GetByIdAsync(logId);
            if (log == null) return false;

            await _auditLogRepo.DeleteAsync(logId);
            return true;
        }
    }
}