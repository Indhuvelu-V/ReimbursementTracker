

//using ReimbursementTrackerApp.Interfaces;
//using ReimbursementTrackerApp.Models;
//using ReimbursementTrackerApp.Models.Common;
//using ReimbursementTrackerApp.Models.DTOs;
//using ReimbursementTrackerApp.Models.Enums;

//namespace ReimbursementTrackerApp.Services
//{
//    public class ApprovalService : IApprovalService
//    {
//        private readonly IRepository<string, Expense> _expenseRepo;
//        private readonly IRepository<string, Approval> _approvalRepo;
//        private readonly IRepository<string, User> _userRepo;
//        private readonly INotificationService _notificationService;
//        private readonly IAuditLogService _auditLogService;

//        public ApprovalService(
//            IRepository<string, Expense> expenseRepo,
//            IRepository<string, Approval> approvalRepo,
//            IRepository<string, User> userRepo,
//            INotificationService notificationService,
//            IAuditLogService auditLogService)
//        {
//            _expenseRepo = expenseRepo;
//            _approvalRepo = approvalRepo;
//            _userRepo = userRepo;
//            _notificationService = notificationService;
//            _auditLogService = auditLogService;
//        }

//        // ======================================================
//        // 1️⃣ MANAGER APPROVAL / REJECTION
//        // ======================================================
//        public async Task<CreateApprovalResponseDto?> ManagerApproval(CreateApprovalRequestDto request)
//        {
//            var expenses = await _expenseRepo.GetAllAsync();
//            var expense = expenses?.FirstOrDefault(e => e.ExpenseId == request.ExpenseId);

//            if (expense == null)
//                throw new KeyNotFoundException($"Expense {request.ExpenseId} not found.");

//            if (expense.Status != ExpenseStatus.Submitted)
//                throw new InvalidOperationException("Expense must be in Submitted state.");

//            var approval = new Approval
//            {
//                ApprovalId = Guid.NewGuid().ToString(),
//                ExpenseId = expense.ExpenseId,
//                ManagerId = request.ManagerId,
//                Level = "Manager",
//                Comments = request.Comments,
//                ApprovedAt = DateTime.Now
//            };

//            string notificationMessage;

//            if (request.Status.Equals("approved", StringComparison.OrdinalIgnoreCase))
//            {
//                approval.Status = ApprovalStatus.Approved;
//                expense.Status = ExpenseStatus.Approved;

//                notificationMessage = $"Your expense {expense.ExpenseId} has been APPROVED by Manager.";
//            }
//            else if (request.Status.Equals("rejected", StringComparison.OrdinalIgnoreCase))
//            {
//                approval.Status = ApprovalStatus.Rejected;
//                expense.Status = ExpenseStatus.Rejected;

//                notificationMessage = $"Your expense {expense.ExpenseId} has been REJECTED by Manager.";
//            }
//            else
//            {
//                throw new ArgumentException("Invalid status. Must be 'approved' or 'rejected'.");
//            }

//            await _approvalRepo.AddAsync(approval);
//            await _expenseRepo.UpdateAsync(expense.ExpenseId, expense);

//            var users = await _userRepo.GetAllAsync();
//            var managerUser = users?.FirstOrDefault(u => u.UserId == request.ManagerId);

//            await _notificationService.CreateNotification(new CreateNotificationRequestDto
//            {
//                UserId = expense.UserId,
//                Message = notificationMessage
//            });

//            // 🔹 AUDIT LOG
//            await _auditLogService.CreateLog(new CreateAuditLogsRequestDto
//            {
//                Action = $"Manager {approval.Status} expense {expense.ExpenseId}",
//                ExpenseId = expense.ExpenseId,
//                Amount = expense.Amount,
//                Date = DateTime.UtcNow
//            });

//            return new CreateApprovalResponseDto
//            {
//                ApprovalId = approval.ApprovalId,
//                ExpenseId = expense.ExpenseId,
//                Status = approval.Status.ToString(),
//                Comments = approval.Comments,
//                Level = approval.Level,
//                ApprovedAt = approval.ApprovedAt,
//                ApproverName = managerUser?.UserName ?? ""
//            };
//        }

//        // ======================================================
//        // 2️⃣ FINANCE APPROVAL (PAYMENT STAGE)
//        // ======================================================
//        //public async Task<CreateApprovalResponseDto?> FinanceApproval(string expenseId, string financeId)
//        //{
//        //    var expenses = await _expenseRepo.GetAllAsync();
//        //    var expense = expenses?.FirstOrDefault(e => e.ExpenseId == expenseId);

//        //    if (expense == null)
//        //        throw new KeyNotFoundException($"Expense {expenseId} not found.");

