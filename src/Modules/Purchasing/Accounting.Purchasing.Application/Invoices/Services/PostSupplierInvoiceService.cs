using Accounting.AccountsPayable.Application.Bills.Services;
using Accounting.AccountsPayable.Domain.Bills.Repositories;
using Accounting.Application.Abstractions;
using Accounting.Inventory.Domain.Accounting.Interfaces;
using Accounting.Purchasing.Application.Invoices.Interfaces;
using Accounting.Purchasing.Domain.Invoices.Entities;
using Accounting.Purchasing.Domain.Invoices.Interfaces;

namespace Accounting.Purchasing.Application.Invoices.Services;

public sealed class PostSupplierInvoiceService : IPostSupplierInvoiceService
{
    private readonly ISupplierInvoiceRepository _invoiceRepository;
    private readonly ISupplierBillRepository _billRepository;
    private readonly IInventoryAccountingBookRepository _accountingBookRepository;
    private readonly IInventoryGlAccountMappingRepository _glMappingRepository;
    private readonly CreateSupplierBillService _createBillService;
    private readonly SubmitSupplierBillForApprovalService _submitBillService;
    private readonly ApproveSupplierBillService _approveBillService;
    private readonly PostSupplierBillService _postBillService;
    private readonly IUnitOfWork _unitOfWork;

    public PostSupplierInvoiceService(
        ISupplierInvoiceRepository invoiceRepository,
        ISupplierBillRepository billRepository,
        IInventoryAccountingBookRepository accountingBookRepository,
        IInventoryGlAccountMappingRepository glMappingRepository,
        CreateSupplierBillService createBillService,
        SubmitSupplierBillForApprovalService submitBillService,
        ApproveSupplierBillService approveBillService,
        PostSupplierBillService postBillService,
        IUnitOfWork unitOfWork)
    {
        _invoiceRepository = invoiceRepository;
        _billRepository = billRepository;
        _accountingBookRepository = accountingBookRepository;
        _glMappingRepository = glMappingRepository;
        _createBillService = createBillService;
        _submitBillService = submitBillService;
        _approveBillService = approveBillService;
        _postBillService = postBillService;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid invoiceId,
        Guid accountingBookId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            invoiceId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            userId == Guid.Empty)
        {
            throw new ArgumentException(
                "Tenant, company, invoice, accounting book, and user IDs are required.");
        }

        return await _unitOfWork.ExecuteInTransactionAsync(
            ct => ExecuteWithinTransactionAsync(
                tenantId,
                companyId,
                invoiceId,
                accountingBookId,
                userId,
                ct),
            cancellationToken);
    }

    private async Task<Guid> ExecuteWithinTransactionAsync(
        Guid tenantId,
        Guid companyId,
        Guid invoiceId,
        Guid accountingBookId,
        Guid userId,
        CancellationToken cancellationToken)
    {
        var invoice = await _invoiceRepository.GetForUpdateAsync(
            tenantId,
            companyId,
            invoiceId,
            cancellationToken);

        if (invoice is null)
            throw new KeyNotFoundException("Supplier invoice not found.");

        if (invoice.Status !=
            Accounting.Purchasing.Domain.Invoices.Enums.SupplierInvoiceStatus.Approved)
        {
            throw new InvalidOperationException(
                "Only approved supplier invoices can be posted.");
        }

        if (invoice.AccountingBookId.HasValue ||
            invoice.SupplierBillId.HasValue ||
            invoice.JournalEntryId.HasValue)
        {
            throw new InvalidOperationException(
                "The supplier invoice already has posting references.");
        }

        if (!await _accountingBookRepository.IsActiveForCompanyAsync(
            tenantId,
            companyId,
            accountingBookId,
            cancellationToken))
        {
            throw new InvalidOperationException(
                "The accounting book is not active for this company.");
        }

        var hasInventoryLines = invoice.Lines.Any(
            x => x.InventoryItemId.HasValue);

        Guid? grniAccountId = null;

        if (hasInventoryLines)
        {
            var mapping = await _glMappingRepository.GetByAccountingBookAsync(
                tenantId,
                companyId,
                accountingBookId,
                cancellationToken);

            if (mapping is null || !mapping.IsActive)
            {
                throw new InvalidOperationException(
                    "An active inventory GL mapping is required for inventory-linked invoice lines.");
            }

            grniAccountId = mapping.GoodsReceivedNotInvoicedAccountId;
        }

        var billLines = invoice.Lines.Select(line =>
        {
            var accountId = line.InventoryItemId.HasValue
                ? grniAccountId!.Value
                : line.AccountId
                    ?? throw new InvalidOperationException(
                        $"Invoice line {line.LineNumber} requires a GL account.");

            return new CreateBillLineData(
                accountId,
                line.ItemDescription,
                line.InvoicedQuantity,
                line.UnitPrice,
                line.TaxPercentage,
                line.DiscountPercentage);
        }).ToList();

        var invoiceDate = DateOnly.FromDateTime(invoice.InvoiceDateUtc);
        var dueDate = invoice.DueDateUtc.HasValue
            ? DateOnly.FromDateTime(invoice.DueDateUtc.Value)
            : (DateOnly?)null;

        var billNumber = $"PINV-{invoice.Id:N}";

        var billId = await _createBillService.ExecuteAsync(
            tenantId,
            companyId,
            accountingBookId,
            invoice.SupplierId,
            billNumber,
            invoice.InvoiceNumber,
            invoiceDate,
            dueDate,
            invoice.CurrencyCode,
            billLines,
            cancellationToken);

        var bill = await _billRepository.GetByIdAsync(
            billId,
            tenantId,
            companyId,
            cancellationToken)
            ?? throw new InvalidOperationException(
                "The newly created AP bill could not be loaded.");

        bill.SubmitForApproval();
        await _billRepository.SaveChangesAsync(cancellationToken);

        bill.Approve();
        await _billRepository.SaveChangesAsync(cancellationToken);

        var journalEntryId = await _postBillService.ExecuteWithinTransactionAsync(
            billId,
            tenantId,
            companyId,
            userId,
            cancellationToken);

        invoice.LinkAccountingBook(accountingBookId);
        invoice.LinkSupplierBill(billId);
        invoice.LinkJournalEntry(journalEntryId);
        invoice.MarkPosted();

        await _invoiceRepository.SaveChangesAsync(cancellationToken);

        return journalEntryId;
    }
}