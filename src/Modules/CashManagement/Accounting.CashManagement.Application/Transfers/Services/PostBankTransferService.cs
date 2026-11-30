
using Accounting.Application.Abstractions;
using Accounting.CashManagement.Application.Transfers.DTOs;
using Accounting.CashManagement.Domain.Transfers.Interfaces;
using Accounting.Domain.Common.Interfaces;
using Accounting.GeneralLedger.Application.Journals.Services;

namespace Accounting.CashManagement.Application.Transfers.Services;

public sealed class PostBankTransferService
{
    private readonly IBankTransferRepository _transferRepository;
    private readonly PostJournalEntryService _postJournalEntryService;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;
    private readonly IUnitOfWork _unitOfWork;

    public PostBankTransferService(
        IBankTransferRepository transferRepository,
        PostJournalEntryService postJournalEntryService,
        ITenantContext tenantContext,
        ICompanyContext companyContext,
        IUnitOfWork unitOfWork)
    {
        _transferRepository = transferRepository;
        _postJournalEntryService = postJournalEntryService;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
        _unitOfWork = unitOfWork;
    }

    public async Task<BankTransferResponse> ExecuteAsync(
        Guid transferId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        if (transferId == Guid.Empty)
            throw new ArgumentException("Transfer ID is required.", nameof(transferId));

        if (userId == Guid.Empty)
            throw new ArgumentException("User ID is required.", nameof(userId));

        var tenantId = _tenantContext.TenantId;
        var companyId = _companyContext.CompanyId;

        if (tenantId is null || companyId is null)
            throw new InvalidOperationException(
                "Tenant and company contexts must be established.");

        return await _unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var transfer = await _transferRepository.GetForUpdateAsync(
                    transferId,
                    tenantId!.Value,
                    companyId!.Value,
                    ct);

                if (transfer is null)
                    throw new KeyNotFoundException("Bank transfer was not found.");

                if (transfer.Status != Domain.Transfers.Enums.BankTransferStatus.PendingApproval)
                    throw new InvalidOperationException(
                        "Only approved bank transfers can be posted.");

                if (transfer.JournalEntryId is null)
                    throw new InvalidOperationException(
                        "The bank transfer has no linked journal entry.");

                await _postJournalEntryService.ExecuteWithinTransactionAsync(
                    transfer.JournalEntryId.Value,
                    tenantId!.Value,
                    userId,
                    ct);

                transfer.MarkAsPosted();

                await _transferRepository.SaveChangesAsync(ct);

                return new BankTransferResponse(
                    transfer.Id,
                    transfer.CompanyId,
                    transfer.AccountingBookId,
                    transfer.SourceBankAccountId,
                    transfer.DestinationBankAccountId,
                    transfer.TransferNumber,
                    transfer.Reference,
                    transfer.Description,
                    transfer.TransferDate,
                    transfer.Amount,
                    transfer.CurrencyCode,
                    transfer.Status,
                    transfer.JournalEntryId,
                    transfer.ReversalJournalEntryId,
                    transfer.CreatedAtUtc);
            },
            cancellationToken);
    }
}
