
using Accounting.AccountsReceivable.Application.Invoices.DTOs;
using Accounting.AccountsReceivable.Domain.Invoices.Enums;
using Accounting.AccountsReceivable.Domain.Invoices.Interfaces;
using Accounting.Domain.Common.Interfaces;

namespace Accounting.AccountsReceivable.Application.Invoices.Services;

public sealed class CustomerInvoiceInquiryService
{
    private readonly ICustomerInvoiceRepository _invoiceRepository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public CustomerInvoiceInquiryService(
        ICustomerInvoiceRepository invoiceRepository,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _invoiceRepository = invoiceRepository;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    public async Task<CustomerInvoiceResponse> GetByIdAsync(
        Guid invoiceId,
        CancellationToken cancellationToken = default)
    {
        var (tenantId, companyId) = GetContext();

        var invoice = await _invoiceRepository.GetByIdAsync(
            invoiceId,
            tenantId,
            companyId,
            cancellationToken);

        if (invoice is null)
            throw new KeyNotFoundException("Customer invoice not found.");

        return Map(invoice);
    }

    public async Task<(List<CustomerInvoiceResponse> Items, int TotalCount)> SearchAsync(
        Guid? customerId,
        CustomerInvoiceStatus? status,
        DateOnly? fromDate,
        DateOnly? toDate,
        string? searchTerm,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        if (pageNumber < 1)
            throw new ArgumentOutOfRangeException(nameof(pageNumber));

        if (pageSize < 1 || pageSize > 200)
            throw new ArgumentOutOfRangeException(nameof(pageSize));

        if (fromDate.HasValue && toDate.HasValue &&
            fromDate.Value > toDate.Value)
        {
            throw new ArgumentException(
                "From date cannot be after to date.");
        }

        var (tenantId, companyId) = GetContext();

        var result = await _invoiceRepository.SearchAsync(
            tenantId,
            companyId,
            customerId,
            status,
            fromDate,
            toDate,
            searchTerm,
            pageNumber,
            pageSize,
            cancellationToken);

        return (
            result.Items.Select(Map).ToList(),
            result.TotalCount);
    }

    private (Guid TenantId, Guid CompanyId) GetContext()
    {
        if (_tenantContext.TenantId is not Guid tenantId ||
            tenantId == Guid.Empty)
            throw new InvalidOperationException("A valid tenant context is required.");

        if (_companyContext.CompanyId is not Guid companyId ||
            companyId == Guid.Empty)
            throw new InvalidOperationException("A company must be selected.");

        return (tenantId, companyId);
    }

    private static CustomerInvoiceResponse Map(
        Domain.Invoices.Entities.CustomerInvoice invoice)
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
