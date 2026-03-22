

////using Microsoft.EntityFrameworkCore;
////using ReimbursementTrackerApp.Interfaces;
////using ReimbursementTrackerApp.Models;
////using ReimbursementTrackerApp.Models.Common;
////using ReimbursementTrackerApp.Models.DTOs;
////using ReimbursementTrackerApp.Models.Enums;
////using System.Security.Claims;

////namespace ReimbursementTrackerApp.Services
////{
////    public class PaymentService : IPaymentService
////    {
////        private readonly IRepository<string, Payment> _paymentRepo;
////        private readonly IRepository<string, Expense> _expenseRepo;
////        private readonly INotificationService _notificationService;
////        private readonly IHttpContextAccessor _httpContextAccessor;

////        public PaymentService(
////            IRepository<string, Payment> paymentRepo,
////            IRepository<string, Expense> expenseRepo,
////            INotificationService notificationService,
////            IHttpContextAccessor httpContextAccessor)
////        {
////            _paymentRepo = paymentRepo;
////            _expenseRepo = expenseRepo;
////            _notificationService = notificationService;
////            _httpContextAccessor = httpContextAccessor;
////        }

////        // =====================================================
////        // 🔹 Complete Payment (Finance Only, Role from Token)
////        // =====================================================
////        public async Task<CreatePaymentResponseDto?> CompletePayment(
////            string expenseId,
////            string referenceNo,
////            string paymentMode)
////        {
////            // ✅ Get user info from token
////            var (userId, userName, role) = GetUserFromToken();

////            if (role != UserRole.Finance)
////                throw new UnauthorizedAccessException("Only Finance users can complete payments.");

////            // 1️⃣ Fetch expense
////            var expense = await _expenseRepo.GetByIdAsync(expenseId);
////            if (expense == null)
////                throw new KeyNotFoundException("Expense not found.");

////            // 1️⃣ Check existing payment
////            var payment = expense.Payments?.FirstOrDefault();
////            if (payment != null && payment.PaymentStatus == PaymentStatusEnum.Paid)
////                throw new InvalidOperationException("Payment has already been completed for this expense.");

////            // 2️⃣ Check if manager approved
////            if (expense.Status != ExpenseStatus.Approved)
////                throw new InvalidOperationException("Expense must be approved by manager before payment.");

////            // 4️⃣ Create payment if none exists
////            if (payment == null)
////            {
////                payment = new Payment
////                {
////                    PaymentId = Guid.NewGuid().ToString(),
////                    ExpenseId = expense.ExpenseId,
////                    UserId = expense.UserId,
////                    AmountPaid = expense.Amount,
////                    PaymentStatus = PaymentStatusEnum.Pending
////                };
////                await _paymentRepo.AddAsync(payment);
////            }

////            // 5️⃣ Complete payment
////            payment.PaymentStatus = PaymentStatusEnum.Paid;
////            payment.PaymentDate = DateTime.Now;
////            payment.PaymentMode = paymentMode;
////            payment.ReferenceNo = referenceNo;

////            await _paymentRepo.UpdateAsync(payment.PaymentId, payment);

////            // 6️⃣ Update expense status
////            expense.Status = ExpenseStatus.Paid;
////            await _expenseRepo.UpdateAsync(expense.ExpenseId, expense);

////            // 7️⃣ Notify employee
////            await _notificationService.CreateNotification(new CreateNotificationRequestDto
////            {
////                UserId = expense.UserId,
////                Message = $"Your expense '{expense.ExpenseId}' has been paid successfully."
////            });

////            return MapToDto(payment, expense.User?.UserName ?? "");
////        }

////        // =====================================================
////        // 🔹 Map Payment to DTO
////        // =====================================================
////        private CreatePaymentResponseDto MapToDto(Payment payment, string userName)
////        {
////            return new CreatePaymentResponseDto
////            {
////                PaymentId = payment.PaymentId,
////                UserId = payment.UserId ?? "",
////                UserName = userName,
////                AmountPaid = payment.AmountPaid,
////                PaymentStatus = payment.PaymentStatus.ToString(),
////                PaymentMode = payment.PaymentMode ?? "",
////                ReferenceNo = payment.ReferenceNo ?? "",
////                PaymentDate = payment.PaymentDate ?? DateTime.Now,
////                AmountInRupees = payment.AmountPaid.ToString("C") ,// optional Rupees formatting
////                ExpenseId = payment.ExpenseId

