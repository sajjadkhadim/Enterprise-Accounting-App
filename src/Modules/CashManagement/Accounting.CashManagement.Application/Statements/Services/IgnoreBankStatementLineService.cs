using Accounting.Application.Abstractions;
using Accounting.CashManagement.Application.Statements.DTOs;
using Accounting.CashManagement.Domain.Statements.Entities;
using Accounting.CashManagement.Domain.Statements.Interfaces;
using Accounting.Domain.Common.Interfaces;

namespace Accounting.CashManagement.Application.Statements.Services;

public sealed class IgnoreBankStatementLineService
{
    private readonly IBankStatementRepository _statementRepository;
    private readonly IBankStatementExceptionHistoryRepository _historyRepository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;
    private readonly IUnitOfWork _unitOfWork;

    public IgnoreBankStatementLineService(
        IBankStatementRepository statementRepository,
        IBankStatementExceptionHistoryRepository historyRepository,
        ITenantContext tenantContext,
        ICompanyContext companyContext,
        IUnitOfWork unitOfWork)
    {
        _statementRepository = statementRepository;
        _historyRepository = historyRepository;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
        _unitOfWork = unitOfWork;
    }

    public async Task<IgnoreBankStatementLineResponse> ExecuteAsync(
        Guid statementId,
        Guid lineId,
        IgnoreBankStatementLineRequest request,
        Guid performedByUserId,
        CancellationToken cancellationToken = default)
    {
        if (statementId == Guid.Empty)
            throw new ArgumentException(
                "Bank statement ID is required.", nameof(statementId));

        if (lineId == Guid.Empty)
            throw new ArgumentException(
                "Bank statement line ID is required.", nameof(lineId));

        ArgumentNullException.ThrowIfNull(request);

        if (string.IsNullOrWhiteSpace(request.Reason))
            throw new ArgumentException(
                "An ignore reason is required.", nameof(request));

        if (performedByUserId == Guid.Empty)
            throw new ArgumentException(
                "Performing user ID is required.", nameof(performedByUserId));

        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            throw new InvalidOperationException(
                "Tenant and company contexts are required.");

        return await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var tenantId = _tenantContext.TenantId!.Value;
            var companyId = _companyContext.CompanyId!.Value;

            var statement = await _statementRepository.GetForUpdateAsync(
                statementId, tenantId, companyId, ct);

            if (statement is null)
                throw new KeyNotFoundException(
                    "Bank statement was not found.");

            var line = statement.Lines.FirstOrDefault(x => x.Id == lineId);

            if (line is null)
                throw new KeyNotFoundException(
                    "Bank statement line was not found.");

            line.Ignore(request.Reason, performedByUserId);

            var history = new BankStatementExceptionHistory(
                tenantId,
                companyId,
                statement.AccountingBookId,
                statement.Id,
                line.Id,
                "Ignored",
                request.Reason,
                performedByUserId);

            await _historyRepository.AddAsync(history, ct);
            await _statementRepository.SaveChangesAsync(ct);

            return new IgnoreBankStatementLineResponse(
                line.Id,
                line.BankStatementId,
                line.LineNumber,
                line.Status,
                line.IgnoreReason!,
                line.ResolvedByUserId!.Value,
                line.ResolvedAtUtc!.Value);
        }, cancellationToken);
    }
}