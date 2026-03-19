////using NUnit.Framework;
////using Microsoft.EntityFrameworkCore;
////using System;
////using System.Linq;
////using System.Threading.Tasks;
////using ReimbursementTrackerApp.Services;
////using ReimbursementTrackerApp.Contexts;
////using ReimbursementTrackerApp.Models;
////using ReimbursementTrackerApp.Models.DTOs;
////using ReimbursementTrackerApp.Models.Enums;
////using ReimbursementTrackerApp.Models.Common;

////[TestFixture]
////public class ExpenseServiceTests
////{
////    private ReimbursementContext _context;
////    private ExpenseService _service;

////    // =====================================================
////    // SETUP
////    // =====================================================
////    [SetUp]
////    public void Setup()
////    {
////        var options = new DbContextOptionsBuilder<ReimbursementContext>()
////            .UseInMemoryDatabase(Guid.NewGuid().ToString())
////            .Options;

////        _context = new ReimbursementContext(options);
////        _service = new ExpenseService(_context);
////    }

////    [TearDown]
////    public void Cleanup()
////    {
////        _context.Database.EnsureDeleted();
////        _context.Dispose();
////    }

////    // =====================================================
////    // 1️⃣ CREATE EXPENSE SUCCESS
////    // =====================================================
////    [Test]
////    public async Task CreateExpense_ShouldCreate_WhenValid()
////    {
////        var category = new ExpenseCategory
////        {
////            CategoryId = "C1",
////            CategoryName = ExpenseCategoryType.Travel,
////            MaxLimit = 5000
////        };

////        _context.ExpenseCategories.Add(category);
////        await _context.SaveChangesAsync();

////        var request = new CreateExpenseRequestDto
////        {
////            CategoryId = "C1",
////            CategoryName = "Travel",
////            Amount = 2000,
////            ExpenseDate = DateTime.Now
////        };

////        var result = await _service.CreateExpense(request, "U1");

////        Assert.IsNotNull(result);
////        Assert.AreEqual("Draft", result.Status);
////        Assert.AreEqual(true, result.CanEdit);
////    }

////    // =====================================================
////    // 2️⃣ CREATE EXPENSE FAILURE - CATEGORY NOT FOUND
////    // =====================================================
////    [Test]
////    public void CreateExpense_ShouldThrow_WhenCategoryNotFound()
////    {
////        var request = new CreateExpenseRequestDto
////        {
////            CategoryId = "Invalid",
////            Amount = 1000,
////            ExpenseDate = DateTime.Now
////        };

////        Assert.ThrowsAsync<Exception>(async () =>
////            await _service.CreateExpense(request, "U1"));
////    }

////    // =====================================================
////    // 3️⃣ CREATE EXPENSE FAILURE - EXCEEDS LIMIT
////    // =====================================================
////    [Test]
////    public async Task CreateExpense_ShouldThrow_WhenExceedsLimit()
////    {
////        var category = new ExpenseCategory
////        {
////            CategoryId = "C2",
////            CategoryName = ExpenseCategoryType.Food,
////            MaxLimit = 1000
////        };

////        _context.ExpenseCategories.Add(category);
////        await _context.SaveChangesAsync();

////        var request = new CreateExpenseRequestDto
////        {
////            CategoryId = "C2",
////            CategoryName = "Food",
////            Amount = 5000,
////            ExpenseDate = DateTime.Now
////        };

////        Assert.ThrowsAsync<Exception>(async () =>
////            await _service.CreateExpense(request, "U1"));
////    }

////    // =====================================================
////    // 4️⃣ SUBMIT EXPENSE SUCCESS
////    // =====================================================
////    [Test]
////    public async Task SubmitExpense_ShouldUpdateStatus_WhenDraft()
////    {
////        var expense = new Expense
////        {
////            ExpenseId = "E1",
////            Status = ExpenseStatus.Draft
////        };

////        _context.Expenses.Add(expense);
////        await _context.SaveChangesAsync();

////        var result = await _service.SubmitExpense("E1");

////        Assert.IsNotNull(result);
////        Assert.AreEqual("Submitted", result.Status);
////    }

