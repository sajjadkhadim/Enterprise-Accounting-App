
using Accounting.Application.Abstractions;
using Accounting.CashManagement.Application.Transfers.DTOs;
using Accounting.CashManagement.Domain.BankAccounts.Enums;
using Accounting.CashManagement.Domain.BankAccounts.Interfaces;
using Accounting.CashManagement.Domain.Transfers.Enums;
using Accounting.CashManagement.Domain.Transfers.Interfaces;
using Accounting.Domain.ChartOfAccounts.Enums;
using Accounting.Domain.Common.Interfaces;
using Accounting.GeneralLedger.Application.Journals.Services;
using Accounting.GeneralLedger.Domain.Common.Interfaces;
using Accounting.GeneralLedger.Domain.Journals.Entities;
using Accounting.GeneralLedger.Domain.Journals.Enums;
using Accounting.GeneralLedger.Domain.Journals.Interfaces;
using Accounting.GeneralLedger.Domain.Journals.ValueObjects;

namespace Accounting.CashManagement.Application.Transfers.Services;

public sealed class SubmitBankTransferForApprovalService
{
    private readonly IBankTransferRepository _transferRepository;
    private readonly IBankAccountRepository _bankAccountRepository;
    private readonly IJournalNumberGenerator _journalNumberGenerator;
    private readonly IJournalAccountValidator _accountValidator;
    private readonly CreateJournalEntryService _createJournalService;
    private readonly SubmitJournalForApprovalService _submitJournalService;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;
    private readonly IUnitOfWork _unitOfWork;

