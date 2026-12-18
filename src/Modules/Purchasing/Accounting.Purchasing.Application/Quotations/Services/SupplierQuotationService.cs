using Accounting.Purchasing.Application.Quotations.DTOs;
using Accounting.Purchasing.Application.Quotations.Interfaces;
using Accounting.Purchasing.Domain.Quotations.Entities;
using Accounting.Purchasing.Domain.Quotations.Enums;
using Accounting.Purchasing.Domain.Quotations.Interfaces;
using Accounting.Purchasing.Domain.Rfqs.Enums;
using Accounting.Purchasing.Domain.Rfqs.Interfaces;

namespace Accounting.Purchasing.Application.Quotations.Services;

public sealed class SupplierQuotationService : ISupplierQuotationService
{
    private readonly ISupplierQuotationRepository _quotationRepository;
    private readonly IRfqSupplierInvitationRepository _invitationRepository;
    private readonly IRequestForQuotationRepository _rfqRepository;

    public SupplierQuotationService(
        ISupplierQuotationRepository quotationRepository,
        IRfqSupplierInvitationRepository invitationRepository,
        IRequestForQuotationRepository rfqRepository)
    {
        _quotationRepository = quotationRepository;
        _invitationRepository = invitationRepository;
        _rfqRepository = rfqRepository;
    }

    public async Task<SupplierQuotationResponse> CreateAsync(
        Guid tenantId,
        Guid companyId,
        CreateSupplierQuotationRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.Lines is null || request.Lines.Count == 0)
            throw new InvalidOperationException(
                "A supplier quotation must contain at least one line.");

        var invitation = await _invitationRepository.GetByIdAsync(
            tenantId, companyId,
            request.RfqSupplierInvitationId,
            cancellationToken);

        if (invitation is null)
            throw new InvalidOperationException(
                "Supplier invitation was not found.");

        if (invitation.Status != RfqSupplierInvitationStatus.Invited &&
            invitation.Status != RfqSupplierInvitationStatus.Accepted)
        {
            throw new InvalidOperationException(
                "A quotation can only be created for an active supplier invitation.");
        }

        var rfq = await _rfqRepository.GetByIdAsync(
            tenantId, companyId,
            invitation.RequestForQuotationId,
            cancellationToken);

        if (rfq is null || rfq.Status != RfqStatus.Published)
            throw new InvalidOperationException(
                "Supplier quotations can only be created for published RFQs.");

        if (await _quotationRepository.ExistsByNumberAsync(
                tenantId, companyId,
                request.QuotationNumber,
                cancellationToken))
        {
            throw new InvalidOperationException(
                "A quotation with this number already exists.");
        }

        if (await _quotationRepository.GetByInvitationIdAsync(
                tenantId, companyId,
                invitation.Id,
                cancellationToken) is not null)
        {
            throw new InvalidOperationException(
                "A quotation already exists for this supplier invitation.");
        }

        var quotation = new SupplierQuotation(
            tenantId,
            companyId,
            invitation.RequestForQuotationId,
            invitation.Id,
            invitation.SupplierId,
            request.QuotationNumber,
            request.QuotationDateUtc,
            request.ValidUntilUtc,
            request.CurrencyCode,
            request.PaymentTerms,
            request.DeliveryTerms,
            request.Notes);

        foreach (var lineRequest in request.Lines)
        {
            quotation.AddLine(new SupplierQuotationLine(
                lineRequest.LineNumber,
                lineRequest.ItemDescription,
                lineRequest.ItemCode,
                lineRequest.QuotedQuantity,
                lineRequest.UnitOfMeasure,
                lineRequest.UnitPrice,
                lineRequest.DiscountPercentage,
                lineRequest.TaxPercentage,
                lineRequest.ExpectedDeliveryDateUtc,
                lineRequest.Notes));
        }

        await _quotationRepository.AddAsync(
            quotation, cancellationToken);

        await _quotationRepository.SaveChangesAsync(cancellationToken);