////            };
////        }

////        // =====================================================
////        // 🔹 Get All Payments with Pagination
////        // =====================================================
////        public async Task<PagedResponse<CreatePaymentResponseDto>> GetAllPayments(PaginationParams paginationParams)
////        {
////            var allPayments = await _paymentRepo.GetAllAsync() ?? new List<Payment>();

////            var paymentsPage = allPayments
////                .OrderByDescending(p => p.PaymentDate)
////                .Skip((paginationParams.PageNumber - 1) * paginationParams.PageSize)
////                .Take(paginationParams.PageSize)
////                .ToList();

////            var paymentDtos = paymentsPage
////                .Select(p => MapToDto(p, p.User?.UserName ?? ""))
////                .ToList();

////            return new PagedResponse<CreatePaymentResponseDto>(
////                paymentDtos,
////                allPayments.Count(),
////                paginationParams.PageNumber,
////                paginationParams.PageSize
////            );
////        }

////        // =====================================================
////        // 🔹 Get Payment by ExpenseId (Role-based)
////        // =====================================================
////        public async Task<CreatePaymentResponseDto?> GetPaymentByExpenseId(string expenseId, string userId, string role)
////        {
////            var allPayments = await _paymentRepo.GetAllAsync() ?? new List<Payment>();
////            var payment = allPayments.FirstOrDefault(p => p.ExpenseId == expenseId);

////            if (payment == null) return null;
////            if (role == "Employee" && payment.UserId != userId) return null;

////            return MapToDto(payment, payment.User?.UserName ?? "");
////        }

////        // =====================================================
////        // 🔹 GET USER FROM TOKEN
////        // =====================================================
////        private (string userId, string userName, UserRole role) GetUserFromToken()
////        {
////            var user = _httpContextAccessor.HttpContext?.User;

////            if (user == null || user.Identity == null || !user.Identity.IsAuthenticated)
////                return ("Anonymous", "Anonymous", UserRole.Employee);

////            var userId = user.FindFirstValue(ClaimTypes.NameIdentifier) ?? "Unknown";
////            var userName = user.FindFirstValue(ClaimTypes.Name) ?? "Unknown";
////            var roleStr = user.FindFirstValue(ClaimTypes.Role) ?? "Employee";

////            Enum.TryParse<UserRole>(roleStr, out var role);

////            return (userId, userName, role);
////        }
////    }
////}

//using Microsoft.EntityFrameworkCore;
//using ReimbursementTrackerApp.Interfaces;
//using ReimbursementTrackerApp.Models;
//using ReimbursementTrackerApp.Models.Common;
//using ReimbursementTrackerApp.Models.DTOs;
//using ReimbursementTrackerApp.Models.Enums;
//using System.Security.Claims;

//namespace ReimbursementTrackerApp.Services
//{
//    public class PaymentService : IPaymentService
//    {
//        private readonly IRepository<string, Payment> _paymentRepo;
//        private readonly IRepository<string, Expense> _expenseRepo;
//        private readonly IRepository<string, User> _userRepo; // <-- Added user repo
//        private readonly INotificationService _notificationService;
//        private readonly IHttpContextAccessor _httpContextAccessor;

//        public PaymentService(
//            IRepository<string, Payment> paymentRepo,
//            IRepository<string, Expense> expenseRepo,
//            IRepository<string, User> userRepo, // <-- Added user repo
//            INotificationService notificationService,
//            IHttpContextAccessor httpContextAccessor)
//        {
//            _paymentRepo = paymentRepo;
//            _expenseRepo = expenseRepo;
//            _userRepo = userRepo;
//            _notificationService = notificationService;
//            _httpContextAccessor = httpContextAccessor;
//        }

//        // =====================================================
//        // 🔹 Complete Payment (Finance Only)
//        // =====================================================
//        public async Task<CreatePaymentResponseDto?> CompletePayment(
//            string expenseId,
//            string referenceNo,
//            string paymentMode)
//        {
//            var (userId, userName, role) = GetUserFromToken();

//            if (role != UserRole.Finance)
//                throw new UnauthorizedAccessException("Only Finance users can complete payments.");

//            // 1️⃣ Fetch expense
//            var expense = await _expenseRepo.GetByIdAsync(expenseId);
//            if (expense == null)
//                throw new KeyNotFoundException("Expense not found.");

