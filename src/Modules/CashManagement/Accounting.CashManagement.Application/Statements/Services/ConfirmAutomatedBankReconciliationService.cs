
using Accounting.Application.Abstractions;
using Accounting.CashManagement.Application.Statements.DTOs;
using Accounting.CashManagement.Domain.Statements.Entities;
using Accounting.CashManagement.Domain.Statements.Enums;
using Accounting.CashManagement.Domain.Statements.Interfaces;
using Accounting.CashManagement.Domain.Transactions.Enums;
using Accounting.Domain.Common.Interfaces;

namespace Accounting.CashManagement.Application.Statements.Services;

public sealed class ConfirmAutomatedBankReconciliationService
{
    private readonly IBankStatementRepository _statementRepository;
    private readonly IAutomatedBankReconciliationAuditLogRepository _auditRepository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;
    private readonly IUnitOfWork _unitOfWork;

    public ConfirmAutomatedBankReconciliationService(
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

    public async Task<MatchBankStatementLineResponse> ExecuteAsync(
        Guid statementId,
        Guid lineId,
        ConfirmAutomatedBankReconciliationRequest request,
        Guid performedByUserId,
        CancellationToken cancellationToken = default)
    {
        if (statementId == Guid.Empty || lineId == Guid.Empty)
            throw new ArgumentException(
                "Statement and line IDs are required.");

        ArgumentNullException.ThrowIfNull(request);

        if (request.CandidateId == Guid.Empty)
            throw new ArgumentException("Candidate ID is required.");

        if (performedByUserId == Guid.Empty)
            throw new ArgumentException("Performing user ID is required.");

        var isCashTransaction = string.Equals(
            request.CandidateType,
            "CashTransaction",
            StringComparison.OrdinalIgnoreCase);

        var isBankTransfer = string.Equals(
            request.CandidateType,
            "BankTransfer",
            StringComparison.OrdinalIgnoreCase);

        var isSupplierPayment = string.Equals(
            request.CandidateType,
            "SupplierPayment",
            StringComparison.OrdinalIgnoreCase);

        if (!isCashTransaction &&
            !isBankTransfer &&
            !isSupplierPayment)
        {
            throw new ArgumentException("Unsupported candidate type.");
        }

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
                    "Only imported or partially reconciled statements can be matched.");
            }

            var line = statement.Lines.FirstOrDefault(
                x => x.Id == lineId);

            if (line is null)
                throw new KeyNotFoundException(
                    "Bank statement line was not found.");

            if (line.Status != BankStatementLineStatus.Unmatched)
                throw new InvalidOperationException(
                    "Only unmatched statement lines can be confirmed.");

            var candidateType = isCashTransaction
                ? "CashTransaction"
                : isBankTransfer
                    ? "BankTransfer"
                    : "SupplierPayment";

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

            Guid candidateId;
            string candidateNumber;
            string? candidateReference;
            string candidateDescription;
            decimal expectedDebit;
            decimal expectedCredit;
            string candidateCurrency;
            DateOnly candidateDate;

            if (isCashTransaction)
            {
                var transaction =
                    await _statementRepository.GetCashTransactionForMatchingAsync(
                        request.CandidateId,
                        tenantId,
                        companyId,
                        statement.AccountingBookId,
                        statement.BankAccountId,
                        ct);

                if (transaction is null)
                    throw new InvalidOperationException(
                        "A posted cash transaction for this bank account was not found.");

                expectedDebit =
                    transaction.TransactionType == CashTransactionType.Deposit
                        ? transaction.Amount
                        : 0m;

                expectedCredit =
                    transaction.TransactionType == CashTransactionType.Withdrawal
                        ? transaction.Amount
                        : 0m;

                candidateId = transaction.Id;
                candidateNumber = transaction.TransactionNumber;
                candidateReference = transaction.Reference;
                candidateDescription = transaction.Description;
                candidateCurrency = transaction.CurrencyCode;
                candidateDate = transaction.TransactionDate;

                ValidateCandidate(
                    line.Debit,
                    line.Credit,
                    line.CurrencyCode,
                    line.TransactionDate,
                    expectedDebit,
                    expectedCredit,
                    candidateCurrency,
                    candidateDate);

                line.MarkAsMatched(transaction.Id);
            }
            else if (isBankTransfer)
            {
                var transfer =
                    await _statementRepository.GetBankTransferForMatchingAsync(
                        request.CandidateId,
                        tenantId,
                        companyId,
                        statement.AccountingBookId,
                        statement.BankAccountId,
                        ct);

                if (transfer is null)
                    throw new InvalidOperationException(
                        "A posted bank transfer involving this bank account was not found.");

                var isIncoming =
                    transfer.DestinationBankAccountId ==
                    statement.BankAccountId;

                expectedDebit = isIncoming
                    ? transfer.Amount
                    : 0m;

                expectedCredit = isIncoming
                    ? 0m
                    : transfer.Amount;

                candidateId = transfer.Id;
                candidateNumber = transfer.TransferNumber;
                candidateReference = transfer.Reference;
                candidateDescription = transfer.Description;
                candidateCurrency = transfer.CurrencyCode;
                candidateDate = transfer.TransferDate;

                ValidateCandidate(
                    line.Debit,
                    line.Credit,
                    line.CurrencyCode,
                    line.TransactionDate,
                    expectedDebit,
                    expectedCredit,
                    candidateCurrency,
                    candidateDate);

                line.MarkAsMatchedBankTransfer(transfer.Id);
            }
            else
            {
                var payment =
                    await _statementRepository.GetSupplierPaymentForMatchingAsync(
                        request.CandidateId,
                        tenantId,
                        companyId,
                        statement.AccountingBookId,
                        statement.BankAccountId,
                        ct);

                if (payment is null)
                    throw new InvalidOperationException(
                        "A posted supplier payment for this bank account was not found.");

                // Supplier payments are outgoing bank transactions.
                expectedDebit = 0m;
                expectedCredit = payment.Amount;

                candidateId = payment.Id;
                candidateNumber = payment.Id.ToString();
                candidateReference = payment.Id.ToString();
                candidateDescription = "Supplier payment";
                candidateCurrency = payment.CurrencyCode;
                candidateDate = payment.PaymentDate;

                ValidateCandidate(
                    line.Debit,
                    line.Credit,
                    line.CurrencyCode,
                    line.TransactionDate,
                    expectedDebit,
                    expectedCredit,
                    candidateCurrency,
                    candidateDate);

                line.MarkAsMatchedSupplierPayment(payment.Id);
            }