////    // =====================================================
////    // 5️⃣ SUBMIT FAILURE - NOT FOUND
////    // =====================================================
////    [Test]
////    public void SubmitExpense_ShouldThrow_WhenNotFound()
////    {
////        Assert.ThrowsAsync<KeyNotFoundException>(async () =>
////            await _service.SubmitExpense("Invalid"));
////    }

////    // =====================================================
////    // 6️⃣ SUBMIT FAILURE - INVALID STATUS
////    // =====================================================
////    [Test]
////    public async Task SubmitExpense_ShouldThrow_WhenNotDraft()
////    {
////        var expense = new Expense
////        {
////            ExpenseId = "E2",
////            Status = ExpenseStatus.Submitted
////        };

////        _context.Expenses.Add(expense);
////        await _context.SaveChangesAsync();

////        Assert.ThrowsAsync<InvalidOperationException>(async () =>
////            await _service.SubmitExpense("E2"));
////    }

////    // =====================================================
////    // 7️⃣ GET EXPENSE BY ID SUCCESS
////    // =====================================================
////    [Test]
////    public async Task GetExpenseById_ShouldReturn_WhenAuthorized()
////    {
////        var expense = new Expense
////        {
////            ExpenseId = "E3",
////            UserId = "U1",
////            Status = ExpenseStatus.Draft
////        };

////        _context.Expenses.Add(expense);
////        await _context.SaveChangesAsync();

////        var result = await _service.GetExpenseById("E3", "U1", "Employee");

////        Assert.IsNotNull(result);
////        Assert.AreEqual("E3", result.ExpenseId);
////    }

////    // =====================================================
////    // 8️⃣ GET EXPENSE BY ID FAILURE - UNAUTHORIZED
////    // =====================================================
////    [Test]
////    public async Task GetExpenseById_ShouldReturnNull_WhenUnauthorized()
////    {
////        var expense = new Expense
////        {
////            ExpenseId = "E4",
////            UserId = "U1",
////            Status = ExpenseStatus.Draft
////        };

////        _context.Expenses.Add(expense);
////        await _context.SaveChangesAsync();

////        var result = await _service.GetExpenseById("E4", "U2", "Employee");

////        Assert.IsNull(result);
////    }

////    // =====================================================
////    // 9️⃣ GET ALL EXPENSES WITH PAGINATION
////    // =====================================================
////    [Test]
////    public async Task GetAllExpenses_ShouldReturnPagedResult()
////    {
////        _context.Expenses.AddRange(
////            new Expense
////            {
////                ExpenseId = "E5",
////                UserId = "U1",
////                ExpenseDate = DateTime.Now,
////                Status = ExpenseStatus.Draft
////            },
////            new Expense
////            {
////                ExpenseId = "E6",
////                UserId = "U1",
////                ExpenseDate = DateTime.Now.AddDays(-1),
////                Status = ExpenseStatus.Draft
////            });

////        await _context.SaveChangesAsync();

////        var pagination = new PaginationParams
////        {
////            PageNumber = 1,
////            PageSize = 1
////        };

////        var result = await _service.GetAllExpenses("U1", "Employee", pagination);

////        Assert.IsNotNull(result);
////        Assert.AreEqual(2, result.TotalRecords);
////        Assert.AreEqual(1, result.Data.Count());
////    }
////}
//using Microsoft.EntityFrameworkCore;
//using NUnit.Framework;
//using ReimbursementTrackerApp.Contexts;
//using ReimbursementTrackerApp.Models;
//using ReimbursementTrackerApp.Models.Common;
//using ReimbursementTrackerApp.Models.DTOs;
//using ReimbursementTrackerApp.Models.Enums;
//using ReimbursementTrackerApp.Services;
//using System;
//using System.Linq;
//using System.Threading.Tasks;

//namespace ReimbursementTrackerTest
//{
//    [TestFixture]
//    public class ExpenseServiceTests
//    {
//        private ReimbursementContext _context = null!;
//        private ExpenseService _service = null!;

//        [SetUp]
//        public void Setup()
//        {
//            var options = new DbContextOptionsBuilder<ReimbursementContext>()
//                .UseInMemoryDatabase(Guid.NewGuid().ToString())
//                .Options;

