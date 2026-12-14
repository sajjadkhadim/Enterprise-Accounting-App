using Accounting.Domain.Common.Entities;
using Accounting.FixedAssets.Domain.Leases.Enums;

namespace Accounting.FixedAssets.Domain.Leases.Entities;

public sealed class LeaseLiabilityTransaction : TenantEntity
{
    private LeaseLiabilityTransaction()
    {
    }

    public LeaseLiabilityTransaction(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid leaseId,
        LeaseLiabilityTransactionType transactionType,
        DateOnly transactionDate,
        decimal amount,
        decimal liabilityBefore,
        decimal liabilityAfter,
        string currencyCode,
        string? description = null,
        Guid? journalEntryId = null)
        : base(tenantId)
    {
        if (companyId == Guid.Empty || accountingBookId == Guid.Empty ||
            leaseId == Guid.Empty)
            throw new ArgumentException("Company, accounting book, and lease are required.");

        if (!Enum.IsDefined(transactionType))
            throw new ArgumentOutOfRangeException(nameof(transactionType));

        if (transactionDate == default)
            throw new ArgumentException("Transaction date is required.");

        if (amount < 0 || liabilityBefore < 0 || liabilityAfter < 0)
            throw new ArgumentException("Transaction amounts cannot be negative.");

        if (string.IsNullOrWhiteSpace(currencyCode) || currencyCode.Trim().Length != 3)
            throw new ArgumentException("A three-character currency code is required.");

        if (journalEntryId == Guid.Empty)
            throw new ArgumentException("Journal entry ID cannot be empty.", nameof(journalEntryId));

        CompanyId = companyId;
        AccountingBookId = accountingBookId;
        LeaseId = leaseId;
        TransactionType = transactionType;
        TransactionDate = transactionDate;
        Amount = Round(amount);
        LiabilityBefore = Round(liabilityBefore);
        LiabilityAfter = Round(liabilityAfter);
        CurrencyCode = currencyCode.Trim().ToUpperInvariant();
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        JournalEntryId = journalEntryId;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public Guid CompanyId { get; private set; }
    public Guid AccountingBookId { get; private set; }
    public Guid LeaseId { get; private set; }

    public LeaseLiabilityTransactionType TransactionType { get; private set; }
    public DateOnly TransactionDate { get; private set; }

    public decimal Amount { get; private set; }
    public decimal LiabilityBefore { get; private set; }
    public decimal LiabilityAfter { get; private set; }

    public string CurrencyCode { get; private set; } = string.Empty;
    public string? Description { get; private set; }

    public Guid? JournalEntryId { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    private static decimal Round(decimal value) =>
        decimal.Round(value, 2, MidpointRounding.AwayFromZero);
}