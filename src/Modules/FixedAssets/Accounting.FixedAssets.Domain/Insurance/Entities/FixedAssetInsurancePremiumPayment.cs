
using Accounting.Domain.Common.Entities;

namespace Accounting.FixedAssets.Domain.Insurance.Entities;

public class FixedAssetInsurancePremiumPayment : TenantEntity
{
    public Guid CompanyId { get; private set; }
    public Guid AccountingBookId { get; private set; }
    public Guid InsurancePolicyId { get; private set; }

    public DateOnly PaymentDate { get; private set; }
    public decimal Amount { get; private set; }
    public string CurrencyCode { get; private set; } = string.Empty;
    public string? PaymentReference { get; private set; }
    public string? Notes { get; private set; }

    public Guid? JournalEntryId { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    private FixedAssetInsurancePremiumPayment() { }

    public FixedAssetInsurancePremiumPayment(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid insurancePolicyId,
        DateOnly paymentDate,
        decimal amount,
        string currencyCode,
        string? paymentReference = null,
        string? notes = null)
        : base(tenantId)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException("Tenant ID is required.");

        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID is required.");

        if (insurancePolicyId == Guid.Empty)
            throw new ArgumentException("Insurance policy ID is required.");

        if (paymentDate == default)
            throw new ArgumentException("Payment date is required.");

        if (amount <= 0)
            throw new ArgumentException("Payment amount must be greater than zero.");

        var normalizedCurrency = currencyCode.Trim().ToUpperInvariant();

        if (normalizedCurrency.Length != 3)
            throw new ArgumentException("Currency code must contain exactly three characters.");

        if (paymentReference?.Trim().Length > 100)
            throw new ArgumentException("Payment reference cannot exceed 100 characters.");

        if (notes?.Trim().Length > 1000)
            throw new ArgumentException("Notes cannot exceed 1000 characters.");

        CompanyId = companyId;
        AccountingBookId = accountingBookId;
        InsurancePolicyId = insurancePolicyId;
        PaymentDate = paymentDate;
        Amount = decimal.Round(amount, 2);
        CurrencyCode = normalizedCurrency;
        PaymentReference = Normalize(paymentReference);
        Notes = Normalize(notes);
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void AssociateJournalEntry(Guid journalEntryId)
    {
        if (journalEntryId == Guid.Empty)
            throw new ArgumentException("Journal entry ID is required.");

        if (JournalEntryId.HasValue)
            throw new InvalidOperationException(
                "A journal entry is already associated with this payment.");

        JournalEntryId = journalEntryId;
    }

    private static string? Normalize(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