//        //    if (expense.Status != ExpenseStatus.Approved)
//        //        throw new InvalidOperationException("Manager approval required before finance approval.");

//        //    var approval = new Approval
//        //    {
//        //        ApprovalId = Guid.NewGuid().ToString(),
//        //        ExpenseId = expense.ExpenseId,
//        //        ManagerId = financeId,
//        //        Level = "Finance",
//        //        Status = ApprovalStatus.Approved,
//        //        Comments = "Payment Approved by Finance",
//        //        ApprovedAt = DateTime.Now
//        //    };

//        //    expense.Status = ExpenseStatus.Paid;

//        //    await _approvalRepo.AddAsync(approval);
//        //    await _expenseRepo.UpdateAsync(expense.ExpenseId, expense);

//        //    var users = await _userRepo.GetAllAsync();
//        //    var financeUser = users?.FirstOrDefault(u => u.UserId == financeId);

//        //    // 🔹 AUDIT LOG
//        //    await _auditLogService.CreateLog(new CreateAuditLogsRequestDto
//        //    {
//        //        Action = $"Finance approved payment for expense {expense.ExpenseId}",
//        //        ExpenseId = expense.ExpenseId,
//        //        Amount = expense.Amount,
//        //        Date = DateTime.UtcNow
//        //    });

//        //    return new CreateApprovalResponseDto
//        //    {
//        //        ApprovalId = approval.ApprovalId,
//        //        ExpenseId = expense.ExpenseId,
//        //        Status = approval.Status.ToString(),
//        //        Comments = approval.Comments,
//        //        Level = approval.Level,
//        //        ApprovedAt = approval.ApprovedAt,
//        //        ApproverName = financeUser?.UserName ?? ""
//        //    };
//        //}

//        // ======================================================
//        // 3️⃣ ADMIN VIEW ALL APPROVALS
//        // ======================================================
//        public async Task<PagedResponse<CreateApprovalResponseDto>> GetAllApprovals(PaginationParams paginationParams)
//        {
//            // Get approvals and users from repositories
//            var approvals = await _approvalRepo.GetAllAsync();
//            var users = await _userRepo.GetAllAsync();

//            var approvalsList = approvals ?? new List<Approval>();
//            var usersList = users ?? new List<User>();

//            // Join approvals with users
//            var query = approvalsList.Join(
//                usersList,
//                approval => approval.ManagerId,
//                user => user.UserId,
//                (approval, user) => new { approval, ApproverName = user.UserName }
//            );

//            // Total records
//            var totalRecords = query.Count();

//            // Pagination
//            var pagedApprovals = query
//                .OrderBy(x => x.approval.ApprovalId)
//                .Skip((paginationParams.PageNumber - 1) * paginationParams.PageSize)
//                .Take(paginationParams.PageSize)
//                .Select(x => new CreateApprovalResponseDto
//                {
//                    ApprovalId = x.approval.ApprovalId,
//                    ExpenseId = x.approval.ExpenseId,
//                    Status = x.approval.Status.ToString(),
//                    Comments = x.approval.Comments,
//                    Level = x.approval.Level,
//                    ApprovedAt = x.approval.ApprovedAt,
//                    ApproverName = x.ApproverName
//                })
//                .ToList();

//            // Audit Log
//            await _auditLogService.CreateLog(new CreateAuditLogsRequestDto
//            {
//                Action = "Admin viewed approvals list",
//                Date = DateTime.UtcNow
//            });

//            return new PagedResponse<CreateApprovalResponseDto>(
//                pagedApprovals,
//                totalRecords,
//                paginationParams.PageNumber,
//                paginationParams.PageSize
//            );
//        }
//    }
//}

using ReimbursementTrackerApp.Interfaces;
using ReimbursementTrackerApp.Models;
using ReimbursementTrackerApp.Models.Common;
using ReimbursementTrackerApp.Models.DTOs;
using ReimbursementTrackerApp.Models.Enums;

namespace ReimbursementTrackerApp.Services
{
    public class ApprovalService : IApprovalService
    {
        private readonly IRepository<string, Expense> _expenseRepo;
        private readonly IRepository<string, Approval> _approvalRepo;
        private readonly IRepository<string, User> _userRepo;
        private readonly INotificationService _notificationService;
        private readonly IAuditLogService _auditLogService;

        public ApprovalService(
            IRepository<string, Expense> expenseRepo,
            IRepository<string, Approval> approvalRepo,
            IRepository<string, User> userRepo,
            INotificationService notificationService,
            IAuditLogService auditLogService)
        {
            _expenseRepo = expenseRepo;
            _approvalRepo = approvalRepo;
            _userRepo = userRepo;
            _notificationService = notificationService;
            _auditLogService = auditLogService;
        }