        return Map(quotation);
    }

    public async Task<SupplierQuotationResponse?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid quotationId,
        CancellationToken cancellationToken = default)
    {
        var quotation = await _quotationRepository.GetByIdAsync(
            tenantId, companyId, quotationId, cancellationToken);

        return quotation is null ? null : Map(quotation);
    }

    public async Task<IReadOnlyList<SupplierQuotationResponse>> SearchAsync(
        Guid tenantId,
        Guid companyId,
        Guid? rfqId = null,
        Guid? supplierId = null,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        if (page < 1 || pageSize < 1 || pageSize > 200)
            throw new ArgumentException("Invalid pagination parameters.");

        var result = await _quotationRepository.SearchAsync(
            tenantId, companyId, rfqId, supplierId,
            page, pageSize, cancellationToken);

        return result.Items.Select(Map).ToList();
    }

    public Task<SupplierQuotationResponse> SubmitAsync(
        Guid tenantId,
        Guid companyId,
        Guid quotationId,
        CancellationToken cancellationToken = default)
    {
        return UpdateAsync(
            tenantId, companyId, quotationId,
            quotation =>
            {
                quotation.Submit();
            },
            cancellationToken,
            markInvitationSubmitted: true);
    }

    public Task<SupplierQuotationResponse> MarkUnderReviewAsync(
        Guid tenantId,
        Guid companyId,
        Guid quotationId,
        CancellationToken cancellationToken = default)
    {
        return UpdateAsync(
            tenantId, companyId, quotationId,
            quotation => quotation.MarkUnderReview(),
            cancellationToken);
    }

    public Task<SupplierQuotationResponse> AcceptAsync(
        Guid tenantId,
        Guid companyId,
        Guid quotationId,
        CancellationToken cancellationToken = default)
    {
        return UpdateAsync(
            tenantId, companyId, quotationId,
            quotation => quotation.Accept(),
            cancellationToken);
    }

    public Task<SupplierQuotationResponse> RejectAsync(
        Guid tenantId,
        Guid companyId,
        Guid quotationId,
        CancellationToken cancellationToken = default)
    {
        return UpdateAsync(
            tenantId, companyId, quotationId,
            quotation => quotation.Reject(),
            cancellationToken);
    }

    public Task<SupplierQuotationResponse> WithdrawAsync(
        Guid tenantId,
        Guid companyId,
        Guid quotationId,
        CancellationToken cancellationToken = default)
    {
        return UpdateAsync(
            tenantId, companyId, quotationId,
            quotation => quotation.Withdraw(),
            cancellationToken);
    }

    private async Task<SupplierQuotationResponse> UpdateAsync(
        Guid tenantId,
        Guid companyId,
        Guid quotationId,
        Action<SupplierQuotation> update,
        CancellationToken cancellationToken,
        bool markInvitationSubmitted = false)
    {
        var quotation = await _quotationRepository.GetByIdAsync(
            tenantId, companyId, quotationId, cancellationToken);

        if (quotation is null)
            throw new InvalidOperationException(
                "Supplier quotation was not found.");

        if (markInvitationSubmitted)
        {
            var invitation = await _invitationRepository.GetByIdAsync(
                tenantId, companyId,
                quotation.RfqSupplierInvitationId,
                cancellationToken);

            if (invitation is null)
                throw new InvalidOperationException(
                    "Supplier invitation was not found.");

            var rfq = await _rfqRepository.GetByIdAsync(
                tenantId, companyId,
                quotation.RequestForQuotationId,
                cancellationToken);

            if (rfq is null || rfq.Status != RfqStatus.Published)
                throw new InvalidOperationException(
                    "Quotations can only be submitted for published RFQs.");

            invitation.MarkQuotationSubmitted();
        }

        update(quotation);

        await _quotationRepository.SaveChangesAsync(cancellationToken);

        if (markInvitationSubmitted)
            await _invitationRepository.SaveChangesAsync(cancellationToken);

        return Map(quotation);
    }

    private static SupplierQuotationResponse Map(
        SupplierQuotation quotation)
    {
        return new SupplierQuotationResponse(
            quotation.Id,
            quotation.CompanyId,
            quotation.RequestForQuotationId,
            quotation.RfqSupplierInvitationId,
            quotation.SupplierId,
            quotation.QuotationNumber,
            quotation.QuotationDateUtc,
            quotation.ValidUntilUtc,
            quotation.CurrencyCode,
            quotation.PaymentTerms,
            quotation.DeliveryTerms,
            quotation.Notes,
            quotation.Status.ToString(),
            quotation.CreatedAtUtc,
            quotation.SubmittedAtUtc,
            quotation.Subtotal,
            quotation.TotalDiscount,
            quotation.TotalTax,
            quotation.GrandTotal,
            quotation.Lines
                .OrderBy(x => x.LineNumber)
                .Select(x => new SupplierQuotationLineResponse(
                    x.Id,
                    x.LineNumber,
                    x.ItemDescription,
                    x.ItemCode,
                    x.QuotedQuantity,
                    x.UnitOfMeasure,
                    x.UnitPrice,
                    x.DiscountPercentage,
                    x.GrossAmount,
                    x.DiscountAmount,
                    x.TaxableAmount,
                    x.TaxPercentage,
                    x.TaxAmount,
                    x.LineTotal,
                    x.ExpectedDeliveryDateUtc,
                    x.Notes))
                .ToList());
    }
}