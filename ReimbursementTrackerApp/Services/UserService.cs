

using ReimbursementTrackerApp.Interfaces;
using ReimbursementTrackerApp.Models;
using ReimbursementTrackerApp.Models.Common;
using ReimbursementTrackerApp.Models.DTOs;
using ReimbursementTrackerApp.Models.Enums;

namespace ReimbursementTrackerApp.Services
{
    public class UserService : IUserService
    {
        private readonly IRepository<string, User> _userRepo;
        private readonly IPasswordService _passwordService;
        private readonly IAuditLogService _auditLogService;

        public UserService(
            IRepository<string, User> userRepo,
            IPasswordService passwordService,
            IAuditLogService auditLogService)
        {
            _userRepo = userRepo;
            _passwordService = passwordService;
            _auditLogService = auditLogService;
        }

        // =====================================================
        // 1️⃣ CREATE USER
        // =====================================================
        public async Task<CreateUserResponseDto?> CreateUser(CreateUserRequestDto request)
        {
            var users = await _userRepo.GetAllAsync();
            var existingUser = users.FirstOrDefault(u => u.UserId == request.UserId);
      

            if (existingUser != null)
                throw new InvalidOperationException("User already exists.");

            byte[]? hashKey;
            var passwordHash = _passwordService.HashPassword(request.Password, null, out hashKey);

            ApprovalLevel? approvalLevel = null;

            switch (request.Role)
            {
                case UserRole.Manager:
                    approvalLevel = ApprovalLevel.Level1;
                    break;

                case UserRole.Finance:
                    approvalLevel = ApprovalLevel.Finance;
                    break;

                default:
                    approvalLevel = null;
                    break;
            }

            var user = new User
            {
                UserId = request.UserId,
                UserName = request.UserName,
                Email = request.Email,
                Role = request.Role,
                Department = request.Department,
                Phone = request.Phone,
                Password = passwordHash,
                PasswordHash = hashKey ?? Array.Empty<byte>(),
                Status = UserStatus.Active,
                ApprovalLevel = approvalLevel
            };

            await _userRepo.AddAsync(user);

            // 🔹 Audit Log
            await _auditLogService.CreateLog(new CreateAuditLogsRequestDto
            {
                Action = $"Created User {user.UserId}"
            });

            return new CreateUserResponseDto
            {
                UserId = user.UserId,
                UserName = user.UserName,
                Role = user.Role,
                Department = user.Department,
                Status = user.Status,
                ApprovalLevel = user.ApprovalLevel
            };
        }

        // =====================================================
        // 2️⃣ GET USER BY ID
        // =====================================================
        public async Task<CreateUserResponseDto?> GetUserById(string userId)
        {
            var users = await _userRepo.GetAllAsync();
            var user = users?.FirstOrDefault(u => u.UserId == userId);

            if (user == null)
                throw new KeyNotFoundException($"User {userId} not found.");

            await _auditLogService.CreateLog(new CreateAuditLogsRequestDto
            {
                Action = $"Fetched User {userId}"
            });

            return new CreateUserResponseDto
            {
                UserId = user.UserId,
                UserName = user.UserName,
                Role = user.Role,
                Department = user.Department,
                Status = user.Status,
                ApprovalLevel = user.ApprovalLevel
            };
        }

        // =====================================================
        // 3️⃣ GET ALL USERS
        // =====================================================
        public async Task<PagedResponse<CreateUserResponseDto>> GetAllUsers(PaginationParams paginationParams)
        {
            try
            {
                var users = await _userRepo.GetAllAsync() ?? new List<User>();

                var totalRecords = users.Count();

                var pagedUsers = users
                    .OrderBy(u => u.UserId)
                    .Skip((paginationParams.PageNumber - 1) * paginationParams.PageSize)
                    .Take(paginationParams.PageSize)
                    .Select(u => new CreateUserResponseDto
                    {
                        UserId = u.UserId,
                        UserName = u.UserName,
                        Role = u.Role,
                        Department = u.Department,
                        Status = u.Status,
                        ApprovalLevel = u.ApprovalLevel
                    })
                    .ToList();

                await _auditLogService.CreateLog(new CreateAuditLogsRequestDto
                {
                    Action = $"Fetched all users. Count: {pagedUsers.Count}"
                });

                return new PagedResponse<CreateUserResponseDto>(
                    pagedUsers,
                    totalRecords,
                    paginationParams.PageNumber,
                    paginationParams.PageSize
                );
            }
            catch (Exception ex)
            {
                throw new Exception("Unexpected error while fetching users.", ex);
            }
        }

        // =====================================================
        // 4️⃣ EMPLOYEE DASHBOARD
        // =====================================================
        public async Task<EmployeeDashboardDto?> GetEmployeeDashboard(string userId)
        {
            var users = await _userRepo.GetAllAsync();
            var user = users?.FirstOrDefault(u => u.UserId == userId);

            if (user == null)
                throw new KeyNotFoundException($"User {userId} not found.");

            if (user.Status != UserStatus.Active)
                throw new UnauthorizedAccessException("User account is not active.");

            var expenses = user.Expenses ?? new List<Expense>();

            await _auditLogService.CreateLog(new CreateAuditLogsRequestDto
            {
                Action = $"Viewed dashboard for User {userId}"
            });

            return new EmployeeDashboardDto
            {
                UserId = user.UserId,
                UserName = user.UserName,
                Department = user.Department.ToString(),

                TotalExpenses = expenses.Count,
                PendingCount = expenses.Count(e => e.Status == ExpenseStatus.Submitted),
                ApprovedCount = expenses.Count(e => e.Status == ExpenseStatus.Approved),
                PaidCount = expenses.Count(e => e.Status == ExpenseStatus.Paid),

                Expenses = expenses.Select(e => new CreateExpenseResponseDto
                {
                    ExpenseId = e.ExpenseId,
                    CategoryId = e.CategoryId,
                    CategoryName = e.Category?.CategoryName.ToString() ?? "",
                    Amount = e.Amount,
                    AmountInRupees = $"₹{e.Amount:N2}",
                    ExpenseDate = e.ExpenseDate.ToString("dd-MM-yyyy"),
                    Status = e.Status.ToString(),
                    CanEdit = e.Status == ExpenseStatus.Draft
                }).ToList(),

                Notifications = user.Notifications?
                    .Select(n => new CreateNotificationResponseDto
                    {
                        NotificationId = n.NotificationId,
                        Message = n.Message,
                        ReadStatus = n.ReadStatus,
                        CreatedAt = n.CreatedAt
                    }).ToList()
                    ?? new List<CreateNotificationResponseDto>()
            };
        }
    }
}