//            // 2️⃣ Check existing payment
//            var payment = expense.Payments?.FirstOrDefault();
//            if (payment != null && payment.PaymentStatus == PaymentStatusEnum.Paid)
//                throw new InvalidOperationException("Payment has already been completed for this expense.");

//            // 3️⃣ Check if manager approved
//            if (expense.Status != ExpenseStatus.Approved)
//                throw new InvalidOperationException("Expense must be approved by manager before payment.");

//            // 4️⃣ Create payment if none exists
//            if (payment == null)
//            {
//                payment = new Payment
//                {
//                    PaymentId = Guid.NewGuid().ToString(),
//                    ExpenseId = expense.ExpenseId,
//                    UserId = expense.UserId,
//                    AmountPaid = expense.Amount,
//                    PaymentStatus = PaymentStatusEnum.Pending
//                };
//                await _paymentRepo.AddAsync(payment);
//            }

//            // 5️⃣ Complete payment
//            payment.PaymentStatus = PaymentStatusEnum.Paid;
//            payment.PaymentDate = DateTime.Now;
//            payment.PaymentMode = paymentMode;
//            payment.ReferenceNo = referenceNo;

//            // Ensure User is loaded
//            if (payment.User == null && payment.UserId != null)
//                payment.User = await _userRepo.GetByIdAsync(payment.UserId);

//            await _paymentRepo.UpdateAsync(payment.PaymentId, payment);

//            // 6️⃣ Update expense status
//            expense.Status = ExpenseStatus.Paid;
//            await _expenseRepo.UpdateAsync(expense.ExpenseId, expense);

//            // 7️⃣ Notify employee
//            await _notificationService.CreateNotification(new CreateNotificationRequestDto
//            {
//                UserId = expense.UserId,
//                Message = $"Your expense '{expense.ExpenseId}' has been paid successfully."
//            });

//            return MapToDto(payment);
//        }

//        // =====================================================
//        // 🔹 Get All Payments with Pagination
//        // =====================================================
//        public async Task<PagedResponse<CreatePaymentResponseDto>> GetAllPayments(PaginationParams paginationParams)
//        {
//            var allPayments = await _paymentRepo.GetAllAsync() ?? new List<Payment>();

//            // Load users if not included
//            foreach (var p in allPayments)
//            {
//                if (p.User == null && p.UserId != null)
//                    p.User = await _userRepo.GetByIdAsync(p.UserId);
//            }

//            var paymentsPage = allPayments
//                .OrderByDescending(p => p.PaymentDate)
//                .Skip((paginationParams.PageNumber - 1) * paginationParams.PageSize)
//                .Take(paginationParams.PageSize)
//                .ToList();

//            var paymentDtos = paymentsPage
//                .Select(p => MapToDto(p))
//                .ToList();

//            return new PagedResponse<CreatePaymentResponseDto>(
//                paymentDtos,
//                allPayments.Count(),
//                paginationParams.PageNumber,
//                paginationParams.PageSize
//            );
//        }

//        // =====================================================
//        // 🔹 Get Payment by ExpenseId
//        // =====================================================
//        public async Task<CreatePaymentResponseDto?> GetPaymentByExpenseId(string expenseId, string userId, string role)
//        {
//            var allPayments = await _paymentRepo.GetAllAsync() ?? new List<Payment>();

//            var payment = allPayments
//                .Where(p => p.ExpenseId == expenseId)
//                .OrderByDescending(p => p.PaymentDate)
//                .FirstOrDefault();

//            if (payment == null)
//                return null;

//            // 🔥 FIX: Normalize role (VERY IMPORTANT)
//            role = role?.Trim();

//            // ✅ Employee & Manager → only own
//            if ((role.Equals("Employee", StringComparison.OrdinalIgnoreCase) ||
//                 role.Equals("Manager", StringComparison.OrdinalIgnoreCase)) &&
//                payment.UserId != userId)
//            {
//                return null;
//            }

//            // ✅ Finance & Admin → full access (no restriction)

//            // Load user if not included
//            if (payment.User == null && payment.UserId != null)
//                payment.User = await _userRepo.GetByIdAsync(payment.UserId);

//            return MapToDto(payment);
//        }
//        //public async Task<CreatePaymentResponseDto?> GetPaymentByExpenseId(string expenseId, string userId, string role)
//        //{
//        //    var allPayments = await _paymentRepo.GetAllAsync() ?? new List<Payment>();
//        //    var payment = allPayments.FirstOrDefault(p => p.ExpenseId == expenseId);

