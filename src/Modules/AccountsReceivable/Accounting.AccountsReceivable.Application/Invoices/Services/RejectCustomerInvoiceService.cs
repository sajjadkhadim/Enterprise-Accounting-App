
using Accounting.AccountsReceivable.Domain.Invoices.Interfaces;
using Accounting.Application.Abstractions;
using Accounting.Domain.Common.Interfaces;

namespace Accounting.AccountsReceivable.Application.Invoices.Services;

public class RejectCustomerInvoiceService
{
    private readonly ICustomerInvoiceRepository _invoiceRepository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;
    private readonly IUnitOfWork _unitOfWork;

    public RejectCustomerInvoiceService(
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

    public async Task ExecuteAsync(
        Guid invoiceId,
        string reason,
        CancellationToken cancellationToken = default)
    {
        var tenantId = _tenantContext.TenantId;
        var companyId = _companyContext.CompanyId;

        if (tenantId is null || companyId is null)
            throw new InvalidOperationException(
                "Tenant and company context are required.");

        await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var invoice = await _invoiceRepository.GetForUpdateAsync(
                invoiceId,
                tenantId!.Value,
                companyId!.Value,
                ct);

            if (invoice is null)
                throw new KeyNotFoundException("Customer invoice not found.");

            invoice.Reject(reason);

            await _invoiceRepository.SaveChangesAsync(ct);

            return true;
        }, cancellationToken);
    }
}
