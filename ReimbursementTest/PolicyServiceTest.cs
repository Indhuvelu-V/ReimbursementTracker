//using NUnit.Framework;
//using Microsoft.EntityFrameworkCore;
//using ReimbursementTrackerApp.Contexts;
//using ReimbursementTrackerApp.Services;
//using ReimbursementTrackerApp.Models;
//using ReimbursementTrackerApp.Models.DTOs;
//using System;
//using System.Collections.Generic;
//using System.Threading.Tasks;
//using System.Linq;

//[TestFixture]
//public class PolicyServiceTests
//{
//    private ReimbursementContext _context;
//    private PolicyService _service;

//    [SetUp]
//    public void Setup()
//    {
//        var options = new DbContextOptionsBuilder<ReimbursementContext>()
//            .UseInMemoryDatabase(Guid.NewGuid().ToString())
//            .Options;

//        _context = new ReimbursementContext(options);
//        _service = new PolicyService(_context);
//    }

//    [TearDown]
//    public void Cleanup()
//    {
//        _context.Database.EnsureDeleted();
//        _context.Dispose();
//    }

//    // =====================================================
//    // 1️⃣ GET ALL POLICIES SUCCESS
//    // =====================================================
//    [Test]
//    public async Task GetAllPoliciesAsync_ShouldReturnPolicies()
//    {
//        _context.Policies.Add(new Policy
//        {
//            PolicyId = "P1",
//            CategoryId = "C1",
//            Description = "Travel Policy",
//            CategoryName = "Travel"
//        });

//        _context.Policies.Add(new Policy
//        {
//            PolicyId = "P2",
//            CategoryId = "C2",
//            Description = "Food Policy",
//            CategoryName = "Food"
//        });

//        await _context.SaveChangesAsync();

//        var result = await _service.GetAllPoliciesAsync();

//        Assert.IsNotNull(result);
//        Assert.AreEqual(2, result.Count());
//        Assert.IsTrue(result.Any(p => p.CategoryName == "Travel"));
//        Assert.IsTrue(result.Any(p => p.CategoryName == "Food"));
//    }

//    // =====================================================
//    // 2️⃣ SIMULATE EXCEPTION
//    // =====================================================
//    [Test]
//    public void GetAllPoliciesAsync_ShouldThrowException_OnDatabaseError()
//    {
//        // Simulate DB disposal before call
//        _context.Dispose();

//        Assert.ThrowsAsync<Exception>(async () => await _service.GetAllPoliciesAsync());
//    }
//}
using NUnit.Framework;
using Microsoft.EntityFrameworkCore;
using ReimbursementTrackerApp.Contexts;
using ReimbursementTrackerApp.Services;
using ReimbursementTrackerApp.Models;
using ReimbursementTrackerApp.Models.DTOs;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

[TestFixture]
public class PolicyServiceTests
{
    private ReimbursementContext _context = null!;
    private PolicyService _service = null!;

    [SetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<ReimbursementContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _context = new ReimbursementContext(options);
        _service = new PolicyService(_context);
    }

    [TearDown]
    public void TearDown()
    {
        _context.Dispose();
    }

    // No TearDown disposing the context here — let NUnit handle cleanup.

    [Test]
    public async Task GetAllPoliciesAsync_ShouldReturnPolicies()
    {
        // Arrange
        _context.Policies.Add(new Policy
        {
            PolicyId = "P1",
            CategoryId = "C1",
            Description = "Travel Policy",
            CategoryName = "Travel"
        });

        _context.Policies.Add(new Policy
        {
            PolicyId = "P2",
            CategoryId = "C2",
            Description = "Food Policy",
            CategoryName = "Food"
        });

        await _context.SaveChangesAsync();

        // Act
        var result = await _service.GetAllPoliciesAsync();

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(2, result.Count());
        Assert.IsTrue(result.Any(p => p.CategoryName == "Travel"));
        Assert.IsTrue(result.Any(p => p.CategoryName == "Food"));
    }

    [Test]
    public void GetAllPoliciesAsync_ShouldThrowException_OnDatabaseError()
    {
        // Dispose the context to simulate DB failure
        _context.Dispose();

        // Act & Assert
        Assert.ThrowsAsync<Exception>(async () => await _service.GetAllPoliciesAsync());
    }
}