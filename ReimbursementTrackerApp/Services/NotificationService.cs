

using ReimbursementTrackerApp.Interfaces;
using ReimbursementTrackerApp.Models;
using ReimbursementTrackerApp.Models.DTOs;

namespace ReimbursementTrackerApp.Services
{
    public class NotificationService : INotificationService
    {
        private readonly IRepository<string, Notification> _notificationRepo;
        private readonly IAuditLogService _auditLogService;

        public NotificationService(
            IRepository<string, Notification> notificationRepo,
            IAuditLogService auditLogService)
        {
            _notificationRepo = notificationRepo;
            _auditLogService = auditLogService;
        }

        // =====================================================
        // 🔹 CREATE NOTIFICATION
        // =====================================================
        public async Task<CreateNotificationResponseDto> CreateNotification(CreateNotificationRequestDto request)
        {
            try
            {
                var notification = new Notification
                {
                    NotificationId = Guid.NewGuid().ToString(),
                    UserId = request.UserId,
                    Message = request.Message,
                    Description = request.Description,
                    ReadStatus = "Unread",
                    SenderRole = "Manager",
                    CreatedAt = DateTime.Now
                };

                await _notificationRepo.AddAsync(notification);

                // 🔹 Audit Log
                await _auditLogService.CreateLog(new CreateAuditLogsRequestDto
                {
                    Action = $"Notification created for user {request.UserId}",
                    Date = DateTime.UtcNow
                });

                return new CreateNotificationResponseDto
                {
                    NotificationId = notification.NotificationId,
                    UserId = notification.UserId,
                    Message = notification.Message,
                    Description = notification.Description,
                    ReadStatus = notification.ReadStatus,
                    SenderRole = notification.SenderRole,
                    CreatedAt = notification.CreatedAt
                };
            }
            catch (Exception ex)
            {
                throw new Exception("Unexpected error while creating notification.", ex);
            }
        }

        // =====================================================
        // 🔹 GET NOTIFICATIONS BY USER
        // =====================================================
        public async Task<IEnumerable<CreateNotificationResponseDto>> GetNotificationsByUser(string userId)
        {
            try
            {
                var notifications = await _notificationRepo.GetAllAsync();

                var userNotifications = notifications?
                    .Where(n => n.UserId == userId)
                    .OrderByDescending(n => n.CreatedAt)
                    .ToList() ?? new List<Notification>();

                // 🔹 Audit Log
                await _auditLogService.CreateLog(new CreateAuditLogsRequestDto
                {
                    Action = $"Viewed notifications for user {userId}",
                    Date = DateTime.UtcNow
                });

                return userNotifications.Select(n => new CreateNotificationResponseDto
                {
                    NotificationId = n.NotificationId,
                    UserId = n.UserId,
                    Message = n.Message,
                    Reply = n.Reply,
                    Description = n.Description,
                    ReadStatus = n.ReadStatus,
                    SenderRole = n.SenderRole,
                    CreatedAt = n.CreatedAt
                });
            }
            catch (Exception ex)
            {
                throw new Exception("Unexpected error while fetching notifications.", ex);
            }
        }

        // =====================================================
        // 🔹 REPLY TO NOTIFICATION
        // =====================================================
        public async Task<CreateNotificationResponseDto?> ReplyNotification(ReplyNotificationRequestDto request, string employeeId)
        {
            try
            {
                var notifications = await _notificationRepo.GetAllAsync();

                var notification = notifications?
                    .FirstOrDefault(n => n.NotificationId == request.NotificationId && n.UserId == employeeId);

                if (notification == null || notification.SenderRole != "Manager")
                    return null;

                notification.Reply = request.Reply;

                await _notificationRepo.UpdateAsync(notification.NotificationId, notification);

                // 🔹 Audit Log
                await _auditLogService.CreateLog(new CreateAuditLogsRequestDto
                {
                    Action = $"Employee {employeeId} replied to notification {notification.NotificationId}",
                    Date = DateTime.UtcNow
                });

                return new CreateNotificationResponseDto
                {
                    NotificationId = notification.NotificationId,
                    UserId = notification.UserId,
                    Message = notification.Message,
                    Reply = notification.Reply,
                    Description = notification.Description,
                    ReadStatus = notification.ReadStatus,
                    SenderRole = notification.SenderRole,
                    CreatedAt = notification.CreatedAt
                };
            }
            catch (Exception ex)
            {
                throw new Exception("Unexpected error while replying to notification.", ex);
            }
        }
    }
}