//        //    if (payment == null) return null;

//        //    // ✅ Employee & Manager → only their own payments
//        //    if ((role == "Employee" || role == "Manager") && payment.UserId != userId)
//        //        return null;

//        //    // Load user if not included
//        //    if (payment.User == null && payment.UserId != null)
//        //        payment.User = await _userRepo.GetByIdAsync(payment.UserId);

//        //    return MapToDto(payment);
//        //}

//        // =====================================================
//        // 🔹 Map Payment to DTO
//        // =====================================================
//        private CreatePaymentResponseDto MapToDto(Payment payment)
//        {
//            return new CreatePaymentResponseDto
//            {
//                PaymentId = payment.PaymentId,
//                UserId = payment.UserId ?? "",
//                UserName = payment.User?.UserName ?? "",  // ✅ Now it will show username
//                AmountPaid = payment.AmountPaid,
//                PaymentStatus = payment.PaymentStatus.ToString(),
//                PaymentMode = payment.PaymentMode ?? "",
//                ReferenceNo = payment.ReferenceNo ?? "",
//                PaymentDate = payment.PaymentDate ?? DateTime.Now,
//                AmountInRupees = payment.AmountPaid.ToString("C"),
//                ExpenseId = payment.ExpenseId
//            };
//        }

//        // =====================================================
//        // 🔹 Get User from Token
//        // =====================================================
//        private (string userId, string userName, UserRole role) GetUserFromToken()
//        {
//            var user = _httpContextAccessor.HttpContext?.User;

//            if (user == null || user.Identity == null || !user.Identity.IsAuthenticated)
//                return ("Anonymous", "Anonymous", UserRole.Employee);

//            var userId = user.FindFirstValue(ClaimTypes.NameIdentifier) ?? "Unknown";
//            var userName = user.FindFirstValue(ClaimTypes.Name) ?? "Unknown";
//            var roleStr = user.FindFirstValue(ClaimTypes.Role) ?? "Employee";

//            Enum.TryParse<UserRole>(roleStr, out var role);

//            return (userId, userName, role);
//        }
//    }
//}

using Microsoft.EntityFrameworkCore;
using ReimbursementTrackerApp.Interfaces;
using ReimbursementTrackerApp.Models;
using ReimbursementTrackerApp.Models.Common;
using ReimbursementTrackerApp.Models.DTOs;
using ReimbursementTrackerApp.Models.Enums;
using System.Security.Claims;

