
//using Microsoft.EntityFrameworkCore;
//using Moq;
//using NUnit.Framework;
//using ReimbursementTrackerApp;
//using ReimbursementTrackerApp.Contexts;
//using ReimbursementTrackerApp.Interfaces;
//using ReimbursementTrackerApp.Models;
//using ReimbursementTrackerApp.Models.Common;
//using ReimbursementTrackerApp.Models.DTOs;
//using ReimbursementTrackerApp.Models.Enums;
//using ReimbursementTrackerApp.Services;
//using System.Linq;
//using System;
//using System.Threading.Tasks;
//namespace ReimbursementTest
//{

//    [TestFixture]
//    public class ApprovalServiceTests
//    {
//        private ReimbursementContext _context;
//        private Mock<INotificationService> _notificationMock;
//        private ApprovalService _approvalService;

//        [SetUp]
//        public void Setup()
//        {
//            var options = new DbContextOptionsBuilder<ReimbursementContext>()
//                .UseInMemoryDatabase(Guid.NewGuid().ToString())
//                .Options;

//            _context = new ReimbursementContext(options);

//            _notificationMock = new Mock<INotificationService>();

//            _approvalService = new ApprovalService(_context, _notificationMock.Object);
//        }

//        [TearDown]
//        public void Cleanup()
//        {
//            _context.Database.EnsureDeleted();
//            _context.Dispose();
//        }

//        // ============================================
//        // ? 1?? Manager Approval Success Test
//        // ============================================

//        [Test]
//        public async Task ManagerApproval_ShouldApproveExpense_WhenValid()
//        {
//            // Arrange
//            var user = new User
//            {
//                UserId = "U1",
//                UserName = "Employee1"
//            };

//            var expense = new Expense
//            {
//                ExpenseId = "E1",
//                UserId = "U1",
//                Status = ExpenseStatus.Submitted
//            };

//            _context.Users.Add(user);
//            _context.Expenses.Add(expense);
//            await _context.SaveChangesAsync();

//            var request = new CreateApprovalRequestDto
//            {
//                ExpenseId = "E1",
//                ManagerId = "M1",
//                Status = "approved",
//                Comments = "Looks good"
//            };

//            // Act
//            var result = await _approvalService.ManagerApproval(request);

//            // Assert
//            Assert.IsNotNull(result);
//            Assert.AreEqual("Approved", result.Status);
//            Assert.AreEqual("Manager", result.Level);

//            var updatedExpense = await _context.Expenses.FindAsync("E1");
//            Assert.AreEqual(ExpenseStatus.Approved, updatedExpense.Status);
//        }

//        // ============================================
//        // ? 2?? Finance Approval Success Test
//        // ============================================

//        [Test]
//        public async Task FinanceApproval_ShouldMarkExpenseAsPaid_WhenApproved()
//        {
//            // Arrange
//            var expense = new Expense
//            {
//                ExpenseId = "E2",
//                Status = ExpenseStatus.Approved
//            };

//            _context.Expenses.Add(expense);
//            await _context.SaveChangesAsync();

//            // Act
//            var result = await _approvalService.FinanceApproval("E2", "F1");

//            // Assert
//            Assert.IsNotNull(result);
//            Assert.AreEqual("Finance", result.Level);
//            Assert.AreEqual("Approved", result.Status);

//            var updatedExpense = await _context.Expenses.FindAsync("E2");
//            Assert.AreEqual(ExpenseStatus.Paid, updatedExpense.Status);
//        }

//        // ============================================
//        // ? 3?? Pagination Test
//        // ============================================

//        [Test]
//        public async Task GetAllApprovals_ShouldReturnPagedResult()
//        {
//            // Arrange
//            _context.Users.Add(new User { UserId = "M1", UserName = "Manager1" });

