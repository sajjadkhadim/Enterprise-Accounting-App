using Accounting.Domain.Common.Entities;
using Accounting.FixedAssets.Domain.Leases.Enums;

namespace Accounting.FixedAssets.Domain.Leases.Entities;

public sealed class LeasePaymentSchedule : TenantEntity
{
    private LeasePaymentSchedule()
    {
    }

    public LeasePaymentSchedule(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid leaseId,
        int periodNumber,
        DateOnly dueDate,
        decimal openingLiability,
        decimal paymentAmount,
        decimal interestExpense,
        decimal principalPayment,
        decimal closingLiability,
        string currencyCode)
        : base(tenantId)
    {
        if (companyId == Guid.Empty || accountingBookId == Guid.Empty ||
            leaseId == Guid.Empty)
            throw new ArgumentException("Company, accounting book, and lease are required.");

        if (periodNumber <= 0)
            throw new ArgumentOutOfRangeException(nameof(periodNumber));

        if (dueDate == default)
            throw new ArgumentException("Payment due date is required.", nameof(dueDate));

        if (openingLiability < 0 || paymentAmount < 0 ||
            interestExpense < 0 || principalPayment < 0 ||
            closingLiability < 0)
            throw new ArgumentException("Schedule amounts cannot be negative.");

        if (string.IsNullOrWhiteSpace(currencyCode) || currencyCode.Trim().Length != 3)
            throw new ArgumentException("A three-character currency code is required.");

        var roundedPayment = Round(paymentAmount);
        var roundedInterest = Round(interestExpense);
        var roundedPrincipal = Round(principalPayment);

        if (roundedPayment != Round(roundedInterest + roundedPrincipal))
            throw new ArgumentException(
                "Payment amount must equal principal plus interest.");

        if (Round(openingLiability - roundedPrincipal) != Round(closingLiability))
            throw new ArgumentException(
                "Closing liability must equal opening liability less principal payment.");

        CompanyId = companyId;
        AccountingBookId = accountingBookId;
        LeaseId = leaseId;
        PeriodNumber = periodNumber;
        DueDate = dueDate;
        OpeningLiability = Round(openingLiability);
        PaymentAmount = roundedPayment;
        InterestExpense = roundedInterest;
        PrincipalPayment = roundedPrincipal;
        ClosingLiability = Round(closingLiability);
        CurrencyCode = currencyCode.Trim().ToUpperInvariant();
        Status = LeasePaymentStatus.Scheduled;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public Guid CompanyId { get; private set; }
    public Guid AccountingBookId { get; private set; }
    public Guid LeaseId { get; private set; }

    public int PeriodNumber { get; private set; }
    public DateOnly DueDate { get; private set; }

    public decimal OpeningLiability { get; private set; }
    public decimal PaymentAmount { get; private set; }
    public decimal InterestExpense { get; private set; }
    public decimal PrincipalPayment { get; private set; }
    public decimal ClosingLiability { get; private set; }

    public string CurrencyCode { get; private set; } = string.Empty;

    public LeasePaymentStatus Status { get; private set; }

    public decimal AmountPaid { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? PaidAtUtc { get; private set; }

    public Guid? JournalEntryId { get; private set; }

    public void MarkDue(DateOnly currentDate)
    {
        if (Status != LeasePaymentStatus.Scheduled)
            throw new InvalidOperationException("Only scheduled payments can become due.");

        if (currentDate < DueDate)
            throw new InvalidOperationException("Payment is not yet due.");

        Status = LeasePaymentStatus.Due;
    }

    public void RecordPayment(decimal amount, Guid? journalEntryId = null)
    {
        if (Status != LeasePaymentStatus.Scheduled &&
            Status != LeasePaymentStatus.Due &&
            Status != LeasePaymentStatus.Overdue &&
            Status != LeasePaymentStatus.PartiallyPaid)
            throw new InvalidOperationException("This payment cannot be recorded.");

        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount));

        if (AmountPaid + amount > PaymentAmount)
            throw new InvalidOperationException(
                "Recorded payment cannot exceed the scheduled amount.");

        if (journalEntryId.HasValue && journalEntryId.Value == Guid.Empty)
            throw new ArgumentException("Journal entry ID cannot be empty.");

        AmountPaid = Round(AmountPaid + amount);

        if (AmountPaid == PaymentAmount)
        {
            Status = LeasePaymentStatus.Paid;
            PaidAtUtc = DateTime.UtcNow;
        }
        else
        {
            Status = LeasePaymentStatus.PartiallyPaid;
        }

        if (journalEntryId.HasValue)
            JournalEntryId = journalEntryId.Value;
    }

    public void MarkOverdue(DateOnly currentDate)
    {
        if (currentDate <= DueDate)
            throw new InvalidOperationException("Payment is not overdue.");

        if (Status == LeasePaymentStatus.Scheduled ||
            Status == LeasePaymentStatus.Due)
        {
            Status = LeasePaymentStatus.Overdue;
        }
    }

    public void Cancel()
    {
        if (Status == LeasePaymentStatus.Paid ||
            Status == LeasePaymentStatus.Cancelled)
            throw new InvalidOperationException("This payment cannot be cancelled.");

        Status = LeasePaymentStatus.Cancelled;
    }

    private static decimal Round(decimal value) =>
        decimal.Round(value, 2, MidpointRounding.AwayFromZero);
}