
using Accounting.AccountsPayable.Domain.Suppliers.Repositories;
using Accounting.Purchasing.Application.Quotations.DTOs;
using Accounting.Purchasing.Application.Quotations.Interfaces;
using Accounting.Purchasing.Domain.Quotations.Entities;
using Accounting.Purchasing.Domain.Quotations.Enums;
using Accounting.Purchasing.Domain.Quotations.Interfaces;
using Accounting.Purchasing.Domain.Rfqs.Interfaces;

namespace Accounting.Purchasing.Application.Quotations.Services;

public sealed class SupplierQuotationComparisonService
    : ISupplierQuotationComparisonService
{
    private readonly ISupplierQuotationComparisonRepository _comparisonRepository;
    private readonly ISupplierQuotationRepository _quotationRepository;
    private readonly IRequestForQuotationRepository _rfqRepository;
    private readonly ISupplierRepository _supplierRepository;

    public SupplierQuotationComparisonService(
        ISupplierQuotationComparisonRepository comparisonRepository,
        ISupplierQuotationRepository quotationRepository,
        IRequestForQuotationRepository rfqRepository,
        ISupplierRepository supplierRepository)
    {
        _comparisonRepository = comparisonRepository;
        _quotationRepository = quotationRepository;
        _rfqRepository = rfqRepository;
        _supplierRepository = supplierRepository;
    }

    public async Task<SupplierQuotationComparisonResponse> CreateAsync(
        Guid tenantId,
        Guid companyId,
        Guid createdByUserId,
        CreateSupplierQuotationComparisonRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.Lines is null || request.Lines.Count < 2)
            throw new InvalidOperationException(
                "At least two supplier quotations are required.");

        var rfq = await _rfqRepository.GetByIdAsync(
            tenantId, companyId, request.RequestForQuotationId,
            cancellationToken);

        if (rfq is null)
            throw new InvalidOperationException("The RFQ was not found.");

        if (await _comparisonRepository.ExistsByNumberAsync(
                tenantId, companyId, request.ComparisonNumber,
                cancellationToken))
        {
            throw new InvalidOperationException(
                "The comparison number already exists.");
        }

        if (request.Lines.Select(x => x.SupplierQuotationId).Distinct().Count()
            != request.Lines.Count)
        {
            throw new InvalidOperationException(
                "Duplicate supplier quotations are not allowed.");
        }

        var comparison = new SupplierQuotationComparison(
            tenantId,
            companyId,
            request.RequestForQuotationId,
            request.ComparisonNumber,
            request.ComparisonDateUtc,
            createdByUserId,
            request.Notes);

        foreach (var requestedLine in request.Lines)
        {
            var quotation = await _quotationRepository.GetByIdAsync(
                tenantId, companyId, requestedLine.SupplierQuotationId,
                cancellationToken);

            if (quotation is null)
                throw new InvalidOperationException(
                    $"Supplier quotation {requestedLine.SupplierQuotationId} was not found.");

            if (quotation.RequestForQuotationId != request.RequestForQuotationId)
                throw new InvalidOperationException(
                    "All quotations must belong to the selected RFQ.");

            if (quotation.Status != SupplierQuotationStatus.Submitted
                && quotation.Status != SupplierQuotationStatus.UnderReview
                && quotation.Status != SupplierQuotationStatus.Accepted)
            {
                throw new InvalidOperationException(
                    $"Quotation {quotation.QuotationNumber} is not eligible for comparison.");
            }

            var supplier = await _supplierRepository.GetByIdAsync(
                quotation.SupplierId, tenantId, companyId, cancellationToken);

            if (supplier is null)
                throw new InvalidOperationException(
                    $"Supplier for quotation {quotation.QuotationNumber} was not found.");

            var line = new SupplierQuotationComparisonLine(
                quotation.Id,
                supplier.Id,
                supplier.Name,
                quotation.QuotationNumber,
                quotation.CurrencyCode,
                quotation.Subtotal,
                quotation.TotalDiscount,
                quotation.TotalTax,
                quotation.GrandTotal,
                quotation.ValidUntilUtc,
                quotation.PaymentTerms,
                quotation.DeliveryTerms,
                requestedLine.DeliveryLeadTimeDays,
                requestedLine.EvaluationNotes);

            comparison.AddLine(line);
        }

        await _comparisonRepository.AddAsync(comparison, cancellationToken);
        await _comparisonRepository.SaveChangesAsync(cancellationToken);

        return Map(comparison);
    }

    public async Task<SupplierQuotationComparisonResponse?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid comparisonId,
        CancellationToken cancellationToken = default)
    {
        var comparison = await _comparisonRepository.GetByIdAsync(
            tenantId, companyId, comparisonId, cancellationToken);

        return comparison is null ? null : Map(comparison);
    }

    public async Task<(IReadOnlyList<SupplierQuotationComparisonResponse> Items, int TotalCount)> SearchAsync(
        Guid tenantId,
        Guid companyId,
        Guid? requestForQuotationId,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        if (page < 1)
            throw new ArgumentOutOfRangeException(nameof(page));

        if (pageSize < 1 || pageSize > 200)
            throw new ArgumentOutOfRangeException(nameof(pageSize));

        var result = await _comparisonRepository.SearchAsync(
            tenantId, companyId, requestForQuotationId,
            page, pageSize, cancellationToken);

        return (
            result.Items.Select(Map).ToList(),
            result.TotalCount);
    }

    public async Task<SupplierQuotationComparisonResponse> RecommendQuotationAsync(
        Guid tenantId,
        Guid companyId,
        Guid comparisonId,
        Guid supplierQuotationId,
        CancellationToken cancellationToken = default)
    {
        var comparison = await GetRequiredComparisonAsync(
            tenantId, companyId, comparisonId, cancellationToken);

        comparison.RecommendQuotation(supplierQuotationId);

        await _comparisonRepository.SaveChangesAsync(cancellationToken);

        return Map(comparison);
    }

    public async Task<SupplierQuotationComparisonResponse> CompleteAsync(
        Guid tenantId,
        Guid companyId,
        Guid comparisonId,
        Guid selectedQuotationId,
        CancellationToken cancellationToken = default)
    {
        var comparison = await GetRequiredComparisonAsync(
            tenantId, companyId, comparisonId, cancellationToken);

        comparison.Complete(selectedQuotationId);

        await _comparisonRepository.SaveChangesAsync(cancellationToken);

        return Map(comparison);
    }

    public async Task<SupplierQuotationComparisonResponse> CancelAsync(
        Guid tenantId,
        Guid companyId,
        Guid comparisonId,
        CancellationToken cancellationToken = default)
    {
        var comparison = await GetRequiredComparisonAsync(
            tenantId, companyId, comparisonId, cancellationToken);

        comparison.Cancel();

        await _comparisonRepository.SaveChangesAsync(cancellationToken);

        return Map(comparison);
    }

    private async Task<SupplierQuotationComparison> GetRequiredComparisonAsync(
        Guid tenantId,
        Guid companyId,
        Guid comparisonId,
        CancellationToken cancellationToken)
    {
        return await _comparisonRepository.GetByIdAsync(
                   tenantId, companyId, comparisonId, cancellationToken)
               ?? throw new InvalidOperationException(
                   "Supplier quotation comparison was not found.");
    }

    private static SupplierQuotationComparisonResponse Map(
        SupplierQuotationComparison comparison)
    {
        var lines = comparison.Lines.Select(line =>
            new SupplierQuotationComparisonLineResponse(
                line.Id,
                line.SupplierQuotationId,
                line.SupplierId,
                line.SupplierName,
                line.QuotationNumber,
                line.CurrencyCode,
                line.Subtotal,
                line.TotalDiscount,
                line.TotalTax,
                line.GrandTotal,
                line.ValidUntilUtc,
                line.PaymentTerms,
                line.DeliveryTerms,
                line.DeliveryLeadTimeDays,
                line.EvaluationNotes,
                line.IsRecommended))
            .ToList();

        return new SupplierQuotationComparisonResponse(
            comparison.Id,
            comparison.CompanyId,
            comparison.RequestForQuotationId,
            comparison.ComparisonNumber,
            comparison.ComparisonDateUtc,
            comparison.Status.ToString(),
            comparison.SelectedQuotationId,
            comparison.CreatedByUserId,
            comparison.CreatedAtUtc,
            comparison.CompletedAtUtc,
            comparison.Notes,
            lines);
    }
}