namespace ReimbursementTrackerApp.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IRepository<string, Payment> _paymentRepo;
        private readonly IRepository<string, Expense> _expenseRepo;
        private readonly IRepository<string, User> _userRepo;
        private readonly INotificationService _notificationService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public PaymentService(
            IRepository<string, Payment> paymentRepo,
            IRepository<string, Expense> expenseRepo,
            IRepository<string, User> userRepo,
            INotificationService notificationService,
            IHttpContextAccessor httpContextAccessor)
        {
            _paymentRepo = paymentRepo;
            _expenseRepo = expenseRepo;
            _userRepo = userRepo;
            _notificationService = notificationService;
            _httpContextAccessor = httpContextAccessor;
        }

        // =====================================================
        // 🔹 Complete Payment (Finance Only)
        // =====================================================
        public async Task<CreatePaymentResponseDto?> CompletePayment(
            string expenseId,
            string referenceNo,
            string paymentMode)
        {
            var (userId, userName, role) = GetUserFromToken();

            if (role != UserRole.Finance)
                throw new UnauthorizedAccessException("Only Finance users can complete payments.");

            // 1️⃣ Fetch expense
            var expense = await _expenseRepo.GetByIdAsync(expenseId);
            if (expense == null)
                throw new KeyNotFoundException("Expense not found.");

            // 2️⃣ Check existing payment
            var payment = expense.Payments?.FirstOrDefault();
            if (payment != null && payment.PaymentStatus == PaymentStatusEnum.Paid)
                throw new InvalidOperationException("Payment has already been completed for this expense.");

            // 3️⃣ Check if manager approved
            if (expense.Status != ExpenseStatus.Approved)
                throw new InvalidOperationException("Expense must be approved by manager before payment.");

            // 4️⃣ Create payment if none exists
            if (payment == null)
            {
                payment = new Payment
                {
                    PaymentId = Guid.NewGuid().ToString(),
                    ExpenseId = expense.ExpenseId,
                    UserId = expense.UserId,
                    AmountPaid = expense.Amount,
                    PaymentStatus = PaymentStatusEnum.Pending
                };
                await _paymentRepo.AddAsync(payment);
            }

            // 5️⃣ Complete payment
            payment.PaymentStatus = PaymentStatusEnum.Paid;
            payment.PaymentDate = DateTime.Now;
            payment.PaymentMode = paymentMode;
            payment.ReferenceNo = referenceNo;

            // Ensure User is loaded
            if (payment.User == null && payment.UserId != null)
                payment.User = await _userRepo.GetByIdAsync(payment.UserId);

            await _paymentRepo.UpdateAsync(payment.PaymentId, payment);

            // 6️⃣ Update expense status
            expense.Status = ExpenseStatus.Paid;
            await _expenseRepo.UpdateAsync(expense.ExpenseId, expense);

            // 7️⃣ Notify employee — ✅ UPDATED: added Description + SenderRole
            await _notificationService.CreateNotification(new CreateNotificationRequestDto
            {
                UserId = expense.UserId,
                Message = $"Your expense '{expense.ExpenseId}' has been PAID successfully. Amount: ₹{expense.Amount:N2}",
                Description = $"Reference No: {referenceNo} | Mode: {paymentMode}",
                SenderRole = "System"
            });

            return MapToDto(payment);
        }

        // =====================================================
        // 🔹 Get All Payments with Pagination
        // =====================================================
        public async Task<PagedResponse<CreatePaymentResponseDto>> GetAllPayments(PaginationParams paginationParams)
        {
            var allPayments = await _paymentRepo.GetAllAsync() ?? new List<Payment>();

            // Load users if not included
            foreach (var p in allPayments)
            {
                if (p.User == null && p.UserId != null)
                    p.User = await _userRepo.GetByIdAsync(p.UserId);
            }

            var paymentsPage = allPayments
                .OrderByDescending(p => p.PaymentDate)
                .Skip((paginationParams.PageNumber - 1) * paginationParams.PageSize)
                .Take(paginationParams.PageSize)
                .ToList();

            var paymentDtos = paymentsPage
                .Select(p => MapToDto(p))
                .ToList();

            return new PagedResponse<CreatePaymentResponseDto>(
                paymentDtos,
                allPayments.Count(),
                paginationParams.PageNumber,
                paginationParams.PageSize
            );
        }

        // =====================================================
        // 🔹 Get Payment by ExpenseId
        // =====================================================
        public async Task<CreatePaymentResponseDto?> GetPaymentByExpenseId(string expenseId, string userId, string role)
        {
            var allPayments = await _paymentRepo.GetAllAsync() ?? new List<Payment>();

            var payment = allPayments
                .Where(p => p.ExpenseId == expenseId)
                .OrderByDescending(p => p.PaymentDate)
                .FirstOrDefault();

            if (payment == null)
                return null;

            // 🔥 FIX: Normalize role (VERY IMPORTANT)
            role = role?.Trim();

            // ✅ Employee & Manager → only own
            if ((role.Equals("Employee", StringComparison.OrdinalIgnoreCase) ||
                 role.Equals("Manager", StringComparison.OrdinalIgnoreCase)) &&
                payment.UserId != userId)
            {
                return null;
            }

            // ✅ Finance & Admin → full access (no restriction)

            // Load user if not included
            if (payment.User == null && payment.UserId != null)
                payment.User = await _userRepo.GetByIdAsync(payment.UserId);

            return MapToDto(payment);
        }

        // =====================================================
        // 🔹 Map Payment to DTO
        // =====================================================
        private CreatePaymentResponseDto MapToDto(Payment payment)
        {
            return new CreatePaymentResponseDto
            {
                PaymentId = payment.PaymentId,
                UserId = payment.UserId ?? "",
                UserName = payment.User?.UserName ?? "",
                AmountPaid = payment.AmountPaid,
                PaymentStatus = payment.PaymentStatus.ToString(),
                PaymentMode = payment.PaymentMode ?? "",
                ReferenceNo = payment.ReferenceNo ?? "",
                PaymentDate = payment.PaymentDate ?? DateTime.Now,
                AmountInRupees = payment.AmountPaid.ToString("C"),
                ExpenseId = payment.ExpenseId
            };
        }

        // =====================================================
        // 🔹 Get User from Token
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
    }
}
