using Accounting.GeneralLedger.Application.Journals.Services;
using Accounting.GeneralLedger.Domain.Journals.Entities;
using Accounting.GeneralLedger.Domain.Journals.Enums;
using Accounting.GeneralLedger.Domain.Journals.Interfaces;
using Accounting.GeneralLedger.Domain.Journals.ValueObjects;
using Accounting.Inventory.Application.Accounting.Interfaces;

namespace Accounting.Inventory.Application.Accounting.Services;

public sealed class InventoryJournalService : IInventoryJournalService
{
    private readonly IJournalNumberGenerator _numberGenerator;
    private readonly CreateJournalEntryService _createJournalEntryService;

    public InventoryJournalService(
        IJournalNumberGenerator numberGenerator,
        CreateJournalEntryService createJournalEntryService)
    {
        _numberGenerator = numberGenerator;
        _createJournalEntryService = createJournalEntryService;
    }

    public async Task<Guid> CreateDraftAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid userId,
        DateOnly journalDate,
        string description,
        JournalType journalType,
        IReadOnlyCollection<InventoryJournalLineRequest> lines,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            userId == Guid.Empty)
        {
            throw new ArgumentException(
                "Tenant, company, accounting book, and user IDs are required.");
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(description);
        ArgumentNullException.ThrowIfNull(lines);

        if (lines.Count < 2)
            throw new ArgumentException(
                "An inventory journal requires at least two lines.");

        var currencyCodes = lines
            .Select(line => line.CurrencyCode)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (currencyCodes.Count != 1)
            throw new InvalidOperationException(
                "All inventory journal lines must use the same currency.");

        var totalDebit = lines.Sum(line => line.Debit);
        var totalCredit = lines.Sum(line => line.Credit);

        if (totalDebit <= 0 || totalDebit != totalCredit)
            throw new InvalidOperationException(
                "The inventory journal must have equal, non-zero debit and credit totals.");

        var journalNumber = await _numberGenerator.GenerateNextAsync(
            tenantId,
            accountingBookId,
            journalDate,
            cancellationToken);

        var journal = new JournalEntry(
            tenantId,
            companyId,
            accountingBookId,
            journalNumber,
            description,
            journalDate,
            journalType,
            JournalSource.Inventory);

        foreach (var line in lines)
        {
            journal.AddLine(
                line.AccountId,
                line.Description,
                new Money(line.Debit, line.CurrencyCode),
                new Money(line.Credit, line.CurrencyCode),
                CashFlowActivity.Excluded);
        }

        await _createJournalEntryService.ExecuteWithinTransactionAsync(
            journal,
            tenantId,
            userId,
            cancellationToken);

        return journal.Id;
    }
}