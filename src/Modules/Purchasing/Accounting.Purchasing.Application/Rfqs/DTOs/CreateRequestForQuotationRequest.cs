namespace Accounting.Purchasing.Application.Rfqs.DTOs;

public sealed record CreateRequestForQuotationRequest(
    string RfqNumber,
    DateTime RfqDateUtc,
    DateTime SubmissionDeadlineUtc,
    string? Description,
    IReadOnlyList<CreateRequestForQuotationLineRequest> Lines);