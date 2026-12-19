
using Accounting.Application.Abstractions;
using Accounting.CashManagement.Application.Statements.DTOs;
using Accounting.CashManagement.Domain.Statements.Entities;
using Accounting.CashManagement.Domain.Statements.Enums;
using Accounting.CashManagement.Domain.Statements.Interfaces;
using Accounting.CashManagement.Domain.Transactions.Enums;
using Accounting.Domain.Common.Interfaces;

namespace Accounting.CashManagement.Application.Statements.Services;

public sealed class AutomatedBankReconciliationService
{
    private readonly IBankStatementRepository _statementRepository;
    private readonly IAutomatedBankReconciliationAuditLogRepository _auditRepository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public AutomatedBankReconciliationService(
        IBankStatementRepository statementRepository,
        IAutomatedBankReconciliationAuditLogRepository auditRepository,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _statementRepository = statementRepository;
        _auditRepository = auditRepository;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    public async Task<IReadOnlyList<AutomatedBankReconciliationCandidateResponse>> ExecuteAsync(
        Guid statementId,
        AutomatedBankReconciliationRequest request,
        CancellationToken cancellationToken = default)
    {
        if (statementId == Guid.Empty)
            throw new ArgumentException("Bank statement ID is required.");

        ArgumentNullException.ThrowIfNull(request);

        if (request.DateToleranceDays < 0 ||
            request.DateToleranceDays > 30)
        {
            throw new ArgumentOutOfRangeException(
                nameof(request.DateToleranceDays),
                "Date tolerance must be between 0 and 30 days.");
        }

        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            throw new InvalidOperationException(
                "Tenant and company contexts are required.");

        var tenantId = _tenantContext.TenantId!.Value;
        var companyId = _companyContext.CompanyId!.Value;

        var statement = await _statementRepository.GetByIdAsync(
            statementId,
            tenantId,
            companyId,
            cancellationToken);

        if (statement is null)
            throw new KeyNotFoundException("Bank statement was not found.");

        if (statement.Status != BankStatementStatus.Imported &&
            statement.Status != BankStatementStatus.PartiallyReconciled)
        {
            throw new InvalidOperationException(
                "Automated matching requires an imported or partially reconciled statement.");
        }

        var results = new List<AutomatedBankReconciliationCandidateResponse>();

        foreach (var line in statement.Lines.Where(
            x => x.Status == BankStatementLineStatus.Unmatched))
        {
            var startDate = line.TransactionDate.AddDays(
                -request.DateToleranceDays);

            var endDate = line.TransactionDate.AddDays(
                request.DateToleranceDays);

            var cashTransactions =
                await _statementRepository.GetCashTransactionCandidatesAsync(
                    tenantId,
                    companyId,
                    statement.AccountingBookId,
                    statement.BankAccountId,
                    line.CurrencyCode,
                    startDate,
                    endDate,
                    cancellationToken);

            var transfers =
                await _statementRepository.GetBankTransferCandidatesAsync(
                    tenantId,
                    companyId,
                    statement.AccountingBookId,
                    statement.BankAccountId,
                    line.CurrencyCode,
                    startDate,
                    endDate,
                    cancellationToken);

            var supplierPayments =
                await _statementRepository.GetSupplierPaymentCandidatesAsync(
                    tenantId,
                    companyId,
                    statement.AccountingBookId,
                    statement.BankAccountId,
                    line.CurrencyCode,
                    startDate,
                    endDate,
                    cancellationToken);

            var candidates = new List<AutomatedBankReconciliationCandidateResponse>();

            foreach (var transaction in cashTransactions)
            {
                var isDebit =
                    transaction.TransactionType == CashTransactionType.Deposit;

                var expectedAmount = isDebit
                    ? line.Debit
                    : line.Credit;

                if (transaction.Amount != expectedAmount)
                    continue;

                var alreadyDecided = await _auditRepository.HasDecisionAsync(
                    line.Id,
                    transaction.Id,
                    "CashTransaction",
                    tenantId,
                    companyId,
                    cancellationToken);

                if (alreadyDecided)
                    continue;

                var confidence = CalculateConfidence(
                    line.Reference,
                    line.Description,
                    transaction.Reference,
                    transaction.TransactionNumber,
                    transaction.Description,
                    line.TransactionDate,
                    transaction.TransactionDate);

                candidates.Add(new(
                    transaction.Id,
                    "CashTransaction",
                    transaction.TransactionNumber,
                    transaction.Reference,
                    transaction.Description,
                    transaction.TransactionDate,
                    transaction.Amount,
                    transaction.CurrencyCode,
                    isDebit ? "Debit" : "Credit",
                    confidence.Score,
                    confidence.Explanation));
            }

            foreach (var transfer in transfers)
            {
                var isIncoming =
                    transfer.DestinationBankAccountId == statement.BankAccountId;

                var expectedAmount = isIncoming
                    ? line.Debit
                    : line.Credit;

                if (transfer.Amount != expectedAmount)
                    continue;

                var alreadyDecided = await _auditRepository.HasDecisionAsync(
                    line.Id,
                    transfer.Id,
                    "BankTransfer",
                    tenantId,
                    companyId,
                    cancellationToken);

                if (alreadyDecided)
                    continue;

                var confidence = CalculateConfidence(
                    line.Reference,
                    line.Description,
                    transfer.Reference,
                    transfer.TransferNumber,
                    transfer.Description,
                    line.TransactionDate,
                    transfer.TransferDate);

                candidates.Add(new(
                    transfer.Id,
                    "BankTransfer",
                    transfer.TransferNumber,
                    transfer.Reference,
                    transfer.Description,
                    transfer.TransferDate,
                    transfer.Amount,
                    transfer.CurrencyCode,
                    isIncoming ? "Debit" : "Credit",
                    confidence.Score,
                    confidence.Explanation));
            }

            // Supplier payments are outgoing bank transactions (credits).
            foreach (var payment in supplierPayments)
            {
                if (line.Debit != 0m || line.Credit != payment.Amount)
                    continue;

                var alreadyDecided = await _auditRepository.HasDecisionAsync(
                    line.Id,
                    payment.Id,
                    "SupplierPayment",
                    tenantId,
                    companyId,
                    cancellationToken);

                if (alreadyDecided)
                    continue;

                var paymentReference = payment.Id.ToString();

                var confidence = CalculateConfidence(
                    line.Reference,
                    line.Description,
                    paymentReference,
                    paymentReference,
                    "Supplier payment",
                    line.TransactionDate,
                    payment.PaymentDate);

                candidates.Add(new(
                    payment.Id,
                    "SupplierPayment",
                    paymentReference,
                    paymentReference,
                    "Supplier payment",
                    payment.PaymentDate,
                    payment.Amount,
                    payment.CurrencyCode,
                    "Credit",
                    confidence.Score,
                    confidence.Explanation));
            }

            var orderedCandidates = candidates
                .OrderByDescending(x => x.ConfidenceScore)
                .ToList();

            var isAmbiguous = orderedCandidates.Count > 1 &&
                orderedCandidates[0].ConfidenceScore ==
                orderedCandidates[1].ConfidenceScore;

            foreach (var candidate in orderedCandidates)
            {
                var explanation = isAmbiguous
                    ? candidate.MatchExplanation +
                      " Multiple candidates have the same confidence score; manual review is required."
                    : candidate.MatchExplanation;

                results.Add(candidate with
                {
                    MatchExplanation = explanation
                });
            }
        }

        return results;
    }

    private static (int Score, string Explanation) CalculateConfidence(
        string? statementReference,
        string statementDescription,
        string? candidateReference,
        string candidateNumber,
        string candidateDescription,
        DateOnly statementDate,
        DateOnly candidateDate)
    {
        var score = 60;
        var reasons = new List<string>
        {
            "Exact amount and currency match."
        };

        var daysDifference = Math.Abs(
            statementDate.DayNumber - candidateDate.DayNumber);

        if (daysDifference == 0)
        {
            score += 20;
            reasons.Add("Transaction dates match exactly.");
        }
        else
        {
            score += Math.Max(0, 15 - (daysDifference * 5));
            reasons.Add($"Transaction dates differ by {daysDifference} day(s).");
        }

        if (!string.IsNullOrWhiteSpace(statementReference))
        {
            if (Matches(statementReference, candidateReference))
            {
                score += 20;
                reasons.Add("References match.");
            }
            else if (Matches(statementReference, candidateNumber))
            {
                score += 20;
                reasons.Add("Statement reference matches transaction number.");
            }
        }

        if (ContainsSimilarText(statementDescription, candidateDescription))
        {
            score += 10;
            reasons.Add("Descriptions contain matching text.");
        }

        return (
            Math.Min(score, 100),
            string.Join(" ", reasons));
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
