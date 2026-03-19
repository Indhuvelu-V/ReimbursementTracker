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
public class PaymentServiceTests
{
    private ReimbursementContext _context;
    private Mock<INotificationService> _notificationMock;
    private PaymentService _service;

    // =====================================================
    // SETUP
    // =====================================================
    [SetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<ReimbursementContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _context = new ReimbursementContext(options);
        _notificationMock = new Mock<INotificationService>();

        _service = new PaymentService(_context, _notificationMock.Object);
    }

    [TearDown]
    public void Cleanup()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }

    // =====================================================
    // 1️⃣ COMPLETE PAYMENT SUCCESS
    // =====================================================
    [Test]
    public async Task CompletePayment_ShouldMarkAsPaid_WhenValid()
    {
        var user = new User { UserId = "U1", UserName = "Employee1" };

        var expense = new Expense
        {
            ExpenseId = "E1",
            UserId = "U1",
            Amount = 1000,
            Status = ExpenseStatus.Approved,
            Approvals = new System.Collections.Generic.List<Approval>
            {
                new Approval { Status = ApprovalStatus.Approved }
            }
        };

        _context.Users.Add(user);
        _context.Expenses.Add(expense);
        await _context.SaveChangesAsync();

        var result = await _service.CompletePayment("E1", "REF123", "UPI", "F1");

        Assert.IsNotNull(result);
        Assert.AreEqual("Paid", result.PaymentStatus);

        var updatedExpense = await _context.Expenses.FindAsync("E1");
        Assert.AreEqual(ExpenseStatus.Paid, updatedExpense.Status);

        _notificationMock.Verify(x =>
            x.CreateNotification(It.IsAny<CreateNotificationRequestDto>()),
            Times.Once);
    }

    // =====================================================
    // 2️⃣ FAILURE - EXPENSE NOT FOUND
    // =====================================================
    [Test]
    public void CompletePayment_ShouldThrow_WhenExpenseNotFound()
    {
        Assert.ThrowsAsync<Exception>(async () =>
            await _service.CompletePayment("Invalid", "REF", "UPI", "F1"));
    }

    // =====================================================
    // 3️⃣ FAILURE - MANAGER NOT APPROVED
    // =====================================================
    [Test]
    public async Task CompletePayment_ShouldThrow_WhenNotApprovedByManager()
    {
        var expense = new Expense
        {
            ExpenseId = "E2",
            UserId = "U1",
            Amount = 500,
            Status = ExpenseStatus.Submitted,
            Approvals = new System.Collections.Generic.List<Approval>()
        };

        _context.Expenses.Add(expense);
        await _context.SaveChangesAsync();

        Assert.ThrowsAsync<Exception>(async () =>
            await _service.CompletePayment("E2", "REF", "UPI", "F1"));
    }

    // =====================================================
    // 4️⃣ GET ALL PAYMENTS WITH PAGINATION
    // =====================================================
    [Test]
    public async Task GetAllPayments_ShouldReturnPagedResult()
    {
        _context.Payments.Add(new Payment
        {
            PaymentId = "P1",
            ExpenseId = "E10",
            UserId = "U1",
            AmountPaid = 100,
            PaymentStatus = PaymentStatusEnum.Paid,
            PaymentDate = DateTime.Now
        });

        await _context.SaveChangesAsync();

        var pagination = new PaginationParams
        {
            PageNumber = 1,
            PageSize = 10
        };

        var result = await _service.GetAllPayments(pagination);

        Assert.IsNotNull(result);
        Assert.AreEqual(1, result.TotalRecords);
        Assert.AreEqual(1, result.Data.Count());
    }

    // =====================================================
    // 5️⃣ GET PAYMENT BY EXPENSEID SUCCESS
    // =====================================================
    [Test]
    public async Task GetPaymentByExpenseId_ShouldReturn_WhenAuthorized()
    {
        var payment = new Payment
        {
            PaymentId = "P2",
            ExpenseId = "E20",
            UserId = "U1",
            AmountPaid = 200,
            PaymentStatus = PaymentStatusEnum.Paid,
            PaymentDate = DateTime.Now
        };

        _context.Payments.Add(payment);
        await _context.SaveChangesAsync();

        var result = await _service.GetPaymentByExpenseId("E20", "U1", "Employee");

        Assert.IsNotNull(result);
        Assert.AreEqual("P2", result.PaymentId);
    }

    // =====================================================
    // 6️⃣ GET PAYMENT FAILURE - UNAUTHORIZED
    // =====================================================
    [Test]
    public async Task GetPaymentByExpenseId_ShouldReturnNull_WhenUnauthorized()
    {
        var payment = new Payment
        {
            PaymentId = "P3",
            ExpenseId = "E30",
            UserId = "U1",
            AmountPaid = 300,
            PaymentStatus = PaymentStatusEnum.Paid,
            PaymentDate = DateTime.Now
        };

        _context.Payments.Add(payment);
        await _context.SaveChangesAsync();

        var result = await _service.GetPaymentByExpenseId("E30", "U2", "Employee");

        Assert.IsNull(result);
    }
}