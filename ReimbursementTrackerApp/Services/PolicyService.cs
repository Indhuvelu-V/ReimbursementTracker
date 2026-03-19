

using ReimbursementTrackerApp.Interfaces;
using ReimbursementTrackerApp.Models;
using ReimbursementTrackerApp.Models.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class PolicyService : IPolicyService
{
    private readonly IRepository<string, Policy> _repository;
    private readonly IAuditLogService _auditLogService;

    public PolicyService(IRepository<string, Policy> repository, IAuditLogService auditLogService)
    {
        _repository = repository;
        _auditLogService = auditLogService;
    }

    // =====================================================
    // 🔹 Get All Policies
    // =====================================================
    public async Task<IEnumerable<CreatePolicyResponseDto>> GetAllPoliciesAsync()
    {
        try
        {
            var policies = await _repository.GetAllAsync();

            // Audit log for fetching all policies
            await _auditLogService.CreateLog(new CreateAuditLogsRequestDto
            {
                Action = "Fetched all policies",
                Description = $"Total policies fetched: {policies?.Count() ?? 0}"
                 //Action = $"Fetched all policies. Total policies fetched: {policies?.Count() ?? 0}"  --  if use this line remove description in auditrequest 

            });

            return policies?.Select(p => new CreatePolicyResponseDto
            {
                PolicyId = p.PolicyId,
                CategoryId = p.CategoryId,
               
                Description = p.Description,
                CategoryName = p.CategoryName
            }).ToList() ?? new List<CreatePolicyResponseDto>();
        }
        catch (Exception ex)
        {
            throw new Exception("Unexpected error while fetching policies.", ex);
        }
    }
}