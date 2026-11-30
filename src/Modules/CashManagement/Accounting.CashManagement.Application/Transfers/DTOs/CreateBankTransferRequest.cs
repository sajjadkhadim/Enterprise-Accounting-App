
namespace Accounting.CashManagement.Application.Transfers.DTOs;

public sealed record CreateBankTransferRequest(
    Guid SourceBankAccountId,
    Guid DestinationBankAccountId,
    string TransferNumber,
    string? Reference,
    string Description,
    DateOnly TransferDate,
    decimal Amount,
    string CurrencyCode);
