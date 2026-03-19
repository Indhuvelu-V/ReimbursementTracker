
using Microsoft.AspNetCore.Mvc.Filters;
using ReimbursementTrackerApp.Interfaces;
using ReimbursementTrackerApp.Models.Enums;
using System.Security.Claims;

namespace ReimbursementTrackerApp.Filters
{
    public class AuditLogActionFilter : IAsyncActionFilter
    {
        private readonly IAuditLogService _auditLogService;

        public AuditLogActionFilter(IAuditLogService auditLogService)
        {
            _auditLogService = auditLogService;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            // Execute the action first
            var resultContext = await next();

            var userClaims = context.HttpContext.User;

            var userId = userClaims.FindFirstValue(ClaimTypes.NameIdentifier);
            var roleClaim = userClaims.FindFirstValue(ClaimTypes.Role);

            if (string.IsNullOrEmpty(userId)) return; // Skip if not authenticated

            // Controller & Action Name
            var controller = context.ActionDescriptor.RouteValues["controller"];
            var action = context.ActionDescriptor.RouteValues["action"];

            // Optional: capture entity ID (like ExpenseId)
            string entityId = string.Empty;
            if (context.ActionArguments.ContainsKey("expenseId"))
                entityId = context.ActionArguments["expenseId"]?.ToString() ?? "";

            // Build description
            var actionDescription = $"{action} executed on {controller}";
            if (!string.IsNullOrEmpty(entityId))
                actionDescription += $" - Id: {entityId}";

            // Parse Role safely
            UserRole parsedRole = UserRole.Employee; // default
            if (!string.IsNullOrEmpty(roleClaim))
                Enum.TryParse(roleClaim, true, out parsedRole);

            // Create audit log
            await _auditLogService.CreateLog(new ReimbursementTrackerApp.Models.DTOs.CreateAuditLogsRequestDto
            {
                UserId = userId,
                UserName = "", // Optional: fetch actual user name if available
                Role = parsedRole,
                Action = actionDescription,
                Date = DateTime.UtcNow
            });
        }
    }
}