            var confidenceScore = CalculateConfidence(
                line.Reference,
                line.Description,
                candidateReference,
                candidateNumber,
                candidateDescription,
                line.TransactionDate,
                candidateDate);

            var auditLog = new AutomatedBankReconciliationAuditLog(
                tenantId,
                companyId,
                statement.AccountingBookId,
                statement.Id,
                line.Id,
                candidateId,
                candidateType,
                candidateNumber,
                confidenceScore,
                "Confirmed",
                "Automated reconciliation candidate confirmed by reviewer.",
                performedByUserId);

            await _auditRepository.AddAsync(auditLog, ct);
            await _statementRepository.SaveChangesAsync(ct);

            return new MatchBankStatementLineResponse(
                line.Id,
                line.BankStatementId,
                line.LineNumber,
                line.Status,
                line.CashTransactionId,
                line.BankTransferId,
                line.SupplierPaymentId);
        }, cancellationToken);
    }

    private static int CalculateConfidence(
        string? statementReference,
        string statementDescription,
        string? candidateReference,
        string candidateNumber,
        string candidateDescription,
        DateOnly statementDate,
        DateOnly candidateDate)
    {
        var score = 60;

        var daysDifference = Math.Abs(
            statementDate.DayNumber - candidateDate.DayNumber);

        if (daysDifference == 0)
        {
            score += 20;
        }
        else
        {
            score += Math.Max(0, 15 - (daysDifference * 5));
        }

        if (!string.IsNullOrWhiteSpace(statementReference))
        {
            if (Matches(statementReference, candidateReference))
            {
                score += 20;
            }
            else if (Matches(statementReference, candidateNumber))
            {
                score += 20;
            }
        }

        if (ContainsSimilarText(
                statementDescription,
                candidateDescription))
        {
            score += 10;
        }

        return Math.Min(score, 100);
    }

    private static void ValidateCandidate(
        decimal actualDebit,
        decimal actualCredit,
        string actualCurrency,
        DateOnly actualDate,
        decimal expectedDebit,
        decimal expectedCredit,
        string expectedCurrency,
        DateOnly expectedDate)
    {
        if (actualDebit != expectedDebit ||
            actualCredit != expectedCredit)
        {
            throw new InvalidOperationException(
                "The statement line debit/credit amounts do not match the candidate.");
        }

        if (!string.Equals(
                actualCurrency.Trim(),
                expectedCurrency.Trim(),
                StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "The statement line currency does not match the candidate.");
        }

        if (actualDate != expectedDate)
        {
            throw new InvalidOperationException(
                "The statement line date must exactly match the candidate date.");
        }
    }

    private static bool Matches(string first, string? second)
    {
        return !string.IsNullOrWhiteSpace(second) &&
            string.Equals(
                Normalize(first),
                Normalize(second),
                StringComparison.OrdinalIgnoreCase);
    }

    private static bool ContainsSimilarText(string first, string second)
    {
        var normalizedFirst = Normalize(first);
        var normalizedSecond = Normalize(second);

        return normalizedFirst.Length >= 4 &&
            normalizedSecond.Length >= 4 &&
            (normalizedFirst.Contains(normalizedSecond) ||
             normalizedSecond.Contains(normalizedFirst));
    }

    private static string Normalize(string value)
    {
        return string.Join(
            ' ',
            value.Trim()
                .ToUpperInvariant()
                .Split(
                    ' ',
                    StringSplitOptions.RemoveEmptyEntries));
    }
}
