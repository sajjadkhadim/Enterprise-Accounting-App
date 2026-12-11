
using Accounting.AccountsPayable.Domain.Configuration.Repositories;
using Accounting.Application.Abstractions;
using Accounting.CashManagement.Application.Transactions.DTOs;
using Accounting.CashManagement.Domain.Transactions.Enums;
using Accounting.CashManagement.Domain.Transactions.Interfaces;
using Accounting.Domain.Common.Interfaces;
using Accounting.FixedAssets.Domain.Maintenance.Entities;
using Accounting.FixedAssets.Domain.Maintenance.Enums;
using Accounting.FixedAssets.Domain.Maintenance.Interfaces;
using Accounting.GeneralLedger.Application.Journals.Services;

namespace Accounting.API.Services.CashManagement;

public sealed class PostMaintenanceVendorInvoiceCashTransactionService
{
    public const string SourceType = "FixedAssetMaintenanceVendorInvoice";

    private readonly ICashTransactionRepository _cashRepository;
    private readonly IFixedAssetMaintenanceVendorInvoiceRepository _invoiceRepository;
    private readonly IFixedAssetMaintenanceVendorInvoicePaymentRepository _paymentRepository;
    private readonly PostJournalEntryService _postJournalService;
    private readonly IAccountsPayableSettingsRepository _apSettingsRepository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;
    private readonly IUnitOfWork _unitOfWork;

    public PostMaintenanceVendorInvoiceCashTransactionService(
        ICashTransactionRepository cashRepository,
        IFixedAssetMaintenanceVendorInvoiceRepository invoiceRepository,
        IFixedAssetMaintenanceVendorInvoicePaymentRepository paymentRepository,
        PostJournalEntryService postJournalService,
         IAccountsPayableSettingsRepository apSettingsRepository,
        ITenantContext tenantContext,
        ICompanyContext companyContext,
        IUnitOfWork unitOfWork)
    {
        _cashRepository = cashRepository;
        _invoiceRepository = invoiceRepository;
        _paymentRepository = paymentRepository;
        _postJournalService = postJournalService;
        _apSettingsRepository = apSettingsRepository;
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

        if (tenantId is null || tenantId == Guid.Empty ||
            companyId is null || companyId == Guid.Empty)
        {
            throw new UnauthorizedAccessException(
                "Tenant and company context are required.");
        }

        return await _unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var transaction = await _cashRepository.GetForUpdateAsync(
                    transactionId,
                    tenantId.Value,
                    companyId.Value,
                    ct);

                if (transaction is null)
                    throw new KeyNotFoundException(
                        "Cash transaction was not found.");

                if (transaction.SourceReferenceType is not null)
                {
                    throw new InvalidOperationException(
                        "Source-linked cash transactions must be posted through their dedicated integration workflow.");
                }
                
                if (transaction.Status != CashTransactionStatus.PendingApproval)
                    throw new InvalidOperationException(
                        "Only cash transactions pending approval can be posted.");

                if (transaction.TransactionType !=
                    Accounting.CashManagement.Domain.Transactions.Enums.CashTransactionType.Withdrawal)
                {
                    throw new InvalidOperationException(
                        "Maintenance vendor invoice payments must be cash withdrawals.");
                }

                if (transaction.JournalEntryId is null)
                    throw new InvalidOperationException(
                        "The cash transaction has no associated journal entry.");

                if (transaction.SourceReferenceType != SourceType ||
                    transaction.SourceReferenceId is null)
                {
                    throw new InvalidOperationException(
                        "The cash transaction is not linked to a maintenance vendor invoice.");
                }

                var invoice = await _invoiceRepository.GetForUpdateAsync(
                    tenantId.Value,
                    companyId.Value,
                    transaction.AccountingBookId,
                    transaction.SourceReferenceId.Value,
                    ct);

                if (invoice is null)
                    throw new KeyNotFoundException(
                        "The linked maintenance vendor invoice was not found.");

                if (invoice.ApprovalStatus !=
                    MaintenanceVendorInvoiceApprovalStatus.Approved)
                {
                    throw new InvalidOperationException(
                        "Only approved maintenance vendor invoices can be paid.");
                }

                var apSettings = await _apSettingsRepository.GetAsync(
                    tenantId.Value,
                    companyId.Value,
                    transaction.AccountingBookId,
                    ct);

                if (apSettings is null ||
                    transaction.CounterAccountId != apSettings.PayableControlAccountId)
                {
                    throw new InvalidOperationException(
                        "The cash transaction counter account must be the configured Accounts Payable control account.");
                }

                var paymentReference = string.IsNullOrWhiteSpace(transaction.Reference)
                    ? transaction.TransactionNumber
                    : transaction.Reference;

                if (await _paymentRepository.PaymentReferenceExistsAsync(
                    tenantId.Value,
                    companyId.Value,
                    transaction.AccountingBookId,
                    paymentReference,
                    ct))
                {
                    throw new InvalidOperationException(
                        "This maintenance vendor invoice payment reference already exists.");
                }

                if (!string.Equals(
                        transaction.CurrencyCode,
                        invoice.CurrencyCode,
                        StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException(
                        "The cash transaction currency must match the vendor invoice currency.");
                }

                if (transaction.Amount > invoice.OutstandingAmount)
                {
                    throw new InvalidOperationException(
                        "The payment amount cannot exceed the invoice outstanding amount.");
                }

                // Post the GL journal first, inside the same transaction.
                await _postJournalService.ExecuteWithinTransactionAsync(
                    transaction.JournalEntryId.Value,
                    tenantId.Value,
                    userId,
                    ct);

                // Update the invoice only after journal posting succeeds.
                invoice.RecordPayment(transaction.Amount);

                var payment = new FixedAssetMaintenanceVendorInvoicePayment(
                    tenantId.Value,
                    companyId.Value,
                    transaction.AccountingBookId,
                    invoice.Id,
                    transaction.Amount,
                    transaction.TransactionDate,
                    paymentReference,
                    userId,
                    transaction.Description);

                await _paymentRepository.AddAsync(payment, ct);

                transaction.MarkAsPosted();

                // All repositories share the same AppDbContext and UOW.
                await _cashRepository.SaveChangesAsync(ct);
                await _invoiceRepository.SaveChangesAsync(ct);
                await _paymentRepository.SaveChangesAsync(ct);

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
