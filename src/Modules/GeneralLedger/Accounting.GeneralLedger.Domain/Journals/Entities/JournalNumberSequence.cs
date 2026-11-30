namespace Accounting.GeneralLedger.Domain.Journals.Entities;

public sealed class JournalNumberSequence
{
    public Guid Id { get; private set; }

    public Guid TenantId { get; private set; }

    public Guid AccountingBookId { get; private set; }

    public int Year { get; private set; }

    public int Month { get; private set; }

    public long LastNumber { get; private set; }

    private JournalNumberSequence()
    {
    }

    public JournalNumberSequence(
        Guid tenantId,
        Guid accountingBookId,
        int year,
        int month,
        long lastNumber = 0)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException("Tenant ID is required.");

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID is required.");

        if (year < 1 || year > 9999)
            throw new ArgumentOutOfRangeException(nameof(year));

        if (month < 1 || month > 12)
            throw new ArgumentOutOfRangeException(nameof(month));

        if (lastNumber < 0)
            throw new ArgumentOutOfRangeException(nameof(lastNumber));

        Id = Guid.NewGuid();
        TenantId = tenantId;
        AccountingBookId = accountingBookId;
        Year = year;
        Month = month;
        LastNumber = lastNumber;
    }
}