//            _context = new ReimbursementContext(options);
//            _service = new ExpenseService(_context);
//        }

//        [TearDown]
//        public void TearDown()
//        {
//            _context.Dispose();
//        }

//        // 1. CreateExpense success case
//        [Test]
//        public async Task CreateExpense_ShouldCreate_WhenValid()
//        {
//            var category = new ExpenseCategory
//            {
//                CategoryId = "C1",
//                CategoryName = ExpenseCategoryType.Travel,
//                MaxLimit = 1000m
//            };
//            _context.ExpenseCategories.Add(category);
//            await _context.SaveChangesAsync();

//            var request = new CreateExpenseRequestDto
//            {
//                CategoryId = "C1",
//                CategoryName = "Travel",
//                Amount = 500,
//                ExpenseDate = DateTime.Today
//            };

//            var result = await _service.CreateExpense(request, "User1");

//            Assert.IsNotNull(result);
//            Assert.AreEqual("Travel", result.CategoryName);
//            Assert.AreEqual(500, result.Amount);
//            Assert.AreEqual(ExpenseStatus.Draft.ToString(), result.Status);
//        }

//        // 2. CreateExpense fails if amount > max limit
//        [Test]
//        public void CreateExpense_ShouldThrowException_WhenAmountExceedsLimit()
//        {
//            var category = new ExpenseCategory
//            {
//                CategoryId = "C2",
//                CategoryName = ExpenseCategoryType.Travel,
//                MaxLimit = 1000m
//            };
//            _context.ExpenseCategories.Add(category);
//            _context.SaveChanges();

//            var request = new CreateExpenseRequestDto
//            {
//                CategoryId = "C2",
//                CategoryName = "Travel",
//                Amount = 2000, // exceeds max
//                ExpenseDate = DateTime.Today
//            };

//            Assert.ThrowsAsync<Exception>(async () =>
//                await _service.CreateExpense(request, "User2"),
//                "Amount exceeds limit for Travel. Max allowed: 1000");
//        }

//        // 3. SubmitExpense success case
//        [Test]
//        public async Task SubmitExpense_ShouldSubmit_WhenDraft()
//        {
//            var expense = new Expense
//            {
//                ExpenseId = "E1",
//                UserId = "User1",
//                CategoryId = "C1",
//                CategoryName = "Travel",
//                Amount = 100,
//                ExpenseDate = DateTime.Today,
//                Status = ExpenseStatus.Draft
//            };
//            _context.Expenses.Add(expense);
//            await _context.SaveChangesAsync();

//            var result = await _service.SubmitExpense("E1");

//            Assert.IsNotNull(result);
//            Assert.AreEqual(ExpenseStatus.Submitted.ToString(), result.Status);
//        }

//        // 4. SubmitExpense throws if not draft
//        [Test]
//        public void SubmitExpense_ShouldThrow_WhenNotDraft()
//        {
//            var expense = new Expense
//            {
//                ExpenseId = "E2",
//                UserId = "User1",
//                CategoryId = "C1",
//                CategoryName = "Travel",
//                Amount = 100,
//                ExpenseDate = DateTime.Today,
//                Status = ExpenseStatus.Submitted
//            };
//            _context.Expenses.Add(expense);
//            _context.SaveChanges();

//            Assert.ThrowsAsync<InvalidOperationException>(async () =>
//                await _service.SubmitExpense("E2"),
//                "Only Draft expenses can be submitted.");
//        }

//        // 5. GetExpenseById returns expense for authorized user
//        [Test]
//        public async Task GetExpenseById_ShouldReturnExpense_WhenAuthorized()
//        {
//            // Add category first
//            var category = new ExpenseCategory
//            {
//                CategoryId = "C1",
//                CategoryName = ExpenseCategoryType.Travel,
//                MaxLimit = 1000m
//            };
//            _context.ExpenseCategories.Add(category);

//            // Add expense with proper CategoryId and UserId
//            var expense = new Expense
//            {
//                ExpenseId = "E3",
//                UserId = "User1",
//                CategoryId = "C1",
//                CategoryName = "Travel",
//                Amount = 150,
//                ExpenseDate = DateTime.Today,
//                Status = ExpenseStatus.Draft
//            };
//            _context.Expenses.Add(expense);

