namespace Accounting.FixedAssets.Application.Maintenance.DTOs;

public sealed class MaintenanceVendorInvoiceEmailHistoryDto
{
    public Guid Id { get; set; }
    public Guid InvoiceId { get; set; }
    public string RecipientEmail { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public Guid SentByUserId { get; set; }
    public DateTime SentAtUtc { get; set; }
    public bool IsSuccessful { get; set; }
    public string? ErrorMessage { get; set; }
}