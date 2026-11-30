
using Accounting.CashManagement.Domain.Transfers.Enums;

namespace Accounting.CashManagement.Application.Transfers.DTOs;

public sealed record BankTransferResponse(
    Guid Id,
    Guid CompanyId,
    Guid AccountingBookId,
    Guid SourceBankAccountId,
    Guid DestinationBankAccountId,
    string TransferNumber,
    string? Reference,
    string Description,
    DateOnly TransferDate,
    decimal Amount,
    string CurrencyCode,
    BankTransferStatus Status,
    Guid? JournalEntryId,
    Guid? ReversalJournalEntryId,
    DateTime CreatedAtUtc);