    public SubmitBankTransferForApprovalService(
        IBankTransferRepository transferRepository,
        IBankAccountRepository bankAccountRepository,
        IJournalNumberGenerator journalNumberGenerator,
        IJournalAccountValidator accountValidator,
        CreateJournalEntryService createJournalService,
        SubmitJournalForApprovalService submitJournalService,
        ITenantContext tenantContext,
        ICompanyContext companyContext,
        IUnitOfWork unitOfWork)
    {
        _transferRepository = transferRepository;
        _bankAccountRepository = bankAccountRepository;
        _journalNumberGenerator = journalNumberGenerator;
        _accountValidator = accountValidator;
        _createJournalService = createJournalService;
        _submitJournalService = submitJournalService;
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
            throw new ArgumentException("Bank transfer ID is required.");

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
                var transfer = await _transferRepository.GetForUpdateAsync(
                    transferId,
                    tenantId!.Value,
                    companyId!.Value,
                    ct);

                if (transfer is null)
                    throw new KeyNotFoundException(
                        "Bank transfer was not found.");

                if (transfer.Status != BankTransferStatus.Draft)
                    throw new InvalidOperationException(
                        "Only draft bank transfers can be submitted for approval.");

                var sourceAccount = await _bankAccountRepository.GetForUpdateAsync(
                    transfer.SourceBankAccountId,
                    tenantId!.Value,
                    companyId!.Value,
                    ct);

                if (sourceAccount is null)
                    throw new InvalidOperationException(
                        "The source bank account was not found.");

                var destinationAccount = await _bankAccountRepository.GetForUpdateAsync(
                    transfer.DestinationBankAccountId,
                    tenantId!.Value,
                    companyId!.Value,
                    ct);

                if (destinationAccount is null)
                    throw new InvalidOperationException(
                        "The destination bank account was not found.");

                ValidateBankAccount(
                    sourceAccount,
                    transfer.AccountingBookId,
                    transfer.CurrencyCode,
                    "Source");

                ValidateBankAccount(
                    destinationAccount,
                    transfer.AccountingBookId,
                    transfer.CurrencyCode,
                    "Destination");

                if (sourceAccount.GeneralLedgerAccountId ==
                    destinationAccount.GeneralLedgerAccountId)
                {
                    throw new InvalidOperationException(
                        "Source and destination bank accounts must use different general ledger accounts.");
                }

                var sourceGlAccountIsValid =
                    await _bankAccountRepository.GeneralLedgerAccountIsValidAsync(
                        tenantId!.Value,
                        transfer.AccountingBookId,
                        sourceAccount.GeneralLedgerAccountId,
                        ct);

                if (!sourceGlAccountIsValid)
                    throw new InvalidOperationException(
                        "The source bank GL account must be active, posting-enabled, and marked as a cash or cash equivalent account.");

                var destinationGlAccountIsValid =
                    await _bankAccountRepository.GeneralLedgerAccountIsValidAsync(
                        tenantId!.Value,
                        transfer.AccountingBookId,
                        destinationAccount.GeneralLedgerAccountId,
                        ct);

                if (!destinationGlAccountIsValid)
                    throw new InvalidOperationException(
                        "The destination bank GL account must be active, posting-enabled, and marked as a cash or cash equivalent account.");

                var sourceCategory =
                    await _accountValidator.GetPostingAccountCashFlowCategoryAsync(
                        tenantId!.Value,
                        companyId!.Value,
                        transfer.AccountingBookId,
                        sourceAccount.GeneralLedgerAccountId,
                        ct);

                if (sourceCategory is null)
                    throw new InvalidOperationException(
                        "The source bank GL account is not a valid posting account.");

                var destinationCategory =
                    await _accountValidator.GetPostingAccountCashFlowCategoryAsync(
                        tenantId!.Value,
                        companyId!.Value,
                        transfer.AccountingBookId,
                        destinationAccount.GeneralLedgerAccountId,
                        ct);

                if (destinationCategory is null)
                    throw new InvalidOperationException(
                        "The destination bank GL account is not a valid posting account.");

                var journalNumber =
                    await _journalNumberGenerator.GenerateNextAsync(
                        tenantId!.Value,
                        transfer.AccountingBookId,
                        transfer.TransferDate,
                        ct);

                var journal = new JournalEntry(
                    tenantId!.Value,
                    transfer.CompanyId,
                    transfer.AccountingBookId,
                    journalNumber,
                    $"Bank transfer {transfer.TransferNumber}: {transfer.Description}",
                    transfer.TransferDate,
                    JournalType.BankTransfer,
                    JournalSource.CashManagement);

                var amount = new Money(
                    transfer.Amount,
                    transfer.CurrencyCode);

                var zero = new Money(
                    0,
                    transfer.CurrencyCode);

                journal.AddLine(
                    destinationAccount.GeneralLedgerAccountId,
                    $"Transfer received - {destinationAccount.AccountName}",
                    amount,
                    zero,
                    MapCashFlowActivity(destinationCategory.Value));

                journal.AddLine(
                    sourceAccount.GeneralLedgerAccountId,
                    $"Transfer sent - {sourceAccount.AccountName}",
                    zero,
                    amount,
                    MapCashFlowActivity(sourceCategory.Value));

                if (!journal.IsBalanced())
                    throw new InvalidOperationException(
                        "The generated bank transfer journal is not balanced.");

                await _createJournalService.ExecuteWithinTransactionAsync(
                    journal,
                    tenantId!.Value,
                    userId,
                    ct);

                await _submitJournalService.ExecuteWithinTransactionAsync(
                    journal.Id,
                    tenantId!.Value,
                    userId,
                    ct);

                transfer.MarkAsPendingApproval(journal.Id);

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

    private static void ValidateBankAccount(
        Accounting.CashManagement.Domain.BankAccounts.Entities.BankAccount account,
        Guid accountingBookId,
        string currencyCode,
        string accountRole)
    {
        if (account.Status != BankAccountStatus.Active)
            throw new InvalidOperationException(
                $"The {accountRole.ToLowerInvariant()} bank account is not active.");

        if (account.AccountingBookId != accountingBookId)
            throw new InvalidOperationException(
                $"The {accountRole.ToLowerInvariant()} bank account does not belong to the transfer accounting book.");

        if (!string.Equals(
                account.CurrencyCode,
                currencyCode,
                StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                $"The {accountRole.ToLowerInvariant()} bank account currency does not match the transfer currency.");
        }
    }

    private static CashFlowActivity MapCashFlowActivity(
        CashFlowCategory category)
    {
        return category switch
        {
            CashFlowCategory.Operating => CashFlowActivity.Operating,
            CashFlowCategory.Investing => CashFlowActivity.Investing,
            CashFlowCategory.Financing => CashFlowActivity.Financing,
            CashFlowCategory.Excluded => CashFlowActivity.Excluded,
            _ => throw new ArgumentOutOfRangeException(
                nameof(category),
                "Invalid cash flow category.")
        };
    }
}
