
using Accounting.Application.Abstractions;
using Accounting.CashManagement.Application.Statements.DTOs;
using Accounting.CashManagement.Domain.Statements.Entities;
using Accounting.CashManagement.Domain.Statements.Enums;
using Accounting.CashManagement.Domain.Statements.Interfaces;
using Accounting.Domain.Common.Interfaces;

namespace Accounting.CashManagement.Application.Statements.Services;

public sealed class RejectAutomatedBankReconciliationService
{
    private readonly IBankStatementRepository _statementRepository;
    private readonly IAutomatedBankReconciliationAuditLogRepository _auditRepository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;
    private readonly IUnitOfWork _unitOfWork;

    public RejectAutomatedBankReconciliationService(
        IBankStatementRepository statementRepository,
        IAutomatedBankReconciliationAuditLogRepository auditRepository,
        ITenantContext tenantContext,
        ICompanyContext companyContext,
        IUnitOfWork unitOfWork)
    {
        _statementRepository = statementRepository;
        _auditRepository = auditRepository;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
        _unitOfWork = unitOfWork;
    }

    public async Task<AutomatedBankReconciliationAuditResponse> ExecuteAsync(
        Guid statementId,
        Guid lineId,
        RejectAutomatedBankReconciliationRequest request,
        Guid performedByUserId,
        CancellationToken cancellationToken = default)
    {
        if (statementId == Guid.Empty || lineId == Guid.Empty)
            throw new ArgumentException(
                "Statement and line IDs are required.");

        ArgumentNullException.ThrowIfNull(request);

        if (request.CandidateId == Guid.Empty ||
            performedByUserId == Guid.Empty)
        {
            throw new ArgumentException(
                "Candidate and user IDs are required.");
        }

        if (string.IsNullOrWhiteSpace(request.Reason))
            throw new ArgumentException(
                "A rejection reason is required.");

        var reason = request.Reason.Trim();

        if (reason.Length > 500)
            throw new ArgumentException(
                "Rejection reason cannot exceed 500 characters.");

        var isCashTransaction = string.Equals(
            request.CandidateType,
            "CashTransaction",
            StringComparison.OrdinalIgnoreCase);

        var isBankTransfer = string.Equals(
            request.CandidateType,
            "BankTransfer",
            StringComparison.OrdinalIgnoreCase);

        if (!isCashTransaction && !isBankTransfer)
            throw new ArgumentException("Unsupported candidate type.");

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

            if (statement.Status != BankStatementStatus.Imported &&
                statement.Status != BankStatementStatus.PartiallyReconciled)
            {
                throw new InvalidOperationException(
                    "Only imported or partially reconciled statements can have proposals rejected.");
            }

            var line = statement.Lines.FirstOrDefault(
                x => x.Id == lineId);

            if (line is null)
                throw new KeyNotFoundException(
                    "Bank statement line was not found.");

            if (line.Status != BankStatementLineStatus.Unmatched)
                throw new InvalidOperationException(
                    "Only unmatched statement lines can have proposals rejected.");

            var candidateType = isCashTransaction
                ? "CashTransaction"
                : "BankTransfer";

            var alreadyDecided = await _auditRepository.HasDecisionAsync(
                line.Id,
                request.CandidateId,
                candidateType,
                tenantId,
                companyId,
                ct);

            if (alreadyDecided)
            {
                throw new InvalidOperationException(
                    "A decision has already been recorded for this candidate and statement line.");
            }

            string candidateNumber;

            if (isCashTransaction)
            {
                var candidate =
                    await _statementRepository.GetCashTransactionForMatchingAsync(
                        request.CandidateId,
                        tenantId,
                        companyId,
                        statement.AccountingBookId,
                        statement.BankAccountId,
                        ct);

                if (candidate is null)
                    throw new InvalidOperationException(
                        "The posted cash transaction was not found for this bank account.");

                candidateNumber = candidate.TransactionNumber;
            }
            else
            {
                var candidate =
                    await _statementRepository.GetBankTransferForMatchingAsync(
                        request.CandidateId,
                        tenantId,
                        companyId,
                        statement.AccountingBookId,
                        statement.BankAccountId,
                        ct);

                if (candidate is null)
                    throw new InvalidOperationException(
                        "The posted bank transfer was not found for this bank account.");

                candidateNumber = candidate.TransferNumber;
            }

            var auditLog = new AutomatedBankReconciliationAuditLog(
                tenantId,
                companyId,
                statement.AccountingBookId,
                statement.Id,
                line.Id,
                request.CandidateId,
                candidateType,
                candidateNumber,
                0,
                "Rejected",
                reason,
                performedByUserId);

            await _auditRepository.AddAsync(auditLog, ct);
            await _statementRepository.SaveChangesAsync(ct);

            return new AutomatedBankReconciliationAuditResponse(
                auditLog.Id,
                auditLog.BankStatementId,
                auditLog.BankStatementLineId,
                auditLog.CandidateId,
                auditLog.CandidateType,
                auditLog.CandidateNumber,
                auditLog.ConfidenceScore,
                auditLog.Action,
                auditLog.Reason,
                auditLog.PerformedByUserId,
                auditLog.PerformedAtUtc);
        }, cancellationToken);
    }
}
