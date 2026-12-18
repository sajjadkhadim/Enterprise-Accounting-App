
using Accounting.Purchasing.Application.Rfqs.DTOs;
using Accounting.Purchasing.Application.Rfqs.Interfaces;
using Accounting.Purchasing.Domain.Rfqs.Entities;
using Accounting.Purchasing.Domain.Rfqs.Interfaces;

namespace Accounting.Purchasing.Application.Rfqs.Services;

public sealed class RequestForQuotationService : IRequestForQuotationService
{
    private readonly IRequestForQuotationRepository _repository;

    public RequestForQuotationService(IRequestForQuotationRepository repository)
    {
        _repository = repository;
    }

    public async Task<RequestForQuotationResponse> CreateAsync(
        Guid tenantId,
        Guid companyId,
        CreateRequestForQuotationRequest request,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty || companyId == Guid.Empty)
            throw new ArgumentException("Tenant and company are required.");

        ArgumentNullException.ThrowIfNull(request);

        if (request.Lines is null || request.Lines.Count == 0)
            throw new InvalidOperationException("At least one RFQ line is required.");

        if (await _repository.ExistsByNumberAsync(
            tenantId, companyId, request.RfqNumber, cancellationToken))
            throw new InvalidOperationException("An RFQ with this number already exists.");

        var rfq = new RequestForQuotation(
            tenantId,
            companyId,
            request.RfqNumber,
            request.RfqDateUtc,
            request.SubmissionDeadlineUtc,
            request.Description);

        var lineNumber = 1;

        foreach (var line in request.Lines)
        {
            rfq.AddLine(new RequestForQuotationLine(
                lineNumber++,
                line.ItemDescription,
                line.RequestedQuantity,
                line.UnitOfMeasure,
                line.ItemCode,
                line.RequiredDateUtc,
                line.Specifications));
        }

        await _repository.AddAsync(rfq, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);

        return Map(rfq);
    }

    public async Task<RequestForQuotationResponse?> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid rfqId,
        CancellationToken cancellationToken = default)
    {
        var rfq = await _repository.GetByIdAsync(
            tenantId, companyId, rfqId, cancellationToken);

        return rfq is null ? null : Map(rfq);
    }

    public async Task<IReadOnlyList<RequestForQuotationResponse>> SearchAsync(
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        var rfqs = await _repository.SearchAsync(
            tenantId, companyId, cancellationToken);

        return rfqs.Select(Map).ToList();
    }

    public async Task<RequestForQuotationResponse> PublishAsync(
        Guid tenantId,
        Guid companyId,
        Guid rfqId,
        CancellationToken cancellationToken = default)
    {
        var rfq = await GetEntityAsync(tenantId, companyId, rfqId, cancellationToken);
        rfq.Publish();

        await _repository.SaveChangesAsync(cancellationToken);
        return Map(rfq);
    }

    public async Task<RequestForQuotationResponse> CloseAsync(
        Guid tenantId,
        Guid companyId,
        Guid rfqId,
        CancellationToken cancellationToken = default)
    {
        var rfq = await GetEntityAsync(tenantId, companyId, rfqId, cancellationToken);
        rfq.Close();

        await _repository.SaveChangesAsync(cancellationToken);
        return Map(rfq);
    }

    public async Task<RequestForQuotationResponse> CancelAsync(
        Guid tenantId,
        Guid companyId,
        Guid rfqId,
        CancellationToken cancellationToken = default)
    {
        var rfq = await GetEntityAsync(tenantId, companyId, rfqId, cancellationToken);
        rfq.Cancel();

        await _repository.SaveChangesAsync(cancellationToken);
        return Map(rfq);
    }

    private async Task<RequestForQuotation> GetEntityAsync(
        Guid tenantId,
        Guid companyId,
        Guid rfqId,
        CancellationToken cancellationToken)
    {
        return await _repository.GetByIdAsync(
            tenantId, companyId, rfqId, cancellationToken)
            ?? throw new KeyNotFoundException("Request for quotation was not found.");
    }

    private static RequestForQuotationResponse Map(RequestForQuotation rfq)
    {
        return new RequestForQuotationResponse
        {
            Id = rfq.Id,
            CompanyId = rfq.CompanyId,
            RfqNumber = rfq.RfqNumber,
            RfqDateUtc = rfq.RfqDateUtc,
            SubmissionDeadlineUtc = rfq.SubmissionDeadlineUtc,
            Description = rfq.Description,
            Status = rfq.Status.ToString(),
            CreatedAtUtc = rfq.CreatedAtUtc,
            PublishedAtUtc = rfq.PublishedAtUtc,
            ClosedAtUtc = rfq.ClosedAtUtc,
            Lines = rfq.Lines.Select(line => new RequestForQuotationLineResponse
            {
                Id = line.Id,
                LineNumber = line.LineNumber,
                ItemDescription = line.ItemDescription,
                ItemCode = line.ItemCode,
                RequestedQuantity = line.RequestedQuantity,
                UnitOfMeasure = line.UnitOfMeasure,
                RequiredDateUtc = line.RequiredDateUtc,
                Specifications = line.Specifications
            }).ToList()
        };
    }
}