//            _context.Approvals.Add(new Approval
//            {
//                ApprovalId = "A1",
//                ExpenseId = "E1",
//                ManagerId = "M1",
//                Status = ApprovalStatus.Approved,
//                Level = "Manager",
//                ApprovedAt = DateTime.Now
//            });

//            await _context.SaveChangesAsync();

//            var pagination = new PaginationParams
//            {
//                PageNumber = 1,
//                PageSize = 10
//            };

//            // Act
//            var result = await _approvalService.GetAllApprovals(pagination);

//            // Assert
//            Assert.IsNotNull(result);
//            Assert.AreEqual(1, result.TotalRecords);
//            Assert.AreEqual(1, result.Data.Count());
//        }
//    }
//}
using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Framework;
using ReimbursementTrackerApp;
using ReimbursementTrackerApp.Contexts;
using ReimbursementTrackerApp.Interfaces;
using ReimbursementTrackerApp.Models;
using ReimbursementTrackerApp.Models.Common;
using ReimbursementTrackerApp.Models.DTOs;
using ReimbursementTrackerApp.Models.Enums;
using ReimbursementTrackerApp.Services;
using System;
using System.Linq;
using System.Threading.Tasks;

[TestFixture]
public class ApprovalServiceTests
{
    private ReimbursementContext _context;
    private Mock<INotificationService> _notificationMock;
    private ApprovalService _approvalService;

    [SetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<ReimbursementContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _context = new ReimbursementContext(options);
        _notificationMock = new Mock<INotificationService>();
        _approvalService = new ApprovalService(_context, _notificationMock.Object);
    }

