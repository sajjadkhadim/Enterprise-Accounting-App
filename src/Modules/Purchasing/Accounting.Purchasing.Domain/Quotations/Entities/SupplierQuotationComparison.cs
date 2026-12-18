
using Accounting.Domain.Common.Entities;
using Accounting.Purchasing.Domain.Quotations.Enums;

namespace Accounting.Purchasing.Domain.Quotations.Entities;

public sealed class SupplierQuotationComparison : TenantEntity
{
    private readonly List<SupplierQuotationComparisonLine> _lines = [];

    public Guid CompanyId { get; private set; }
    public Guid RequestForQuotationId { get; private set; }
    public string ComparisonNumber { get; private set; } = null!;
    public DateTime ComparisonDateUtc { get; private set; }
    public QuotationComparisonStatus Status { get; private set; }
    public Guid? SelectedQuotationId { get; private set; }
    public Guid CreatedByUserId { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? CompletedAtUtc { get; private set; }
    public string? Notes { get; private set; }

    public IReadOnlyCollection<SupplierQuotationComparisonLine> Lines => _lines.AsReadOnly();

    private SupplierQuotationComparison()
    {
    }

    public SupplierQuotationComparison(
        Guid tenantId,
        Guid companyId,
        Guid requestForQuotationId,
        string comparisonNumber,
        DateTime comparisonDateUtc,
        Guid createdByUserId,
        string? notes = null)
        : base(tenantId)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company is required.", nameof(companyId));

        if (requestForQuotationId == Guid.Empty)
            throw new ArgumentException("RFQ is required.", nameof(requestForQuotationId));

        if (string.IsNullOrWhiteSpace(comparisonNumber))
            throw new ArgumentException("Comparison number is required.", nameof(comparisonNumber));

        if (createdByUserId == Guid.Empty)
            throw new ArgumentException("Created by user is required.", nameof(createdByUserId));

        CompanyId = companyId;
        RequestForQuotationId = requestForQuotationId;
        ComparisonNumber = comparisonNumber.Trim();
        ComparisonDateUtc = comparisonDateUtc;
        CreatedByUserId = createdByUserId;
        Notes = notes?.Trim();
        Status = QuotationComparisonStatus.Draft;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void AddLine(SupplierQuotationComparisonLine line)
    {
        if (Status != QuotationComparisonStatus.Draft)
            throw new InvalidOperationException("Only draft comparisons can be modified.");

        ArgumentNullException.ThrowIfNull(line);

        if (_lines.Any(x => x.SupplierQuotationId == line.SupplierQuotationId))
            throw new InvalidOperationException("This quotation is already included in the comparison.");

        _lines.Add(line);
    }

    public void Complete(Guid selectedQuotationId)
    {
        if (Status != QuotationComparisonStatus.Draft)
            throw new InvalidOperationException("Only draft comparisons can be completed.");

        if (_lines.Count < 2)
            throw new InvalidOperationException("At least two quotations are required for comparison.");

        if (!_lines.Any(x => x.SupplierQuotationId == selectedQuotationId))
            throw new InvalidOperationException("The selected quotation must belong to this comparison.");

        SelectedQuotationId = selectedQuotationId;
        Status = QuotationComparisonStatus.Completed;
        CompletedAtUtc = DateTime.UtcNow;
    }

    public void Cancel()
    {
        if (Status != QuotationComparisonStatus.Draft)
            throw new InvalidOperationException("Only draft comparisons can be cancelled.");

        Status = QuotationComparisonStatus.Cancelled;
    }

    public void RecommendQuotation(Guid supplierQuotationId)
    {
        if (Status != QuotationComparisonStatus.Draft)
            throw new InvalidOperationException(
                "Only draft comparisons can change recommendations.");

        var selectedLine = _lines.SingleOrDefault(
            x => x.SupplierQuotationId == supplierQuotationId);

        if (selectedLine is null)
            throw new InvalidOperationException(
                "The quotation must belong to this comparison.");

        foreach (var line in _lines)
            line.ClearRecommendation();

        selectedLine.MarkRecommended();
    }
    
}
