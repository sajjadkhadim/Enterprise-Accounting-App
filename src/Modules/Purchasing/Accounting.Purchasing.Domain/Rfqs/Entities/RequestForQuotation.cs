
using Accounting.Domain.Common.Entities;
using Accounting.Purchasing.Domain.Rfqs.Enums;

namespace Accounting.Purchasing.Domain.Rfqs.Entities;

public sealed class RequestForQuotation : TenantEntity
{
    private readonly List<RequestForQuotationLine> _lines = [];

    public Guid CompanyId { get; private set; }
    public string RfqNumber { get; private set; } = string.Empty;
    public DateTime RfqDateUtc { get; private set; }
    public DateTime SubmissionDeadlineUtc { get; private set; }
    public string? Description { get; private set; }
    public RfqStatus Status { get; private set; } = RfqStatus.Draft;
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? PublishedAtUtc { get; private set; }
    public DateTime? ClosedAtUtc { get; private set; }

    public IReadOnlyCollection<RequestForQuotationLine> Lines =>
        _lines.AsReadOnly();

    private RequestForQuotation() { }

    public RequestForQuotation(
        Guid tenantId,
        Guid companyId,
        string rfqNumber,
        DateTime rfqDateUtc,
        DateTime submissionDeadlineUtc,
        string? description = null)
        : base(tenantId)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (string.IsNullOrWhiteSpace(rfqNumber))
            throw new ArgumentException("RFQ number is required.");

        if (submissionDeadlineUtc <= rfqDateUtc)
            throw new ArgumentException(
                "Submission deadline must be after the RFQ date.");

        CompanyId = companyId;
        RfqNumber = rfqNumber.Trim();
        RfqDateUtc = rfqDateUtc;
        SubmissionDeadlineUtc = submissionDeadlineUtc;
        Description = string.IsNullOrWhiteSpace(description)
            ? null
            : description.Trim();
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void AddLine(RequestForQuotationLine line)
    {
        ArgumentNullException.ThrowIfNull(line);

        if (Status != RfqStatus.Draft)
            throw new InvalidOperationException(
                "Lines can only be added to draft RFQs.");

        if (_lines.Any(x => x.LineNumber == line.LineNumber))
            throw new InvalidOperationException(
                "RFQ line numbers must be unique.");

        _lines.Add(line);
    }

    public void Publish()
    {
        if (Status != RfqStatus.Draft)
            throw new InvalidOperationException(
                "Only draft RFQs can be published.");

        if (_lines.Count == 0)
            throw new InvalidOperationException(
                "An RFQ must contain at least one line.");

        if (SubmissionDeadlineUtc <= DateTime.UtcNow)
            throw new InvalidOperationException(
                "Submission deadline must be in the future.");

        Status = RfqStatus.Published;
        PublishedAtUtc = DateTime.UtcNow;
    }

    public void Close()
    {
        if (Status != RfqStatus.Published)
            throw new InvalidOperationException(
                "Only published RFQs can be closed.");

        Status = RfqStatus.Closed;
        ClosedAtUtc = DateTime.UtcNow;
    }

    public void Cancel()
    {
        if (Status == RfqStatus.Closed ||
            Status == RfqStatus.Cancelled)
            throw new InvalidOperationException(
                "Closed or cancelled RFQs cannot be cancelled.");

        Status = RfqStatus.Cancelled;
    }
}
