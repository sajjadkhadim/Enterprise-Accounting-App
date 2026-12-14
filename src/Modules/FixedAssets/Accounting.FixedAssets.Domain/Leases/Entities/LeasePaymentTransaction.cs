
using Accounting.Domain.Common.Entities;
using Accounting.FixedAssets.Domain.Leases.Enums;

namespace Accounting.FixedAssets.Domain.Leases.Entities;

public sealed class LeasePaymentTransaction : TenantEntity
{
    public Guid CompanyId { get; private set; }
    public Guid AccountingBookId { get; private set; }
    public Guid LeaseId { get; private set; }
    public Guid PaymentScheduleId { get; private set; }
    public Guid CashAccountId { get; private set; }

    public DateOnly PaymentDate { get; private set; }
    public decimal Amount { get; private set; }
    public string CurrencyCode { get; private set; }
    public string? PaymentReference { get; private set; }
    public Guid? JournalEntryId { get; private set; }
    public LeasePaymentTransactionStatus Status { get; private set; } = LeasePaymentTransactionStatus.PendingApproval;
    public DateTime CreatedAtUtc { get; private set; }

    private LeasePaymentTransaction()
    {
        CurrencyCode = string.Empty;
    }

    public LeasePaymentTransaction(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid leaseId,
        Guid paymentScheduleId,
        Guid cashAccountId,
        DateOnly paymentDate,
        decimal amount,
        string currencyCode,
        string? paymentReference = null)
        : base(tenantId)
    {
        if (companyId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            leaseId == Guid.Empty ||
            paymentScheduleId == Guid.Empty ||
            cashAccountId == Guid.Empty)
        {
            throw new ArgumentException(
                "Valid company, accounting book, lease, schedule, and cash account IDs are required.");
        }

        if (paymentDate == default)
            throw new ArgumentException("Payment date is required.", nameof(paymentDate));

        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount));

        if (string.IsNullOrWhiteSpace(currencyCode) ||
            currencyCode.Trim().Length != 3)
        {
            throw new ArgumentException(
                "A three-character currency code is required.",
                nameof(currencyCode));
        }

        CompanyId = companyId;
        AccountingBookId = accountingBookId;
        LeaseId = leaseId;
        PaymentScheduleId = paymentScheduleId;
        CashAccountId = cashAccountId;
        PaymentDate = paymentDate;
        Amount = decimal.Round(amount, 2, MidpointRounding.AwayFromZero);
        CurrencyCode = currencyCode.Trim().ToUpperInvariant();
        PaymentReference = string.IsNullOrWhiteSpace(paymentReference)
            ? null
            : paymentReference.Trim();
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void AssociateJournalEntry(Guid journalEntryId)
    {
        if (journalEntryId == Guid.Empty)
            throw new ArgumentException(
                "A valid journal entry ID is required.",
                nameof(journalEntryId));

        if (JournalEntryId.HasValue)
            throw new InvalidOperationException(
                "A journal entry is already associated with this payment.");

        JournalEntryId = journalEntryId;
    }

    public void Approve()
    {
        if (Status != LeasePaymentTransactionStatus.PendingApproval)
            throw new InvalidOperationException(
                "Only pending lease payments can be approved.");

        Status = LeasePaymentTransactionStatus.Approved;
    }

    public void MarkPosted()
    {
        if (Status != LeasePaymentTransactionStatus.Approved)
            throw new InvalidOperationException(
                "Only approved lease payments can be posted.");

        Status = LeasePaymentTransactionStatus.Posted;
    }

    public void Reject()
    {
        if (Status != LeasePaymentTransactionStatus.PendingApproval)
            throw new InvalidOperationException(
                "Only pending lease payments can be rejected.");

        Status = LeasePaymentTransactionStatus.Rejected;
    }

    public void Cancel()
    {
        if (Status == LeasePaymentTransactionStatus.Posted ||
            Status == LeasePaymentTransactionStatus.Cancelled)
            throw new InvalidOperationException(
                "Posted or already cancelled payments cannot be cancelled.");

        Status = LeasePaymentTransactionStatus.Cancelled;
    }
}
