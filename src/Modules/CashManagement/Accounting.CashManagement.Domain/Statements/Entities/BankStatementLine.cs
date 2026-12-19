using Accounting.CashManagement.Domain.Statements.Enums;
using Accounting.Domain.Common.Entities;

namespace Accounting.CashManagement.Domain.Statements.Entities;

public sealed class BankStatementLine : TenantEntity
{
    public Guid BankStatementId { get; private set; }

    public int LineNumber { get; private set; }
    public DateOnly TransactionDate { get; private set; }
    public DateOnly? ValueDate { get; private set; }

    public string Description { get; private set; } = string.Empty;
    public string? Reference { get; private set; }

    public decimal Debit { get; private set; }
    public decimal Credit { get; private set; }
    public string CurrencyCode { get; private set; } = string.Empty;

    public BankStatementLineStatus Status { get; private set; }

    public Guid? CashTransactionId { get; private set; }
    public Guid? BankTransferId { get; private set; }
    public Guid? SupplierPaymentId { get; private set; }

    public string? IgnoreReason { get; private set; }
    public Guid? ResolvedByUserId { get; private set; }
    public DateTime? ResolvedAtUtc { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    private BankStatementLine()
    {
    }

    public BankStatementLine(
        Guid tenantId,
        Guid bankStatementId,
        int lineNumber,
        DateOnly transactionDate,
        DateOnly? valueDate,
        string description,
        string? reference,
        decimal debit,
        decimal credit,
        string currencyCode)
         : base(tenantId)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException("Tenant ID is required.", nameof(tenantId));

        if (bankStatementId == Guid.Empty)
            throw new ArgumentException("Bank statement ID is required.", nameof(bankStatementId));

        if (lineNumber <= 0)
            throw new ArgumentException("Line number must be greater than zero.", nameof(lineNumber));

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Description is required.", nameof(description));

        if (description.Trim().Length > 500)
            throw new ArgumentException("Description cannot exceed 500 characters.", nameof(description));

        if (reference?.Trim().Length > 100)
            throw new ArgumentException("Reference cannot exceed 100 characters.", nameof(reference));

        if (debit < 0 || credit < 0)
            throw new ArgumentException("Debit and credit amounts cannot be negative.");

        if ((debit > 0 && credit > 0) || (debit == 0 && credit == 0))
            throw new ArgumentException("Exactly one of debit or credit must be greater than zero.");

        if (debit != decimal.Round(debit, 2) ||
            credit != decimal.Round(credit, 2))
            throw new ArgumentException("Amounts cannot have more than two decimal places.");

        if (currencyCode is null || currencyCode.Trim().Length != 3)
            throw new ArgumentException("Currency code must contain exactly three characters.", nameof(currencyCode));

        BankStatementId = bankStatementId;
        LineNumber = lineNumber;
        TransactionDate = transactionDate;
        ValueDate = valueDate;
        Description = description.Trim();
        Reference = NormalizeOptional(reference);
        Debit = debit;
        Credit = credit;
        CurrencyCode = currencyCode.Trim().ToUpperInvariant();
        Status = BankStatementLineStatus.Unmatched;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void MarkAsMatched(Guid cashTransactionId)
    {
        if (cashTransactionId == Guid.Empty)
            throw new ArgumentException("Cash transaction ID is required.", nameof(cashTransactionId));

        if (Status != BankStatementLineStatus.Unmatched)
            throw new InvalidOperationException("Only unmatched statement lines can be matched.");

        CashTransactionId = cashTransactionId;
        Status = BankStatementLineStatus.Matched;
    }

    public void MarkAsMatchedBankTransfer(Guid bankTransferId)
    {
        if (Status != BankStatementLineStatus.Unmatched)
            throw new InvalidOperationException(
                "Only unmatched statement lines can be matched.");

        if (bankTransferId == Guid.Empty)
            throw new ArgumentException(
                "Bank transfer ID is required.", nameof(bankTransferId));

        BankTransferId = bankTransferId;
        Status = BankStatementLineStatus.Matched;
    }

    public void MarkAsReconciled()
    {
        if (Status != BankStatementLineStatus.Matched)
            throw new InvalidOperationException("Only matched statement lines can be reconciled.");

        Status = BankStatementLineStatus.Reconciled;
    }

    public void MarkAsMatchedSupplierPayment(Guid supplierPaymentId)
    {
        if (supplierPaymentId == Guid.Empty)
            throw new ArgumentException(
                "Supplier payment ID is required.",
                nameof(supplierPaymentId));

        if (Status != BankStatementLineStatus.Unmatched)
            throw new InvalidOperationException(
                "Only unmatched statement lines can be matched.");

        SupplierPaymentId = supplierPaymentId;
        Status = BankStatementLineStatus.Matched;
    }

    public void Ignore(string reason, Guid userId)
    {
        if (Status != BankStatementLineStatus.Unmatched)
            throw new InvalidOperationException("Only unmatched statement lines can be ignored.");

        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("An ignore reason is required.", nameof(reason));

        if (reason.Trim().Length > 500)
            throw new ArgumentException("Ignore reason cannot exceed 500 characters.", nameof(reason));

        if (userId == Guid.Empty)
            throw new ArgumentException("User ID is required.", nameof(userId));

        IgnoreReason = reason.Trim();
        ResolvedByUserId = userId;
        ResolvedAtUtc = DateTime.UtcNow;
        Status = BankStatementLineStatus.Ignored;
    }

    public void Reinstate()
    {
        if (Status != BankStatementLineStatus.Ignored)
            throw new InvalidOperationException(
                "Only ignored statement lines can be reinstated.");

        Status = BankStatementLineStatus.Unmatched;
        IgnoreReason = null;
        ResolvedByUserId = null;
        ResolvedAtUtc = null;
    }

    private static string? NormalizeOptional(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}