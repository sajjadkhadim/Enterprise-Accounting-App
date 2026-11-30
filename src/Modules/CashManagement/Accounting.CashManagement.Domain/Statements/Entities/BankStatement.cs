
using Accounting.CashManagement.Domain.Statements.Enums;
using Accounting.Domain.Common.Entities;

namespace Accounting.CashManagement.Domain.Statements.Entities;

public sealed class BankStatement : TenantEntity
{
    public Guid CompanyId { get; private set; }
    public Guid AccountingBookId { get; private set; }
    public Guid BankAccountId { get; private set; }

    public string StatementNumber { get; private set; } = string.Empty;
    public DateOnly StatementDate { get; private set; }
    public DateOnly PeriodStartDate { get; private set; }
    public DateOnly PeriodEndDate { get; private set; }

    public decimal OpeningBalance { get; private set; }
    public decimal ClosingBalance { get; private set; }
    public string CurrencyCode { get; private set; } = string.Empty;

    public BankStatementStatus Status { get; private set; }

    public string? SourceFileName { get; private set; }
    public string? Notes { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    private readonly List<BankStatementLine> _lines = [];
    public IReadOnlyCollection<BankStatementLine> Lines => _lines.AsReadOnly();

    private BankStatement()
    {
    }

    public BankStatement(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid bankAccountId,
        string statementNumber,
        DateOnly statementDate,
        DateOnly periodStartDate,
        DateOnly periodEndDate,
        decimal openingBalance,
        decimal closingBalance,
        string currencyCode,
        string? sourceFileName = null,
        string? notes = null)
        : base(tenantId)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException("Tenant ID is required.", nameof(tenantId));

        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.", nameof(companyId));

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID is required.", nameof(accountingBookId));

        if (bankAccountId == Guid.Empty)
            throw new ArgumentException("Bank account ID is required.", nameof(bankAccountId));

        if (string.IsNullOrWhiteSpace(statementNumber))
            throw new ArgumentException("Statement number is required.", nameof(statementNumber));

        if (statementNumber.Trim().Length > 50)
            throw new ArgumentException("Statement number cannot exceed 50 characters.", nameof(statementNumber));

        if (periodEndDate < periodStartDate)
            throw new ArgumentException("Statement period end date cannot be earlier than start date.");

        if (statementDate < periodStartDate || statementDate > periodEndDate)
            throw new ArgumentException("Statement date must be within the statement period.");

        if (currencyCode is null || currencyCode.Trim().Length != 3)
            throw new ArgumentException("Currency code must contain exactly three characters.", nameof(currencyCode));

        if (openingBalance != decimal.Round(openingBalance, 2) ||
            closingBalance != decimal.Round(closingBalance, 2))
            throw new ArgumentException("Statement balances cannot have more than two decimal places.");

        if (sourceFileName?.Trim().Length > 255)
            throw new ArgumentException("Source file name cannot exceed 255 characters.", nameof(sourceFileName));

        if (notes?.Trim().Length > 1000)
            throw new ArgumentException("Notes cannot exceed 1000 characters.", nameof(notes));

        CompanyId = companyId;
        AccountingBookId = accountingBookId;
        BankAccountId = bankAccountId;
        StatementNumber = statementNumber.Trim();
        StatementDate = statementDate;
        PeriodStartDate = periodStartDate;
        PeriodEndDate = periodEndDate;
        OpeningBalance = openingBalance;
        ClosingBalance = closingBalance;
        CurrencyCode = currencyCode.Trim().ToUpperInvariant();
        SourceFileName = NormalizeOptional(sourceFileName);
        Notes = NormalizeOptional(notes);
        Status = BankStatementStatus.Draft;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void AddLine(BankStatementLine line)
    {
        ArgumentNullException.ThrowIfNull(line);

        if (Status != BankStatementStatus.Draft)
            throw new InvalidOperationException("Lines can only be added to draft statements.");

        if (line.BankStatementId != Id)
            throw new InvalidOperationException("Statement line belongs to a different statement.");

        if (line.CurrencyCode != CurrencyCode)
            throw new InvalidOperationException("Statement line currency must match statement currency.");

        if (_lines.Any(x => x.LineNumber == line.LineNumber))
            throw new InvalidOperationException("Statement line number already exists.");

        _lines.Add(line);
    }

    public void MarkAsImported()
    {
        if (Status != BankStatementStatus.Draft)
            throw new InvalidOperationException("Only draft statements can be imported.");

        Status = BankStatementStatus.Imported;
    }

    public void MarkAsReconciled(bool partiallyReconciled)
    {
        if (Status != BankStatementStatus.Imported &&
            Status != BankStatementStatus.PartiallyReconciled)
            throw new InvalidOperationException("Only imported statements can be reconciled.");

        Status = partiallyReconciled
            ? BankStatementStatus.PartiallyReconciled
            : BankStatementStatus.Reconciled;
    }

    public void Cancel()
    {
        if (Status == BankStatementStatus.Reconciled)
            throw new InvalidOperationException("Reconciled statements cannot be cancelled.");

        if (Status == BankStatementStatus.Cancelled)
            throw new InvalidOperationException("Statement is already cancelled.");

        Status = BankStatementStatus.Cancelled;
    }

    public void Reconcile()
    {
        if (Status != BankStatementStatus.Imported &&
            Status != BankStatementStatus.PartiallyReconciled)
        {
            throw new InvalidOperationException(
                "Only imported or partially reconciled statements can be reconciled.");
        }

        if (_lines.Count == 0)
            throw new InvalidOperationException(
                "A bank statement must contain at least one line.");

        if (_lines.Any(x => x.Status == BankStatementLineStatus.Unmatched))
            throw new InvalidOperationException(
                "All statement lines must be matched or ignored before reconciliation.");

        foreach (var line in _lines.Where(
            x => x.Status == BankStatementLineStatus.Matched))
        {
            line.MarkAsReconciled();
        }

        var partiallyReconciled = _lines.Any(
            x => x.Status == BankStatementLineStatus.Ignored);

        Status = partiallyReconciled
            ? BankStatementStatus.PartiallyReconciled
            : BankStatementStatus.Reconciled;
    }

    private static string? NormalizeOptional(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
