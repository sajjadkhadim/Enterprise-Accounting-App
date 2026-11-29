
using Accounting.AccountsReceivable.Application.Invoices.DTOs;
using Accounting.AccountsReceivable.Domain.Invoices.Entities;
using Accounting.AccountsReceivable.Domain.Invoices.Interfaces;
using Accounting.Application.Abstractions;
using Accounting.Domain.Common.Interfaces;

namespace Accounting.AccountsReceivable.Application.Invoices.Services;

public sealed class CreateCustomerInvoiceService
{
    private readonly ICustomerInvoiceRepository _invoiceRepository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;
    private readonly IUnitOfWork _unitOfWork;

    public CreateCustomerInvoiceService(
        ICustomerInvoiceRepository invoiceRepository,
        ITenantContext tenantContext,
        ICompanyContext companyContext,
        IUnitOfWork unitOfWork)
    {
        _invoiceRepository = invoiceRepository;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
        _unitOfWork = unitOfWork;
    }

    public async Task<CustomerInvoiceResponse> ExecuteAsync(
        CreateCustomerInvoiceRequest request,
        CancellationToken cancellationToken = default)
    {
        if (_tenantContext.TenantId is not Guid tenantId ||
            tenantId == Guid.Empty)
            throw new InvalidOperationException("A valid tenant context is required.");

        if (_companyContext.CompanyId is not Guid companyId ||
            companyId == Guid.Empty)
            throw new InvalidOperationException("A company must be selected.");

        if (request.Lines is null || request.Lines.Count == 0)
            throw new InvalidOperationException("At least one invoice line is required.");

        var invoiceNumber = request.InvoiceNumber.Trim().ToUpperInvariant();

        if (await _invoiceRepository.ExistsByNumberAsync(
            tenantId, companyId, invoiceNumber, cancellationToken))
        {
            throw new InvalidOperationException(
                "An invoice with this number already exists.");
        }

        if (!await _invoiceRepository.CustomerIsValidAsync(
            request.CustomerId, tenantId, companyId, cancellationToken))
        {
            throw new InvalidOperationException(
                "The customer does not exist, is inactive, or belongs to another company.");
        }

        if (!await _invoiceRepository.AccountingBookIsValidAsync(
            request.AccountingBookId, tenantId, companyId, cancellationToken))
        {
            throw new InvalidOperationException(
                "The accounting book does not belong to this company.");
        }

        var accountIds = request.Lines
            .Select(x => x.AccountId)
            .Distinct()
            .ToList();

        if (!await _invoiceRepository.AccountsAreValidAsync(
            accountIds, tenantId, cancellationToken))
        {
            throw new InvalidOperationException(
                "One or more invoice accounts are invalid or not posting accounts.");
        }

        var invoice = new CustomerInvoice(
            tenantId,
            companyId,
            request.AccountingBookId,
            request.CustomerId,
            invoiceNumber,
            request.CustomerReferenceNumber,
            request.InvoiceDate,
            request.DueDate,
            request.CurrencyCode
            );

        foreach (var line in request.Lines)
        {
            invoice.AddLine(new CustomerInvoiceLine(
                line.AccountId,
                line.Description,
                line.Quantity,
                line.UnitPrice,
                line.TaxRate));
        }

        if (invoice.TotalAmount <= 0)
            throw new InvalidOperationException("Invoice total must be positive.");

        await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            await _invoiceRepository.AddAsync(invoice, ct);
            await _invoiceRepository.SaveChangesAsync(ct);
            return true;
        }, cancellationToken);

        return Map(invoice);
    }

    private static CustomerInvoiceResponse Map(CustomerInvoice invoice)
    {
        return new CustomerInvoiceResponse(
            invoice.Id,
            invoice.CompanyId,
            invoice.AccountingBookId,
            invoice.CustomerId,
            invoice.InvoiceNumber,
            invoice.CustomerReferenceNumber,
            invoice.InvoiceDate,
            invoice.DueDate,
            invoice.CurrencyCode,
            invoice.Status,
            invoice.Subtotal,
            invoice.TaxTotal,
            invoice.TotalAmount,
            invoice.JournalEntryId,
            invoice.CreatedAtUtc,
            invoice.Lines.Select(x => new CustomerInvoiceLineResponse(
                x.Id,
                x.AccountId,
                x.Description,
                x.Quantity,
                x.UnitPrice,
                x.TaxRate,
                x.Subtotal,
                x.TaxAmount,
                x.Total)).ToList());
    }
}
