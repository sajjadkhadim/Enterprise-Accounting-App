
using Accounting.CashManagement.Application.BankAccounts.DTOs;
using Accounting.CashManagement.Domain.BankAccounts.Interfaces;
using Accounting.Domain.Common.Interfaces;

namespace Accounting.CashManagement.Application.BankAccounts.Services;

public sealed class BankAccountStatusAuditHistoryService
{
    private readonly IBankAccountStatusAuditLogRepository _repository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public BankAccountStatusAuditHistoryService(
        IBankAccountStatusAuditLogRepository repository,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _repository = repository;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    public async Task<IReadOnlyList<BankAccountStatusAuditLogResponse>> ExecuteAsync(
        Guid bankAccountId,
        CancellationToken cancellationToken = default)
    {
        if (bankAccountId == Guid.Empty)
            throw new ArgumentException("Bank account ID is required.");

        var tenantId = _tenantContext.TenantId;
        var companyId = _companyContext.CompanyId;

        if (tenantId is null || tenantId == Guid.Empty)
            throw new UnauthorizedAccessException("Tenant context is required.");

        if (companyId is null || companyId == Guid.Empty)
            throw new UnauthorizedAccessException("Company context is required.");

        var logs = await _repository.GetByBankAccountIdAsync(
            bankAccountId,
            tenantId.Value,
            companyId.Value,
            cancellationToken);

        return logs.Select(x => new BankAccountStatusAuditLogResponse(
            x.Id,
            x.BankAccountId,
            x.AccountName,
            x.PreviousStatus,
            x.NewStatus,
            x.PerformedByUserId,
            x.PerformedAtUtc,
            x.Comments)).ToList();
    }
}
