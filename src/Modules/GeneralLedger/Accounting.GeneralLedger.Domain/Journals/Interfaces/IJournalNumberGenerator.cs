namespace Accounting.GeneralLedger.Domain.Journals.Interfaces;

public interface IJournalNumberGenerator
{
    Task<string> GenerateNextAsync(
        Guid tenantId,
        Guid accountingBookId,
        DateOnly journalDate,
        CancellationToken cancellationToken = default);
}