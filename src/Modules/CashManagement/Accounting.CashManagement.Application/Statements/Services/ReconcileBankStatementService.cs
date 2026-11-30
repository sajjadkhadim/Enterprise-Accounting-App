
using Accounting.Application.Abstractions;
using Accounting.CashManagement.Application.Statements.DTOs;
using Accounting.CashManagement.Domain.Reconciliation.Entities;
using Accounting.CashManagement.Domain.Reconciliation.Interfaces;
using Accounting.CashManagement.Domain.Statements.Enums;
using Accounting.CashManagement.Domain.Statements.Interfaces;
using Accounting.Domain.Common.Interfaces;

namespace Accounting.CashManagement.Application.Statements.Services;

public sealed class ReconcileBankStatementService
{
    private readonly IBankStatementRepository _statementRepository;
    private readonly IBankReconciliationAuditLogRepository _auditLogRepository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;
    private readonly IUnitOfWork _unitOfWork;

    public ReconcileBankStatementService(
        IBankStatementRepository statementRepository,
        IBankReconciliationAuditLogRepository auditLogRepository,
        ITenantContext tenantContext,
        ICompanyContext companyContext,
        IUnitOfWork unitOfWork)
    {
        _statementRepository = statementRepository;
        _auditLogRepository = auditLogRepository;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
        _unitOfWork = unitOfWork;
    }

    public async Task<ReconcileBankStatementResponse> ExecuteAsync(
        Guid statementId,
        ReconcileBankStatementRequest request,
        Guid performedByUserId,
        CancellationToken cancellationToken = default)
    {
        if (statementId == Guid.Empty)
            throw new ArgumentException(
                "Bank statement ID is required.", nameof(statementId));

        if (performedByUserId == Guid.Empty)
            throw new ArgumentException(
                "Performing user ID is required.", nameof(performedByUserId));

        ArgumentNullException.ThrowIfNull(request);

        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            throw new InvalidOperationException(
                "Tenant and company contexts are required.");

        return await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var tenantId = _tenantContext.TenantId!.Value;
            var companyId = _companyContext.CompanyId!.Value;

            var statement = await _statementRepository.GetForUpdateAsync(
                statementId,
                tenantId,
                companyId,
                ct);

            if (statement is null)
                throw new KeyNotFoundException(
                    "Bank statement was not found.");

            var previousStatus = statement.Status;

            var calculatedClosingBalance =
                statement.OpeningBalance +
                statement.Lines.Sum(x => x.Debit) -
                statement.Lines.Sum(x => x.Credit);

            var difference = decimal.Round(
                statement.ClosingBalance - calculatedClosingBalance,
                2);

            if (difference != 0m && !request.ConfirmBalanceDifference)
            {
                throw new InvalidOperationException(
                    $"Statement balance does not match. " +
                    $"Expected closing balance: {statement.ClosingBalance:N2}; " +
                    $"calculated closing balance: {calculatedClosingBalance:N2}; " +
                    $"difference: {difference:N2}. " +
                    "Confirm the difference explicitly to continue.");
            }

            statement.Reconcile();

            var auditLog = new BankReconciliationAuditLog(
                tenantId,
                companyId,
                statement.AccountingBookId,
                statement.Id,
                statement.StatementNumber,
                "Reconciled",
                (int)previousStatus,
                (int)statement.Status,
                performedByUserId,
                statement.OpeningBalance,
                statement.ClosingBalance,
                calculatedClosingBalance,
                difference,
                request.ConfirmBalanceDifference);

            await _auditLogRepository.AddAsync(auditLog, ct);

            await _statementRepository.SaveChangesAsync(ct);

            return new ReconcileBankStatementResponse(
                statement.Id,
                statement.StatementNumber,
                statement.Status,
                statement.Lines.Count,
                statement.Lines.Count(
                    x => x.Status == BankStatementLineStatus.Reconciled),
                statement.Lines.Count(
                    x => x.Status == BankStatementLineStatus.Ignored),
                statement.OpeningBalance,
                statement.ClosingBalance,
                calculatedClosingBalance,
                difference);
        }, cancellationToken);
    }
}
