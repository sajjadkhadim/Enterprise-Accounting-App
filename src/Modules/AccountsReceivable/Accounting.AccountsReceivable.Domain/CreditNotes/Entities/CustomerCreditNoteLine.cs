namespace Accounting.AccountsReceivable.Domain.CreditNotes.Entities;

public class CustomerCreditNoteLine
{
    public Guid Id { get; private set; }

    public Guid CustomerCreditNoteId { get; private set; }

    public Guid AccountId { get; private set; }

    public string Description { get; private set; } = string.Empty;

    public decimal Quantity { get; private set; }

    public decimal UnitPrice { get; private set; }

    public decimal TaxRate { get; private set; }

    public decimal Subtotal => Math.Round(Quantity * UnitPrice, 2);

    public decimal TaxAmount =>
        Math.Round(Subtotal * TaxRate / 100m, 2);

    public decimal Total => Subtotal + TaxAmount;

    private CustomerCreditNoteLine()
    {
    }

    public CustomerCreditNoteLine(
        Guid accountId,
        string description,
        decimal quantity,
        decimal unitPrice,
        decimal taxRate)
    {
        if (accountId == Guid.Empty)
            throw new ArgumentException("Account ID is required.");

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Description is required.");

        if (description.Trim().Length > 500)
            throw new ArgumentException("Description cannot exceed 500 characters.");

        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero.");

        if (unitPrice <= 0)
            throw new ArgumentException("Unit price must be greater than zero.");

        if (taxRate < 0 || taxRate > 100)
            throw new ArgumentException("Tax rate must be between 0 and 100.");

        Id = Guid.NewGuid();
        AccountId = accountId;
        Description = description.Trim();
        Quantity = Math.Round(quantity, 4);
        UnitPrice = Math.Round(unitPrice, 4);
        TaxRate = Math.Round(taxRate, 2);
    }

    internal void SetCustomerCreditNoteId(Guid customerCreditNoteId)
    {
        if (customerCreditNoteId == Guid.Empty)
            throw new ArgumentException("Customer credit note ID is required.");

        CustomerCreditNoteId = customerCreditNoteId;
    }
}