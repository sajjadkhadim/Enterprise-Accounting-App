
using Accounting.AccountsPayable.Application.Payments.DTOs;
using Accounting.AccountsPayable.Domain.Payments.Enums;
using Accounting.AccountsPayable.Domain.Payments.Interfaces;

namespace Accounting.AccountsPayable.Application.Payments.Services;

public sealed class SupplierPaymentInquiryService
{
    private readonly ISupplierPaymentRepository _repository;

    public SupplierPaymentInquiryService(
        ISupplierPaymentRepository repository)
    {
        _repository = repository;
    }

    public async Task<SupplierPaymentResponse?> GetByIdAsync(
        Guid paymentId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        var payment = await _repository.GetByIdAsync(
            paymentId,
            tenantId,
            companyId,
            cancellationToken);

        return payment is null
            ? null
            : SupplierPaymentResponse.FromEntity(payment);
    }

    public async Task<object> SearchAsync(
        Guid tenantId,
        Guid companyId,
        string? paymentNumber,
        Guid? supplierId,
        SupplierPaymentStatus? status,
        DateOnly? fromDate,
        DateOnly? toDate,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        if (page < 1)
            throw new ArgumentException("Page must be greater than zero.");

        if (pageSize < 1 || pageSize > 100)
            throw new ArgumentException(
                "Page size must be between 1 and 100.");

        if (fromDate.HasValue && toDate.HasValue &&
            fromDate.Value > toDate.Value)
        {
            throw new ArgumentException(
                "From date cannot be later than to date.");
        }

        var result = await _repository.SearchAsync(
            tenantId,
            companyId,
            paymentNumber,
            supplierId,
            status,
            fromDate,
            toDate,
            page,
            pageSize,
            cancellationToken);

        return new
        {
            Items = result.Items.Select(
                SupplierPaymentResponse.FromEntity),
            result.TotalCount,
            Page = page,
            PageSize = pageSize,
            TotalPages = (int)Math.Ceiling(
                result.TotalCount / (double)pageSize)
        };
    }
}