        // ======================================================
        // 1️⃣ MANAGER APPROVAL / REJECTION
        // ======================================================
        public async Task<CreateApprovalResponseDto?> ManagerApproval(CreateApprovalRequestDto request)
        {
            var expenses = await _expenseRepo.GetAllAsync();
            var expense = expenses?.FirstOrDefault(e => e.ExpenseId == request.ExpenseId);

            if (expense == null)
                throw new KeyNotFoundException($"Expense {request.ExpenseId} not found.");

            if (expense.Status != ExpenseStatus.Submitted)
                throw new InvalidOperationException("Expense must be in Submitted state.");

            var approval = new Approval
            {
                ApprovalId = Guid.NewGuid().ToString(),
                ExpenseId = expense.ExpenseId,
                ManagerId = request.ManagerId,
                Level = "Manager",
                Comments = request.Comments,
                ApprovedAt = DateTime.Now
            };

            string notificationMessage;

            if (request.Status.Equals("approved", StringComparison.OrdinalIgnoreCase))
            {
                approval.Status = ApprovalStatus.Approved;
                expense.Status = ExpenseStatus.Approved;
                notificationMessage = $"Your expense {expense.ExpenseId} has been APPROVED by Manager.";
            }
            else if (request.Status.Equals("rejected", StringComparison.OrdinalIgnoreCase))
            {
                approval.Status = ApprovalStatus.Rejected;
                expense.Status = ExpenseStatus.Rejected;
                notificationMessage = $"Your expense {expense.ExpenseId} has been REJECTED by Manager.";
            }
            else
            {
                throw new ArgumentException("Invalid status. Must be 'approved' or 'rejected'.");
            }

            await _approvalRepo.AddAsync(approval);
            await _expenseRepo.UpdateAsync(expense.ExpenseId, expense);

            var users = await _userRepo.GetAllAsync();
            var managerUser = users?.FirstOrDefault(u => u.UserId == request.ManagerId);

            // ✅ UPDATED: added Description + SenderRole
            await _notificationService.CreateNotification(new CreateNotificationRequestDto
            {
                UserId = expense.UserId,
                Message = notificationMessage,
                Description = string.IsNullOrWhiteSpace(request.Comments)
                                  ? string.Empty
                                  : $"Manager comments: {request.Comments}",
                SenderRole = "System"
            });

            // 🔹 AUDIT LOG
            await _auditLogService.CreateLog(new CreateAuditLogsRequestDto
            {
                Action = $"Manager {approval.Status} expense {expense.ExpenseId}",
                ExpenseId = expense.ExpenseId,
                Amount = expense.Amount,
                Date = DateTime.UtcNow
            });

            return new CreateApprovalResponseDto
            {
                ApprovalId = approval.ApprovalId,
                ExpenseId = expense.ExpenseId,
                Status = approval.Status.ToString(),
                Comments = approval.Comments,
                Level = approval.Level,
                ApprovedAt = approval.ApprovedAt,
                ApproverName = managerUser?.UserName ?? ""
            };
        }

        // ======================================================
        // 2️⃣ ADMIN VIEW ALL APPROVALS
        // ======================================================
        public async Task<PagedResponse<CreateApprovalResponseDto>> GetAllApprovals(PaginationParams paginationParams)
        {
            var approvals = await _approvalRepo.GetAllAsync();
            var users = await _userRepo.GetAllAsync();

            var approvalsList = approvals ?? new List<Approval>();
            var usersList = users ?? new List<User>();

            var query = approvalsList.Join(
                usersList,
                approval => approval.ManagerId,
                user => user.UserId,
                (approval, user) => new { approval, ApproverName = user.UserName }
            );

            var totalRecords = query.Count();

            var pagedApprovals = query
                .OrderBy(x => x.approval.ApprovalId)
                .Skip((paginationParams.PageNumber - 1) * paginationParams.PageSize)
                .Take(paginationParams.PageSize)
                .Select(x => new CreateApprovalResponseDto
                {
                    ApprovalId = x.approval.ApprovalId,
                    ExpenseId = x.approval.ExpenseId,
                    Status = x.approval.Status.ToString(),
                    Comments = x.approval.Comments,
                    Level = x.approval.Level,
                    ApprovedAt = x.approval.ApprovedAt,
                    ApproverName = x.ApproverName
                })
                .ToList();

            await _auditLogService.CreateLog(new CreateAuditLogsRequestDto
            {
                Action = "Admin viewed approvals list",
                Date = DateTime.UtcNow
            });

            return new PagedResponse<CreateApprovalResponseDto>(
                pagedApprovals,
                totalRecords,
                paginationParams.PageNumber,
                paginationParams.PageSize
            );
        }
    }
}
