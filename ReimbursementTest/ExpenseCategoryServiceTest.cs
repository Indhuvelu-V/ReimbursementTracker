using NUnit.Framework;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;
using System.Linq;
using ReimbursementTrackerApp.Services;
using ReimbursementTrackerApp.Contexts;
using ReimbursementTrackerApp.Models;
using ReimbursementTrackerApp.Models.DTOs;
using ReimbursementTrackerApp.Models.Enums;

[TestFixture]
public class ExpenseCategoryServiceTests
{
    private ReimbursementContext _context;
    private ExpenseCategoryService _service;

    [SetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<ReimbursementContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _context = new ReimbursementContext(options);
        _service = new ExpenseCategoryService(_context);
    }

    [TearDown]
    public void Cleanup()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }

    // ==========================================
    // ✅ 1️⃣ UpdateCategoryLimit - Success
    // ==========================================
    [Test]
    public async Task UpdateCategoryLimit_ShouldUpdate_WhenValid()
    {
        // Arrange
        var category = new ExpenseCategory
        {
            CategoryId = "C1",
            CategoryName = ExpenseCategoryType.Travel,
            MaxLimit = 1000
        };

        _context.ExpenseCategories.Add(category);
        await _context.SaveChangesAsync();

        var request = new CreateExpenseCategoryRequestDto
        {
            CategoryName = ExpenseCategoryType.Travel,
            MaxLimit = 2000
        };

        // Act
        var result = await _service.UpdateCategoryLimit(request);

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(2000, result.MaxLimit);

        var updated = await _context.ExpenseCategories.FirstAsync();
        Assert.AreEqual(2000, updated.MaxLimit);
    }

    // ==========================================
    // ❌ 2️⃣ UpdateCategoryLimit - Category Not Found
    // ==========================================
    [Test]
    public void UpdateCategoryLimit_ShouldThrow_WhenCategoryNotFound()
    {
        var request = new CreateExpenseCategoryRequestDto
        {
            CategoryName = ExpenseCategoryType.Food,
            MaxLimit = 1500
        };

        Assert.ThrowsAsync<KeyNotFoundException>(async () =>
            await _service.UpdateCategoryLimit(request));
    }

    // ==========================================
    // ❌ 3️⃣ UpdateCategoryLimit - Invalid MaxLimit
    // ==========================================
    [Test]
    public async Task UpdateCategoryLimit_ShouldThrow_WhenMaxLimitInvalid()
    {
        var category = new ExpenseCategory
        {
            CategoryId = "C2",
            CategoryName = ExpenseCategoryType.Food,
            MaxLimit = 1000
        };

        _context.ExpenseCategories.Add(category);
        await _context.SaveChangesAsync();

        var request = new CreateExpenseCategoryRequestDto
        {
            CategoryName = ExpenseCategoryType.Food,
            MaxLimit = 0
        };

        Assert.ThrowsAsync<ArgumentException>(async () =>
            await _service.UpdateCategoryLimit(request));
    }

    // ==========================================
    // ✅ 4️⃣ GetAllCategories
    // ==========================================
    [Test]
    public async Task GetAllCategories_ShouldReturnAll()
    {
        _context.ExpenseCategories.AddRange(
            new ExpenseCategory
            {
                CategoryId = "C1",
                CategoryName = ExpenseCategoryType.Travel,
                MaxLimit = 1000
            },
            new ExpenseCategory
            {
                CategoryId = "C2",
                CategoryName = ExpenseCategoryType.Food,
                MaxLimit = 500
            });

        await _context.SaveChangesAsync();

        var result = await _service.GetAllCategories();

        Assert.AreEqual(2, result.Count);
    }

    // ==========================================
    // ✅ 5️⃣ GetCategoryByType - Success
    // ==========================================
    [Test]
    public async Task GetCategoryByType_ShouldReturnCategory_WhenExists()
    {
        _context.ExpenseCategories.Add(new ExpenseCategory
        {
            CategoryId = "C1",
            CategoryName = ExpenseCategoryType.Travel,
            MaxLimit = 1000
        });

        await _context.SaveChangesAsync();

        var result = await _service.GetCategoryByType(ExpenseCategoryType.Travel);

        Assert.IsNotNull(result);
        Assert.AreEqual("Travel", result.CategoryName);
    }

    // ==========================================
    // ❌ 6️⃣ GetCategoryByType - Not Found
    // ==========================================
    [Test]
    public void GetCategoryByType_ShouldThrow_WhenNotFound()
    {
        Assert.ThrowsAsync<KeyNotFoundException>(async () =>
            await _service.GetCategoryByType(ExpenseCategoryType.Travel));
    }
}