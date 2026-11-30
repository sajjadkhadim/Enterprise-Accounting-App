
using Accounting.Application.Abstractions;
using Accounting.CashManagement.Application.Transactions.DTOs;
using Accounting.CashManagement.Domain.Transactions.Enums;
using Accounting.CashManagement.Domain.Transactions.Interfaces;
using Accounting.Domain.Common.Interfaces;
using Accounting.GeneralLedger.Application.Journals.Services;

namespace Accounting.CashManagement.Application.Transactions.Services;

public sealed class PostCashTransactionService
{
    private readonly ICashTransactionRepository _transactionRepository;
    private readonly PostJournalEntryService _postJournalService;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;
    private readonly IUnitOfWork _unitOfWork;

    public PostCashTransactionService(
        ICashTransactionRepository transactionRepository,
        PostJournalEntryService postJournalService,
        ITenantContext tenantContext,
        ICompanyContext companyContext,
        IUnitOfWork unitOfWork)
    {
        _transactionRepository = transactionRepository;
        _postJournalService = postJournalService;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
        _unitOfWork = unitOfWork;
    }

    public async Task<CashTransactionResponse> ExecuteAsync(
        Guid transactionId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        if (transactionId == Guid.Empty)
            throw new ArgumentException("Cash transaction ID is required.");

        if (userId == Guid.Empty)
            throw new ArgumentException("User ID is required.");

        var tenantId = _tenantContext.TenantId;
        var companyId = _companyContext.CompanyId;

        if (tenantId is null || tenantId == Guid.Empty)
            throw new UnauthorizedAccessException("Tenant context is required.");

        if (companyId is null || companyId == Guid.Empty)
            throw new UnauthorizedAccessException("Company context is required.");

        return await _unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var transaction = await _transactionRepository.GetForUpdateAsync(
                    transactionId,
                    tenantId!.Value,
                    companyId!.Value,
                    ct);

                if (transaction is null)
                    throw new KeyNotFoundException(
                        "Cash transaction was not found.");

                if (transaction.Status != CashTransactionStatus.PendingApproval)
                    throw new InvalidOperationException(
                        "Only cash transactions pending approval can be posted.");

                if (transaction.JournalEntryId is null)
                    throw new InvalidOperationException(
                        "The cash transaction does not have an associated journal entry.");

                await _postJournalService.ExecuteWithinTransactionAsync(
                    transaction.JournalEntryId.Value,
                    tenantId!.Value,
                    userId,
                    ct);

                transaction.MarkAsPosted();

                await _transactionRepository.SaveChangesAsync(ct);

                return new CashTransactionResponse(
                    transaction.Id,
                    transaction.CompanyId,
                    transaction.AccountingBookId,
                    transaction.BankAccountId,
                    transaction.CounterAccountId,
                    transaction.TransactionNumber,
                    transaction.Reference,
                    transaction.Description,
                    transaction.TransactionDate,
                    transaction.TransactionType,
                    transaction.Status,
                    transaction.Amount,
                    transaction.CurrencyCode,
                    transaction.JournalEntryId,
                    transaction.ReversalJournalEntryId,
                    transaction.CreatedAtUtc);
            },
            cancellationToken);
    }
}
