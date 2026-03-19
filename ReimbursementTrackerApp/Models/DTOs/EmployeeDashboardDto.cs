namespace ReimbursementTrackerApp.Models.DTOs
{
    public class EmployeeDashboardDto
    {
        public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;

        public int TotalExpenses { get; set; }
        public int PendingCount { get; set; }
        public int ApprovedCount { get; set; }
        public int PaidCount { get; set; }

        public List<CreateExpenseResponseDto> Expenses { get; set; }
            = new List<CreateExpenseResponseDto>();

        public List<CreateNotificationResponseDto> Notifications { get; set; }
            = new List<CreateNotificationResponseDto>();
    }
}