//            // Save everything before querying
//            await _context.SaveChangesAsync();

//            // Act
//            var result = await _service.GetExpenseById("E3", "User1", "Employee");

//            // Assert
//            Assert.IsNotNull(result);
//            Assert.AreEqual("E3", result.ExpenseId);
//            Assert.AreEqual("Travel", result.CategoryName);
//        }

//        // 6. GetExpenseById returns null for unauthorized user
//        [Test]
//        public async Task GetExpenseById_ShouldReturnNull_WhenUnauthorized()
//        {
//            var expense = new Expense
//            {
//                ExpenseId = "E4",
//                UserId = "User1",
//                CategoryId = "C1",
//                CategoryName = "Travel",
//                Amount = 150,
//                ExpenseDate = DateTime.Today,
//                Status = ExpenseStatus.Draft
//            };
//            _context.Expenses.Add(expense);
//            await _context.SaveChangesAsync();

//            var result = await _service.GetExpenseById("E4", "User2", "Employee");

//            Assert.IsNull(result);
//        }

//        // 7. GetAllExpenses returns paged result for employee
//        [Test]
//        public async Task GetAllExpenses_ShouldReturnPagedResult_ForEmployee()
//        {
//            var category = new ExpenseCategory
//            {
//                CategoryId = "C1",
//                CategoryName = ExpenseCategoryType.Travel,
//                MaxLimit = 1000m
//            };
//            _context.ExpenseCategories.Add(category);

//            var expense1 = new Expense
//            {
//                ExpenseId = "E5",
//                UserId = "User1",
//                CategoryId = "C1",
//                CategoryName = "Travel",
//                Amount = 100,
//                ExpenseDate = DateTime.Today,
//                Status = ExpenseStatus.Draft
//            };
//            var expense2 = new Expense
//            {
//                ExpenseId = "E6",
//                UserId = "User2",
//                CategoryId = "C1",
//                CategoryName = "Travel",
//                Amount = 200,
//                ExpenseDate = DateTime.Today.AddDays(-1),
//                Status = ExpenseStatus.Draft
//            };
//            _context.Expenses.AddRange(expense1, expense2);
//            await _context.SaveChangesAsync();

//            var paginationParams = new PaginationParams
//            {
//                PageNumber = 1,
//                PageSize = 10
//            };

//            var result = await _service.GetAllExpenses("User1", "Employee", paginationParams);

//            var list = result.Data.ToList();

//            Assert.IsNotNull(result);
//            Assert.AreEqual(1, list.Count);
//            Assert.AreEqual("E5", list[0].ExpenseId);
//        }

//        // 8. GetAllExpenses returns all expenses for admin
//        [Test]
//        public async Task GetAllExpenses_ShouldReturnAll_ForAdmin()
//        {
//            var category = new ExpenseCategory
//            {
//                CategoryId = "C1",
//                CategoryName = ExpenseCategoryType.Travel,
//                MaxLimit = 1000m
//            };
//            _context.ExpenseCategories.Add(category);

//            var expense1 = new Expense
//            {
//                ExpenseId = "E7",
//                UserId = "User1",
//                CategoryId = "C1",
//                CategoryName = "Travel",
//                Amount = 100,
//                ExpenseDate = DateTime.Today,
//                Status = ExpenseStatus.Draft
//            };
//            var expense2 = new Expense
//            {
//                ExpenseId = "E8",
//                UserId = "User2",
//                CategoryId = "C1",
//                CategoryName = "Travel",
//                Amount = 200,
//                ExpenseDate = DateTime.Today.AddDays(-1),
//                Status = ExpenseStatus.Draft
//            };
//            _context.Expenses.AddRange(expense1, expense2);
//            await _context.SaveChangesAsync();

//            var paginationParams = new PaginationParams
//            {
//                PageNumber = 1,
//                PageSize = 10
//            };

//            var result = await _service.GetAllExpenses("", "Admin", paginationParams);

//            var list = result.Data.ToList();

//            Assert.IsNotNull(result);
//            Assert.AreEqual(2, list.Count);
//        }
//    }
//}