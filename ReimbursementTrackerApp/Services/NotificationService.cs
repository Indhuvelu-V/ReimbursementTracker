

//using ReimbursementTrackerApp.Interfaces;
//using ReimbursementTrackerApp.Models;
//using ReimbursementTrackerApp.Models.DTOs;

//namespace ReimbursementTrackerApp.Services
//{
//    public class NotificationService : INotificationService
//    {
//        private readonly IRepository<string, Notification> _notificationRepo;
//        private readonly IAuditLogService _auditLogService;

//        public NotificationService(
//            IRepository<string, Notification> notificationRepo,
//            IAuditLogService auditLogService)
//        {
//            _notificationRepo = notificationRepo;
//            _auditLogService = auditLogService;
//        }

//        // =====================================================
//        // 🔹 CREATE NOTIFICATION
//        // =====================================================
//        public async Task<CreateNotificationResponseDto> CreateNotification(CreateNotificationRequestDto request)
//        {
//            try
//            {
//                var notification = new Notification
//                {
//                    NotificationId = Guid.NewGuid().ToString(),
//                    UserId = request.UserId,
//                    Message = request.Message,
//                    Description = request.Description,
//                    ReadStatus = "Unread",
//                    SenderRole = "Manager",
//                    CreatedAt = DateTime.Now
//                };

//                await _notificationRepo.AddAsync(notification);

//                // 🔹 Audit Log
//                await _auditLogService.CreateLog(new CreateAuditLogsRequestDto
//                {
//                    Action = $"Notification created for user {request.UserId}",
//                    Date = DateTime.UtcNow
//                });

//                return new CreateNotificationResponseDto
//                {
//                    NotificationId = notification.NotificationId,
//                    UserId = notification.UserId,
//                    Message = notification.Message,
//                    Description = notification.Description,
//                    ReadStatus = notification.ReadStatus,
//                    SenderRole = notification.SenderRole,
//                    CreatedAt = notification.CreatedAt
//                };
//            }
//            catch (Exception ex)
//            {
//                throw new Exception("Unexpected error while creating notification.", ex);
//            }
//        }

//        // =====================================================
//        // 🔹 GET NOTIFICATIONS BY USER
//        // =====================================================
//        public async Task<IEnumerable<CreateNotificationResponseDto>> GetNotificationsByUser(string userId)
//        {
//            try
//            {
//                var notifications = await _notificationRepo.GetAllAsync();

//                var userNotifications = notifications?
//                    .Where(n => n.UserId == userId)
//                    .OrderByDescending(n => n.CreatedAt)
//                    .ToList() ?? new List<Notification>();

//                // 🔹 Audit Log
//                await _auditLogService.CreateLog(new CreateAuditLogsRequestDto
//                {
//                    Action = $"Viewed notifications for user {userId}",
//                    Date = DateTime.UtcNow
//                });

//                return userNotifications.Select(n => new CreateNotificationResponseDto
//                {
//                    NotificationId = n.NotificationId,
//                    UserId = n.UserId,
//                    Message = n.Message,
//                    Reply = n.Reply,
//                    Description = n.Description,
//                    ReadStatus = n.ReadStatus,
//                    SenderRole = n.SenderRole,
//                    CreatedAt = n.CreatedAt
//                });
//            }
//            catch (Exception ex)
//            {
//                throw new Exception("Unexpected error while fetching notifications.", ex);
//            }
//        }

//        // =====================================================
//        // 🔹 REPLY TO NOTIFICATION
//        // =====================================================
//        public async Task<CreateNotificationResponseDto?> ReplyNotification(ReplyNotificationRequestDto request, string employeeId)
//        {
//            try
//            {
//                var notifications = await _notificationRepo.GetAllAsync();

//                var notification = notifications?
//                    .FirstOrDefault(n => n.NotificationId == request.NotificationId && n.UserId == employeeId);

//                if (notification == null || notification.SenderRole != "Manager")
//                    return null;

//                notification.Reply = request.Reply;

//                await _notificationRepo.UpdateAsync(notification.NotificationId, notification);

//                // 🔹 Audit Log
//                await _auditLogService.CreateLog(new CreateAuditLogsRequestDto
//                {
//                    Action = $"Employee {employeeId} replied to notification {notification.NotificationId}",
//                    Date = DateTime.UtcNow
//                });

//                return new CreateNotificationResponseDto
//                {
//                    NotificationId = notification.NotificationId,
//                    UserId = notification.UserId,
//                    Message = notification.Message,
//                    Reply = notification.Reply,
//                    Description = notification.Description,
//                    ReadStatus = notification.ReadStatus,
//                    SenderRole = notification.SenderRole,
//                    CreatedAt = notification.CreatedAt
//                };
//            }
//            catch (Exception ex)
//            {
//                throw new Exception("Unexpected error while replying to notification.", ex);
//            }
//        }
//    }
//}

