
using Accounting.Purchasing.Application.Approvals.DTOs;
using Accounting.Purchasing.Application.Approvals.Interfaces;
using Accounting.Purchasing.Domain.Approvals.Entities;
using Accounting.Purchasing.Domain.Approvals.Interfaces;

namespace Accounting.Purchasing.Application.Approvals.Services;

public sealed class ApprovalPolicyService : IApprovalPolicyService
{
    private readonly IApprovalPolicyRepository _repository;

    public ApprovalPolicyService(IApprovalPolicyRepository repository)
    {
        _repository = repository;
    }

    public async Task<ApprovalPolicyResponse> CreateAsync(
        Guid tenantId,
        Guid companyId,
        SaveApprovalPolicyRequest request,
        CancellationToken cancellationToken = default)
    {
        ValidateRequest(tenantId, companyId, request);

        var policy = new ApprovalPolicy(
            tenantId,
            companyId,
            request.PolicyName,
            request.DocumentType);

        AddSteps(policy, request.Steps);

        await _repository.AddAsync(policy, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);

        return Map(policy);
    }

    public async Task<ApprovalPolicyResponse?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid policyId,
        CancellationToken cancellationToken = default)
    {
        var policy = await _repository.GetByIdAsync(
            tenantId, companyId, policyId, cancellationToken);

        return policy is null ? null : Map(policy);
    }

    public async Task<ApprovalPolicyResponse?> GetActiveByDocumentTypeAsync(
        Guid tenantId,
        Guid companyId,
        string documentType,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(documentType))
            throw new ArgumentException("Document type is required.");

        var policy = await _repository.GetActiveByDocumentTypeAsync(
            tenantId, companyId, documentType.Trim(), cancellationToken);

        return policy is null ? null : Map(policy);
    }

    public async Task<ApprovalPolicyResponse> UpdateAsync(
        Guid tenantId,
        Guid companyId,
        Guid policyId,
        SaveApprovalPolicyRequest request,
        CancellationToken cancellationToken = default)
    {
        ValidateRequest(tenantId, companyId, request);

        var policy = await GetRequiredAsync(
            tenantId, companyId, policyId, cancellationToken);

        if (policy.IsActive)
            throw new InvalidOperationException(
                "Deactivate the approval policy before updating it.");

        foreach (var step in policy.Steps.ToList())
            policy.RemoveStep(step.StepNumber);

        AddSteps(policy, request.Steps);

        // PolicyName and DocumentType are immutable in the current domain entity.
        // This operation updates the approval steps only.

        await _repository.SaveChangesAsync(cancellationToken);
        return Map(policy);
    }

    public async Task<ApprovalPolicyResponse> ActivateAsync(
        Guid tenantId,
        Guid companyId,
        Guid policyId,
        CancellationToken cancellationToken = default)
    {
        var policy = await GetRequiredAsync(
            tenantId, companyId, policyId, cancellationToken);

        var existing = await _repository.GetActiveByDocumentTypeAsync(
            tenantId, companyId, policy.DocumentType, cancellationToken);

        if (existing is not null && existing.Id != policy.Id)
            throw new InvalidOperationException(
                "Another active policy already exists for this document type.");

        policy.Activate();
        await _repository.SaveChangesAsync(cancellationToken);

        return Map(policy);
    }

    public async Task<ApprovalPolicyResponse> DeactivateAsync(
        Guid tenantId,
        Guid companyId,
        Guid policyId,
        CancellationToken cancellationToken = default)
    {
        var policy = await GetRequiredAsync(
            tenantId, companyId, policyId, cancellationToken);

        policy.Deactivate();
        await _repository.SaveChangesAsync(cancellationToken);

        return Map(policy);
    }

    private async Task<ApprovalPolicy> GetRequiredAsync(
        Guid tenantId,
        Guid companyId,
        Guid policyId,
        CancellationToken cancellationToken)
    {
        if (tenantId == Guid.Empty || companyId == Guid.Empty ||
            policyId == Guid.Empty)
            throw new ArgumentException("Tenant, company, and policy IDs are required.");

        return await _repository.GetByIdAsync(
            tenantId, companyId, policyId, cancellationToken)
            ?? throw new InvalidOperationException("Approval policy was not found.");
    }

    private static void ValidateRequest(
        Guid tenantId,
        Guid companyId,
        SaveApprovalPolicyRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (tenantId == Guid.Empty || companyId == Guid.Empty)
            throw new ArgumentException("Tenant and company IDs are required.");

        if (string.IsNullOrWhiteSpace(request.PolicyName))
            throw new ArgumentException("Policy name is required.");

        if (string.IsNullOrWhiteSpace(request.DocumentType))
            throw new ArgumentException("Document type is required.");

        if (request.Steps is null || request.Steps.Count == 0)
            throw new InvalidOperationException(
                "An approval policy must contain at least one step.");
    }

    private static void AddSteps(
        ApprovalPolicy policy,
        IReadOnlyCollection<SaveApprovalPolicyStepRequest> steps)
    {
        var orderedSteps = steps.OrderBy(x => x.StepNumber).ToList();

        if (orderedSteps.Any(x => x is null))
            throw new ArgumentException("Approval steps cannot contain null values.");

        if (orderedSteps.Select(x => x.StepNumber).Distinct().Count()
            != orderedSteps.Count)
            throw new InvalidOperationException(
                "Approval step numbers must be unique.");

        foreach (var step in orderedSteps)
        {
            policy.AddStep(new ApprovalPolicyStep(
                step.StepNumber,
                step.AssignedApproverUserId));
        }
    }

    private static ApprovalPolicyResponse Map(ApprovalPolicy policy)
    {
        return new ApprovalPolicyResponse
        {
            Id = policy.Id,
            CompanyId = policy.CompanyId,
            PolicyName = policy.PolicyName,
            DocumentType = policy.DocumentType,
            IsActive = policy.IsActive,
            CreatedAtUtc = policy.CreatedAtUtc,
            UpdatedAtUtc = policy.UpdatedAtUtc,
            Steps = policy.Steps
                .OrderBy(x => x.StepNumber)
                .Select(x => new ApprovalPolicyStepResponse
                {
                    Id = x.Id,
                    StepNumber = x.StepNumber,
                    AssignedApproverUserId = x.AssignedApproverUserId
                })
                .ToList()
        };
    }
}
