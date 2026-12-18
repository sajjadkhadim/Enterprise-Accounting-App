using Accounting.Domain.Common.Entities;
using Accounting.Purchasing.Domain.Quotations.Enums;

namespace Accounting.Purchasing.Domain.Quotations.Entities;

public sealed class SupplierQuotation : TenantEntity
{
    private readonly List<SupplierQuotationLine> _lines = [];

    public Guid CompanyId { get; private set; }
    public Guid RequestForQuotationId { get; private set; }
    public Guid RfqSupplierInvitationId { get; private set; }
    public Guid SupplierId { get; private set; }

    public string QuotationNumber { get; private set; } = null!;
    public DateTime QuotationDateUtc { get; private set; }
    public DateTime ValidUntilUtc { get; private set; }
    public string CurrencyCode { get; private set; } = null!;
    public string? PaymentTerms { get; private set; }
    public string? DeliveryTerms { get; private set; }
    public string? Notes { get; private set; }

    public SupplierQuotationStatus Status { get; private set; }
        = SupplierQuotationStatus.Draft;

    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? SubmittedAtUtc { get; private set; }

    public IReadOnlyCollection<SupplierQuotationLine> Lines => _lines.AsReadOnly();

    public decimal Subtotal => _lines.Sum(x => x.GrossAmount);

    public decimal TotalDiscount => _lines.Sum(x => x.DiscountAmount);

    public decimal TotalTax => _lines.Sum(x => x.TaxAmount);

    public decimal GrandTotal => _lines.Sum(x => x.LineTotal);

    private SupplierQuotation() { }

    public SupplierQuotation(
        Guid tenantId,
        Guid companyId,
        Guid requestForQuotationId,
        Guid rfqSupplierInvitationId,
        Guid supplierId,
        string quotationNumber,
        DateTime quotationDateUtc,
        DateTime validUntilUtc,
        string currencyCode,
        string? paymentTerms,
        string? deliveryTerms,
        string? notes)
        : base(tenantId)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company is required.");

        if (requestForQuotationId == Guid.Empty)
            throw new ArgumentException("RFQ is required.");

        if (rfqSupplierInvitationId == Guid.Empty)
            throw new ArgumentException("Supplier invitation is required.");

        if (supplierId == Guid.Empty)
            throw new ArgumentException("Supplier is required.");

        if (string.IsNullOrWhiteSpace(quotationNumber))
            throw new ArgumentException("Quotation number is required.");

        if (validUntilUtc <= quotationDateUtc)
            throw new ArgumentException("Quotation validity must be after quotation date.");

        if (string.IsNullOrWhiteSpace(currencyCode))
            throw new ArgumentException("Currency code is required.");

        CompanyId = companyId;
        RequestForQuotationId = requestForQuotationId;
        RfqSupplierInvitationId = rfqSupplierInvitationId;
        SupplierId = supplierId;
        QuotationNumber = quotationNumber.Trim();
        QuotationDateUtc = quotationDateUtc;
        ValidUntilUtc = validUntilUtc;
        CurrencyCode = currencyCode.Trim().ToUpperInvariant();
        PaymentTerms = paymentTerms?.Trim();
        DeliveryTerms = deliveryTerms?.Trim();
        Notes = notes?.Trim();
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void AddLine(SupplierQuotationLine line)
    {
        if (Status != SupplierQuotationStatus.Draft)
            throw new InvalidOperationException(
                "Lines can only be added to draft quotations.");

        if (_lines.Any(x => x.LineNumber == line.LineNumber))
            throw new InvalidOperationException(
                "Quotation line numbers must be unique.");

        _lines.Add(line);
    }

    public void Submit()
    {
        if (Status != SupplierQuotationStatus.Draft)
            throw new InvalidOperationException(
                "Only draft quotations can be submitted.");

        if (_lines.Count == 0)
            throw new InvalidOperationException(
                "A quotation must contain at least one line.");

        Status = SupplierQuotationStatus.Submitted;
        SubmittedAtUtc = DateTime.UtcNow;
    }

    public void MarkUnderReview()
    {
        if (Status != SupplierQuotationStatus.Submitted)
            throw new InvalidOperationException(
                "Only submitted quotations can be reviewed.");

        Status = SupplierQuotationStatus.UnderReview;
    }

    public void Accept()
    {
        if (Status != SupplierQuotationStatus.UnderReview)
            throw new InvalidOperationException(
                "Only quotations under review can be accepted.");

        Status = SupplierQuotationStatus.Accepted;
    }

    public void Reject()
    {
        if (Status != SupplierQuotationStatus.UnderReview)
            throw new InvalidOperationException(
                "Only quotations under review can be rejected.");

        Status = SupplierQuotationStatus.Rejected;
    }

    public void Withdraw()
    {
        if (Status != SupplierQuotationStatus.Draft &&
            Status != SupplierQuotationStatus.Submitted)
        {
            throw new InvalidOperationException(
                "Only draft or submitted quotations can be withdrawn.");
        }

        Status = SupplierQuotationStatus.Withdrawn;
    }
}