    [TearDown]
    public void Cleanup()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }

    // ==============================
    // 1?? MANAGER APPROVAL SUCCESS
    // ==============================
    [Test]
    public async Task ManagerApproval_ShouldApproveExpense_WhenValid()
    {
        var user = new User { UserId = "U1", UserName = "Employee1" };
        _context.Users.Add(user);

        var expense = new Expense
        {
            ExpenseId = "E1",
            UserId = "U1",
            Status = ExpenseStatus.Submitted
        };
        _context.Expenses.Add(expense);
        await _context.SaveChangesAsync();

        var request = new CreateApprovalRequestDto
        {
            ExpenseId = "E1",
            ManagerId = "M1",
            Status = "approved",
            Comments = "Looks good"
        };

        var result = await _approvalService.ManagerApproval(request);

        Assert.IsNotNull(result);
        Assert.AreEqual("Approved", result.Status);
        Assert.AreEqual("Manager", result.Level);

        var updatedExpense = await _context.Expenses.FindAsync("E1");
        Assert.AreEqual(ExpenseStatus.Approved, updatedExpense.Status);

        _notificationMock.Verify(x =>
            x.CreateNotification(It.IsAny<CreateNotificationRequestDto>()),
            Times.Once);
    }

    // ==============================
    // 2?? MANAGER FAILURE - EXPENSE NOT FOUND
    // ==============================
    [Test]
    public void ManagerApproval_ShouldThrow_WhenExpenseNotFound()
    {
        var request = new CreateApprovalRequestDto
        {
            ExpenseId = "InvalidId",
            ManagerId = "M1",
            Status = "approved"
        };

        Assert.ThrowsAsync<KeyNotFoundException>(async () =>
            await _approvalService.ManagerApproval(request));
    }

    // ==============================
    // 3?? MANAGER FAILURE - NOT SUBMITTED
    // ==============================
    [Test]
    public void ManagerApproval_ShouldThrow_WhenNotSubmitted()
    {
        var user = new User { UserId = "U2", UserName = "Employee2" };
        _context.Users.Add(user);

        var expense = new Expense
        {
            ExpenseId = "E2",
            UserId = "U2",
            Status = ExpenseStatus.Draft
        };
        _context.Expenses.Add(expense);
        _context.SaveChanges();

        var request = new CreateApprovalRequestDto
        {
            ExpenseId = "E2",
            ManagerId = "M1",
            Status = "approved"
        };

        var ex = Assert.ThrowsAsync<InvalidOperationException>(async () =>
            await _approvalService.ManagerApproval(request));
        Assert.AreEqual("Expense must be in Submitted state.", ex.Message);
    }

    // ==============================
    // 4?? MANAGER FAILURE - INVALID STATUS
    // ==============================
    [Test]
    public void ManagerApproval_ShouldThrow_WhenInvalidStatus()
    {
        var user = new User { UserId = "U3", UserName = "Employee3" };
        _context.Users.Add(user);

        var expense = new Expense
        {
            ExpenseId = "E3",
            UserId = "U3",
            Status = ExpenseStatus.Submitted
        };
        _context.Expenses.Add(expense);
        _context.SaveChanges();

        var request = new CreateApprovalRequestDto
        {
            ExpenseId = "E3",
            ManagerId = "M1",
            Status = "invalid"
        };

        var ex = Assert.ThrowsAsync<ArgumentException>(async () =>
            await _approvalService.ManagerApproval(request));
        Assert.AreEqual("Invalid status. Must be 'approved' or 'rejected'.", ex.Message);
    }

    // ==============================
    // 5?? FINANCE APPROVAL SUCCESS
    // ==============================
    [Test]
    public async Task FinanceApproval_ShouldMarkAsPaid_WhenValid()
    {
        var expense = new Expense
        {
            ExpenseId = "E4",
            Status = ExpenseStatus.Approved
        };
        _context.Expenses.Add(expense);
        await _context.SaveChangesAsync();

        var result = await _approvalService.FinanceApproval("E4", "F1");

        Assert.IsNotNull(result);
        Assert.AreEqual("Finance", result.Level);
        Assert.AreEqual("Approved", result.Status);

        var updatedExpense = await _context.Expenses.FindAsync("E4");
        Assert.AreEqual(ExpenseStatus.Paid, updatedExpense.Status);
    }

    // ==============================
    // 6?? FINANCE FAILURE - EXPENSE NOT FOUND
    // ==============================
    [Test]
    public void FinanceApproval_ShouldThrow_WhenExpenseNotFound()
    {
        var ex = Assert.ThrowsAsync<KeyNotFoundException>(async () =>
            await _approvalService.FinanceApproval("InvalidId", "F1"));
        Assert.AreEqual("Expense InvalidId not found.", ex.Message);
    }

    // ==============================
    // 7?? FINANCE FAILURE - NOT MANAGER APPROVED
    // ==============================
    [Test]
    public void FinanceApproval_ShouldThrow_WhenNotApprovedByManager()
    {
        var expense = new Expense
        {
            ExpenseId = "E5",
            Status = ExpenseStatus.Submitted
        };
        _context.Expenses.Add(expense);
        _context.SaveChanges();

        var ex = Assert.ThrowsAsync<InvalidOperationException>(async () =>
            await _approvalService.FinanceApproval("E5", "F1"));
        Assert.AreEqual("Manager approval required before finance approval.", ex.Message);
    }

    // ==============================
    // 8?? PAGINATION TEST
    // ==============================
    [Test]
    public async Task GetAllApprovals_ShouldReturnPagedResult()
    {
        var user = new User { UserId = "M1", UserName = "Manager1" };
        _context.Users.Add(user);

        _context.Approvals.Add(new Approval
        {
            ApprovalId = "A1",
            ExpenseId = "E10",
            ManagerId = "M1",
            Status = ApprovalStatus.Approved,
            Level = "Manager",
            ApprovedAt = DateTime.Now
        });
        await _context.SaveChangesAsync();

        var pagination = new PaginationParams { PageNumber = 1, PageSize = 10 };
        var result = await _approvalService.GetAllApprovals(pagination);

        Assert.IsNotNull(result);
        Assert.AreEqual(1, result.TotalRecords);
        Assert.AreEqual(1, result.Data.Count());
    }
}