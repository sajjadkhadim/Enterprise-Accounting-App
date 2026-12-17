using Accounting.GeneralLedger.Domain.Journals.Enums;

namespace Accounting.Inventory.Application.Accounting.Interfaces;

public interface IInventoryJournalService
{
    Task<Guid> CreateDraftAsync(
    Guid tenantId,
    Guid companyId,
    Guid accountingBookId,
    Guid userId,
    DateOnly journalDate,
    string description,
    JournalType journalType,
    IReadOnlyCollection<InventoryJournalLineRequest> lines,
    CancellationToken cancellationToken = default);
}

public sealed record InventoryJournalLineRequest(
    Guid AccountId,
    string Description,
    decimal Debit,
    decimal Credit,
    string CurrencyCode);