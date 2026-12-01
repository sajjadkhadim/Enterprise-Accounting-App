using Accounting.Application.Abstractions;
using Accounting.CashManagement.Application.Statements.DTOs;
using Accounting.CashManagement.Domain.Statements.Entities;
using Accounting.CashManagement.Domain.Statements.Interfaces;
using Accounting.Domain.Common.Interfaces;

namespace Accounting.CashManagement.Application.Statements.Services;

public sealed class ReinstateBankStatementLineService
{
    private readonly IBankStatementRepository _statementRepository;
    private readonly IBankStatementExceptionHistoryRepository _historyRepository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;
    private readonly IUnitOfWork _unitOfWork;

    public ReinstateBankStatementLineService(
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

    public async Task<ReinstateBankStatementLineResponse> ExecuteAsync(
        Guid statementId,
        Guid lineId,
        ReinstateBankStatementLineRequest request,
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
                "A reinstatement reason is required.", nameof(request));

        if (request.Reason.Trim().Length > 500)
            throw new ArgumentException(
                "Reinstatement reason cannot exceed 500 characters.",
                nameof(request));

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

            var originalIgnoreReason = line.IgnoreReason;
            var originalResolvedByUserId = line.ResolvedByUserId;
            var originalResolvedAtUtc = line.ResolvedAtUtc;

            if (originalIgnoreReason is null ||
                originalResolvedByUserId is null ||
                originalResolvedAtUtc is null)
            {
                throw new InvalidOperationException(
                    "The statement line does not contain its original ignore details.");
            }

            line.Reinstate();

            var history = new BankStatementExceptionHistory(
                tenantId,
                companyId,
                statement.AccountingBookId,
                statement.Id,
                line.Id,
                "Reinstated",
                request.Reason,
                performedByUserId);

            await _historyRepository.AddAsync(history, ct);
            await _statementRepository.SaveChangesAsync(ct);

            return new ReinstateBankStatementLineResponse(
                line.Id,
                line.BankStatementId,
                line.LineNumber,
                line.Status,
                originalIgnoreReason,
                originalResolvedByUserId.Value,
                originalResolvedAtUtc.Value,
                history.Reason,
                history.PerformedByUserId,
                history.PerformedAtUtc);
        }, cancellationToken);
    }
}