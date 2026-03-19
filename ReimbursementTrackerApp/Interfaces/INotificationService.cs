
using ReimbursementTrackerApp.Models.DTOs;

namespace ReimbursementTrackerApp.Interfaces
{
    public interface INotificationService
    {
        Task<CreateNotificationResponseDto> CreateNotification(CreateNotificationRequestDto request);

        Task<IEnumerable<CreateNotificationResponseDto>> GetNotificationsByUser(string userId);

        // Add this method for employee reply
        Task<CreateNotificationResponseDto?> ReplyNotification(ReplyNotificationRequestDto request, string employeeId);

    }
}