using ReimbursementTrackerApp.Interfaces;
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
        // CREATE NOTIFICATION
        // SenderRole "Manager"  → manual manager message, reply allowed on frontend
        // SenderRole "System"   → auto-fired (Approved / Paid), no reply shown
        // =====================================================
        public async Task<CreateNotificationResponseDto> CreateNotification(CreateNotificationRequestDto request)
        {
            var notification = new Notification
            {
                NotificationId = Guid.NewGuid().ToString(),
                UserId = request.UserId,
                Message = request.Message,
                Description = request.Description ?? string.Empty,
                ReadStatus = "Unread",
                SenderRole = request.SenderRole ?? "Manager", // ✅ uses value from request
                CreatedAt = DateTime.UtcNow
            };

            await _notificationRepo.AddAsync(notification);

            // Audit log — wrapped so a log failure never breaks the notification itself
            try
            {
                await _auditLogService.CreateLog(new CreateAuditLogsRequestDto
                {
                    Action = $"Notification created for user {request.UserId}",
                    Date = DateTime.UtcNow
                });
            }
            catch { /* swallow audit failure silently */ }

            return MapToDto(notification);
        }

        // =====================================================
        // GET NOTIFICATIONS BY USER (ordered newest first)
        // =====================================================
        public async Task<IEnumerable<CreateNotificationResponseDto>> GetNotificationsByUser(string userId)
        {
            var all = await _notificationRepo.GetAllAsync();

            var userNotifs = all?
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.CreatedAt)
                .ToList() ?? new List<Notification>();

            try
            {
                await _auditLogService.CreateLog(new CreateAuditLogsRequestDto
                {
                    Action = $"Viewed notifications for user {userId}",
                    Date = DateTime.UtcNow
                });
            }
            catch { }

            return userNotifs.Select(MapToDto);
        }

        // =====================================================
        // MARK AS READ  ✅ NEW — dedicated method
        // Replaces the broken controller workaround that set
        // ReadStatus on the DTO instead of the DB entity.
        // =====================================================
        public async Task<CreateNotificationResponseDto?> MarkAsRead(string notificationId, string userId)
        {
            var all = await _notificationRepo.GetAllAsync();

            var notification = all?.FirstOrDefault(n =>
                n.NotificationId == notificationId && n.UserId == userId);

            if (notification == null)
                return null;

            // No-op if already read — avoids unnecessary DB write
            if (notification.ReadStatus == "Read")
                return MapToDto(notification);

            notification.ReadStatus = "Read";
            await _notificationRepo.UpdateAsync(notification.NotificationId, notification);

            try
            {
                await _auditLogService.CreateLog(new CreateAuditLogsRequestDto
                {
                    Action = $"User {userId} marked notification {notificationId} as read",
                    Date = DateTime.UtcNow
                });
            }
            catch { }

            return MapToDto(notification);
        }

        // =====================================================
        // REPLY TO NOTIFICATION
        // Only allowed for Manager-sent notifications (SenderRole == "Manager").
        // Reply is stored in the existing Notification.Reply column.
        // Auto-marks as read on successful reply.
        // =====================================================
        public async Task<CreateNotificationResponseDto?> ReplyNotification(
            ReplyNotificationRequestDto request, string employeeId)
        {
            var all = await _notificationRepo.GetAllAsync();

            var notification = all?.FirstOrDefault(n =>
                n.NotificationId == request.NotificationId && n.UserId == employeeId);

            // Block replies to System-generated notifications
            if (notification == null || notification.SenderRole != "Manager")
                return null;

            notification.Reply = request.Reply;
            notification.ReadStatus = "Read"; // auto-mark read on reply

            await _notificationRepo.UpdateAsync(notification.NotificationId, notification);

            try
            {
                await _auditLogService.CreateLog(new CreateAuditLogsRequestDto
                {
                    Action = $"Employee {employeeId} replied to notification {notification.NotificationId}",
                    Date = DateTime.UtcNow
                });
            }
            catch { }

            return MapToDto(notification);
        }

        // =====================================================
        // PRIVATE MAPPER — single source of truth for DTO mapping
        // =====================================================
        private static CreateNotificationResponseDto MapToDto(Notification n) => new()
        {
            NotificationId = n.NotificationId,
            UserId = n.UserId,
            Message = n.Message,
            Reply = n.Reply,
            Description = n.Description,
            ReadStatus = n.ReadStatus,
            SenderRole = n.SenderRole,
            CreatedAt = n.CreatedAt
        };
    }
}
