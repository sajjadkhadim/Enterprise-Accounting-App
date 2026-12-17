
using Accounting.Inventory.Application.Accounting.Interfaces;
using Accounting.Inventory.Application.Valuation.DTOs;
using Accounting.Inventory.Application.Valuation.Interfaces;
using Accounting.Inventory.Domain.Accounting.Interfaces;
using Accounting.Inventory.Domain.Valuation.Entities;
using Accounting.Inventory.Domain.Valuation.Interfaces;

namespace Accounting.Inventory.Application.Valuation.Services;

public sealed class InventoryCostingPolicyService
    : IInventoryCostingPolicyService
{
    private readonly IInventoryCostingPolicyRepository _policyRepository;
    private readonly IInventoryAccountingBookRepository _accountingBookRepository;

    public InventoryCostingPolicyService(
        IInventoryCostingPolicyRepository policyRepository,
        IInventoryAccountingBookRepository accountingBookRepository)
    {
        _policyRepository = policyRepository;
        _accountingBookRepository = accountingBookRepository;
    }

    public async Task<InventoryCostingPolicyResponse> SaveAsync(
        Guid tenantId,
        Guid companyId,
        SaveInventoryCostingPolicyRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (tenantId == Guid.Empty || companyId == Guid.Empty)
            throw new ArgumentException("Tenant and company IDs are required.");

        if (request.AccountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID is required.");

        var isActiveBook =
            await _accountingBookRepository.IsActiveForCompanyAsync(
                tenantId,
                companyId,
                request.AccountingBookId,
                cancellationToken);

        if (!isActiveBook)
            throw new InvalidOperationException(
                "The accounting book does not exist, is inactive, or does not belong to this company.");

        var policy = await _policyRepository.GetByAccountingBookAsync(
            tenantId,
            companyId,
            request.AccountingBookId,
            cancellationToken);

        if (policy is null)
        {
            policy = new InventoryCostingPolicy(
                tenantId,
                companyId,
                request.AccountingBookId,
                request.CostingMethod);

            await _policyRepository.AddAsync(policy, cancellationToken);
        }
        else
        {
            policy.UpdateCostingMethod(request.CostingMethod);

            if (!policy.IsActive)
                policy.Activate();
        }

        await _policyRepository.SaveChangesAsync(cancellationToken);

        return Map(policy);
    }

    public async Task<InventoryCostingPolicyResponse?> GetAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default)
    {
        var policy = await _policyRepository.GetByAccountingBookAsync(
            tenantId,
            companyId,
            accountingBookId,
            cancellationToken);

        return policy is null ? null : Map(policy);
    }

    public async Task DeactivateAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default)
    {
        var policy = await _policyRepository.GetByAccountingBookAsync(
            tenantId,
            companyId,
            accountingBookId,
            cancellationToken);

        if (policy is null)
            throw new KeyNotFoundException(
                "Inventory costing policy was not found.");

        policy.Deactivate();

        await _policyRepository.SaveChangesAsync(cancellationToken);
    }

    private static InventoryCostingPolicyResponse Map(
        InventoryCostingPolicy policy)
    {
        return new InventoryCostingPolicyResponse
        {
            Id = policy.Id,
            CompanyId = policy.CompanyId,
            AccountingBookId = policy.AccountingBookId,
            CostingMethod = policy.CostingMethod,
            IsActive = policy.IsActive,
            CreatedAtUtc = policy.CreatedAtUtc,
            UpdatedAtUtc = policy.UpdatedAtUtc
        };
    }
}
