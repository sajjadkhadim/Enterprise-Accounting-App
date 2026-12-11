
using Accounting.Application.Abstractions;
using Accounting.FixedAssets.Application.Maintenance.DTOs;
using Accounting.FixedAssets.Application.Maintenance.Interfaces;
using Accounting.FixedAssets.Domain.Maintenance.Entities;
using Accounting.FixedAssets.Domain.Maintenance.Enums;
using Accounting.FixedAssets.Domain.Maintenance.Interfaces;
using ClosedXML.Excel;

namespace Accounting.FixedAssets.Application.Maintenance.Services;

public sealed class FixedAssetMaintenanceVendorInvoiceService
    : IFixedAssetMaintenanceVendorInvoiceService
{
    private readonly IFixedAssetMaintenanceVendorInvoiceRepository _invoiceRepository;
    private readonly IFixedAssetMaintenanceVendorRepository _vendorRepository;
    private readonly IFixedAssetMaintenanceWorkOrderRepository _workOrderRepository;
    private readonly IFixedAssetMaintenanceVendorInvoicePaymentRepository _paymentRepository;
    private readonly IFixedAssetMaintenanceVendorInvoiceApprovalHistoryRepository _approvalHistoryRepository;
    private readonly IFixedAssetMaintenanceVendorInvoiceEmailHistoryRepository _emailHistoryRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEmailSender _emailSender;

    public FixedAssetMaintenanceVendorInvoiceService(
        IFixedAssetMaintenanceVendorInvoiceRepository invoiceRepository,
        IFixedAssetMaintenanceVendorRepository vendorRepository,
        IFixedAssetMaintenanceWorkOrderRepository workOrderRepository,
        IFixedAssetMaintenanceVendorInvoicePaymentRepository paymentRepository,
        IFixedAssetMaintenanceVendorInvoiceApprovalHistoryRepository approvalHistoryRepository,
        IFixedAssetMaintenanceVendorInvoiceEmailHistoryRepository emailHistoryRepository,
        IUnitOfWork unitOfWork,
        IEmailSender emailSender)
    {
        _invoiceRepository = invoiceRepository;
        _vendorRepository = vendorRepository;
        _workOrderRepository = workOrderRepository;
        _paymentRepository = paymentRepository;
        _approvalHistoryRepository = approvalHistoryRepository;
        _emailHistoryRepository = emailHistoryRepository;
        _unitOfWork = unitOfWork;
        _emailSender = emailSender;
    }

    public async Task<MaintenanceVendorInvoiceDto> CreateAsync(
        Guid tenantId,
        Guid companyId,
        Guid userId,
        CreateMaintenanceVendorInvoiceRequest request,
        CancellationToken cancellationToken = default)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("User is required.");

        return await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var vendor = await _vendorRepository.GetByIdAsync(
                tenantId, companyId, request.VendorId, ct);

            if (vendor is null)
                throw new KeyNotFoundException(
                    "Maintenance vendor was not found.");

            var workOrder = await _workOrderRepository.GetByIdAsync(
                tenantId,
                companyId,
                request.AccountingBookId,
                request.WorkOrderId,
                ct);

            if (workOrder is null)
                throw new KeyNotFoundException(
                    "Maintenance work order was not found.");

            if (workOrder.VendorId != request.VendorId)
                throw new InvalidOperationException(
                    "The selected vendor does not match the work order vendor.");

            var exists = await _invoiceRepository.ExistsByInvoiceNumberAsync(
                tenantId,
                companyId,
                request.AccountingBookId,
                request.InvoiceNumber,
                cancellationToken: ct);

            if (exists)
                throw new InvalidOperationException(
                    "An invoice with this number already exists in this accounting book.");

            var invoice = new FixedAssetMaintenanceVendorInvoice(
                tenantId,
                companyId,
                request.AccountingBookId,
                request.VendorId,
                request.WorkOrderId,
                request.InvoiceNumber,
                request.InvoiceDate,
                request.DueDate,
                request.Amount,
                request.CurrencyCode,
                request.Notes);

            await _invoiceRepository.AddAsync(invoice, ct);
            await _invoiceRepository.SaveChangesAsync(ct);

            return Map(invoice);
        }, cancellationToken);
    }

    public async Task<MaintenanceVendorInvoiceDto> UpdateAsync(
        Guid tenantId,
        Guid companyId,
        Guid invoiceId,
        UpdateMaintenanceVendorInvoiceRequest request,
        CancellationToken cancellationToken = default)
    {
        return await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var invoice = await _invoiceRepository.GetByIdAsync(
                tenantId,
                companyId,
                request.AccountingBookId,
                invoiceId,
                ct);

            if (invoice is null)
                throw new KeyNotFoundException(
                    "Vendor invoice was not found.");

            var exists = await _invoiceRepository.ExistsByInvoiceNumberAsync(
                tenantId,
                companyId,
                request.AccountingBookId,
                request.InvoiceNumber,
                invoiceId,
                ct);

            if (exists)
                throw new InvalidOperationException(
                    "An invoice with this number already exists in this accounting book.");

            invoice.Update(
                request.InvoiceNumber,
                request.InvoiceDate,
                request.DueDate,
                request.Amount,
                request.CurrencyCode,
                request.Notes);

            await _invoiceRepository.SaveChangesAsync(ct);

            return Map(invoice);
        }, cancellationToken);
    }

    public async Task<MaintenanceVendorInvoiceDto> GetByIdAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid invoiceId,
        CancellationToken cancellationToken = default)
    {
        var invoice = await _invoiceRepository.GetByIdAsync(
            tenantId,
            companyId,
            accountingBookId,
            invoiceId,
            cancellationToken);

        if (invoice is null)
            throw new KeyNotFoundException(
                "Vendor invoice was not found.");

        return Map(invoice);
    }

    public async Task<IReadOnlyList<MaintenanceVendorInvoiceDto>> GetByVendorAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid vendorId,
        CancellationToken cancellationToken = default)
    {
        var invoices = await _invoiceRepository.GetByVendorAsync(
            tenantId,
            companyId,
            accountingBookId,
            vendorId,
            cancellationToken);

        return invoices.Select(Map).ToList();
    }

    public async Task<IReadOnlyList<MaintenanceVendorInvoiceDto>> GetByWorkOrderAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid workOrderId,
        CancellationToken cancellationToken = default)
    {
        var invoices = await _invoiceRepository.GetByWorkOrderAsync(
            tenantId,
            companyId,
            accountingBookId,
            workOrderId,
            cancellationToken);

        return invoices.Select(Map).ToList();
    }

    public async Task<IReadOnlyList<MaintenanceVendorInvoiceDto>> GetFilteredAsync(
        Guid tenantId,
        Guid companyId,
        MaintenanceVendorInvoiceFilterRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.FromDate.HasValue &&
            request.ToDate.HasValue &&
            request.FromDate.Value > request.ToDate.Value)
        {
            throw new ArgumentException(
                "FromDate cannot be later than ToDate.");
        }

        var invoices = await _invoiceRepository.GetFilteredAsync(
            tenantId,
            companyId,
            request.AccountingBookId,
            request.ApprovalStatus,
            request.VendorId,
            request.FromDate,
            request.ToDate,
            cancellationToken);

        return invoices.Select(Map).ToList();
    }

    public async Task<IReadOnlyList<MaintenanceVendorInvoiceAgingDto>>
        GetAgingReportAsync(
            Guid tenantId,
            Guid companyId,
            Guid accountingBookId,
            DateOnly asOfDate,
            CancellationToken cancellationToken = default)
    {
        var invoices = await _invoiceRepository.GetOutstandingAsync(
            tenantId,
            companyId,
            accountingBookId,
            cancellationToken);

        var report = new List<MaintenanceVendorInvoiceAgingDto>();

        foreach (var group in invoices.GroupBy(x => new
        {
            x.VendorId,
            x.CurrencyCode
        }))
        {
            var vendor = await _vendorRepository.GetByIdAsync(
                tenantId,
                companyId,
                group.Key.VendorId,
                cancellationToken);

            var current = 0m;
            var days1To30 = 0m;
            var days31To60 = 0m;
            var days61To90 = 0m;
            var over90Days = 0m;

            foreach (var invoice in group)
            {
                var outstanding = invoice.OutstandingAmount;
                var dueDate = invoice.DueDate ?? invoice.InvoiceDate;
                var daysOverdue = asOfDate.DayNumber - dueDate.DayNumber;

                if (daysOverdue <= 0)
                    current += outstanding;
                else if (daysOverdue <= 30)
                    days1To30 += outstanding;
                else if (daysOverdue <= 60)
                    days31To60 += outstanding;
                else if (daysOverdue <= 90)
                    days61To90 += outstanding;
                else
                    over90Days += outstanding;
            }

            report.Add(new MaintenanceVendorInvoiceAgingDto(
                group.Key.VendorId,
                vendor?.VendorName ?? "Unknown Vendor",
                group.Key.CurrencyCode,
                current,
                days1To30,
                days31To60,
                days61To90,
                over90Days,
                current + days1To30 + days31To60 + days61To90 + over90Days,
                group.Count()));
        }

        return report
            .OrderBy(x => x.VendorName)
            .ThenBy(x => x.CurrencyCode)
            .ToList();
    }

    public async Task<IReadOnlyList<MaintenanceVendorInvoicePaymentDto>> GetPaymentHistoryAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid invoiceId,
        CancellationToken cancellationToken = default)
    {
        var invoice = await _invoiceRepository.GetByIdAsync(
            tenantId,
            companyId,
            accountingBookId,
            invoiceId,
            cancellationToken);

        if (invoice is null)
            throw new KeyNotFoundException("Vendor invoice was not found.");

        var payments = await _paymentRepository.GetByInvoiceAsync(
            tenantId,
            companyId,
            accountingBookId,
            invoiceId,
            cancellationToken);

        return payments.Select(x => new MaintenanceVendorInvoicePaymentDto(
            x.Id,
            x.InvoiceId,
            x.Amount,
            x.PaymentDate,
            x.PaymentReference,
            x.Notes,
            x.RecordedByUserId,
            x.RecordedAtUtc)).ToList();
    }

    public async Task<IReadOnlyList<MaintenanceVendorPaymentReportDto>>
    GetPaymentReportAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        DateOnly fromDate,
        DateOnly toDate,
        CancellationToken cancellationToken = default)
    {
        if (fromDate > toDate)
            throw new ArgumentException(
                "FromDate cannot be later than ToDate.");

        var payments = await _paymentRepository.GetByDateRangeAsync(
            tenantId,
            companyId,
            accountingBookId,
            fromDate,
            toDate,
            cancellationToken);

        var invoiceIds = payments
            .Select(x => x.InvoiceId)
            .Distinct()
            .ToList();

        var invoices = new List<FixedAssetMaintenanceVendorInvoice>();

        foreach (var invoiceId in invoiceIds)
        {
            var invoice = await _invoiceRepository.GetByIdAsync(
                tenantId,
                companyId,
                accountingBookId,
                invoiceId,
                cancellationToken);

            if (invoice is not null)
                invoices.Add(invoice);
        }

        var invoiceLookup = invoices.ToDictionary(x => x.Id);
        var report = new List<MaintenanceVendorPaymentReportDto>();

        var groups = payments
            .Where(x => invoiceLookup.ContainsKey(x.InvoiceId))
            .GroupBy(x =>
            {
                var invoice = invoiceLookup[x.InvoiceId];

                return new
                {
                    invoice.VendorId,
                    invoice.CurrencyCode
                };
            });

        foreach (var group in groups)
        {
            var vendor = await _vendorRepository.GetByIdAsync(
                tenantId,
                companyId,
                group.Key.VendorId,
                cancellationToken);

            var paymentList = group.ToList();

            report.Add(new MaintenanceVendorPaymentReportDto(
                group.Key.VendorId,
                vendor?.VendorName ?? "Unknown Vendor",
                group.Key.CurrencyCode,
                paymentList.Sum(x => x.Amount),
                paymentList.Count,
                paymentList.Min(x => x.PaymentDate),
                paymentList.Max(x => x.PaymentDate)));
        }

        return report
            .OrderBy(x => x.VendorName)
            .ThenBy(x => x.CurrencyCode)
            .ToList();
    }

    public async Task<byte[]> ExportInvoicesToExcelAsync(
    Guid tenantId,
    Guid companyId,
    ExportMaintenanceVendorInvoicesRequest request,
    CancellationToken cancellationToken = default)
    {
        if (request.FromDate.HasValue &&
            request.ToDate.HasValue &&
            request.FromDate.Value > request.ToDate.Value)
        {
            throw new ArgumentException(
                "FromDate cannot be later than ToDate.");
        }

        var invoices = await _invoiceRepository.GetFilteredAsync(
            tenantId,
            companyId,
            request.AccountingBookId,
            request.ApprovalStatus,
            request.VendorId,
            request.FromDate,
            request.ToDate,
            cancellationToken);

        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Vendor Invoices");

        var headers = new[]
        {
        "Invoice Number",
        "Vendor",
        "Invoice Date",
        "Due Date",
        "Amount",
        "Paid Amount",
        "Outstanding Amount",
        "Currency",
        "Approval Status",
        "Payment Status",
        "Notes"
    };

        for (var i = 0; i < headers.Length; i++)
        {
            worksheet.Cell(1, i + 1).Value = headers[i];
        }

        var headerRange = worksheet.Range(1, 1, 1, headers.Length);
        headerRange.Style.Font.Bold = true;
        headerRange.Style.Fill.BackgroundColor = XLColor.LightBlue;
        headerRange.Style.Alignment.WrapText = true;

        var vendorNames = new Dictionary<Guid, string>();
        var row = 2;

        foreach (var invoice in invoices)
        {
            if (!vendorNames.TryGetValue(invoice.VendorId, out var vendorName))
            {
                var vendor = await _vendorRepository.GetByIdAsync(
                    tenantId,
                    companyId,
                    invoice.VendorId,
                    cancellationToken);

                vendorName = vendor?.VendorName ?? "Unknown Vendor";
                vendorNames[invoice.VendorId] = vendorName;
            }

            worksheet.Cell(row, 1).Value = invoice.InvoiceNumber;
            worksheet.Cell(row, 2).Value = vendorName;
            worksheet.Cell(row, 3).Value = invoice.InvoiceDate.ToDateTime(TimeOnly.MinValue);

            if (invoice.DueDate.HasValue)
                worksheet.Cell(row, 4).Value =
                    invoice.DueDate.Value.ToDateTime(TimeOnly.MinValue);

            worksheet.Cell(row, 5).Value = invoice.Amount;
            worksheet.Cell(row, 6).Value = invoice.PaidAmount;
            worksheet.Cell(row, 7).Value = invoice.OutstandingAmount;
            worksheet.Cell(row, 8).Value = invoice.CurrencyCode;
            worksheet.Cell(row, 9).Value = invoice.ApprovalStatus.ToString();
            worksheet.Cell(row, 10).Value = invoice.IsPaid ? "Paid" : "Outstanding";
            worksheet.Cell(row, 11).Value = invoice.Notes ?? string.Empty;

            row++;
        }

        worksheet.Columns().AdjustToContents();
        worksheet.SheetView.FreezeRows(1);
        worksheet.RangeUsed()?.SetAutoFilter();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);

        return stream.ToArray();
    }

    public async Task<MaintenanceVendorInvoiceDto> RecordPaymentAsync(
        Guid tenantId,
        Guid companyId,
        Guid invoiceId,
        Guid userId,
        RecordMaintenanceVendorInvoicePaymentRequest request,
        CancellationToken cancellationToken = default)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("Recording user is required.");

        return await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var invoice = await _invoiceRepository.GetByIdAsync(
                tenantId,
                companyId,
                request.AccountingBookId,
                invoiceId,
                ct);

            if (invoice is null)
                throw new KeyNotFoundException("Vendor invoice was not found.");

            var referenceExists = await _paymentRepository.PaymentReferenceExistsAsync(
                tenantId,
                companyId,
                request.AccountingBookId,
                request.PaymentReference,
                ct);

            if (referenceExists)
                throw new InvalidOperationException(
                    "This payment reference has already been recorded.");

            invoice.RecordPayment(request.PaymentAmount);

            var payment = new FixedAssetMaintenanceVendorInvoicePayment(
                tenantId,
                companyId,
                request.AccountingBookId,
                invoiceId,
                request.PaymentAmount,
                request.PaymentDate,
                request.PaymentReference,
                userId,
                request.Notes);

            await _paymentRepository.AddAsync(payment, ct);
            await _paymentRepository.SaveChangesAsync(ct);

            return Map(invoice);
        }, cancellationToken);
    }

    public async Task<MaintenanceVendorInvoiceDto> SubmitAsync(
        Guid tenantId,
        Guid companyId,
        Guid invoiceId,
        Guid userId,
        SubmitMaintenanceVendorInvoiceRequest request,
        CancellationToken cancellationToken = default)
    {
        return await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var invoice = await _invoiceRepository.GetByIdAsync(
                tenantId,
                companyId,
                request.AccountingBookId,
                invoiceId,
                ct);

            if (invoice is null)
                throw new KeyNotFoundException(
                    "Vendor invoice was not found.");

            invoice.Submit(userId);

            var history = new FixedAssetMaintenanceVendorInvoiceApprovalHistory(
                tenantId,
                companyId,
                request.AccountingBookId,
                invoiceId,
                MaintenanceVendorInvoiceApprovalStatus.Submitted,
                userId,
                "Invoice submitted for approval.");

            await _approvalHistoryRepository.AddAsync(history, ct);
            await _invoiceRepository.SaveChangesAsync(ct);

            return Map(invoice);
        }, cancellationToken);
    }

    public async Task<MaintenanceVendorInvoiceDto> ApproveAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid invoiceId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var invoice = await _invoiceRepository.GetByIdAsync(
                tenantId,
                companyId,
                accountingBookId,
                invoiceId,
                ct);

            if (invoice is null)
                throw new KeyNotFoundException(
                    "Vendor invoice was not found.");

            invoice.Approve(userId);

            var history = new FixedAssetMaintenanceVendorInvoiceApprovalHistory(
                tenantId,
                companyId,
                accountingBookId,
                invoiceId,
                MaintenanceVendorInvoiceApprovalStatus.Approved,
                userId,
                "Invoice approved.");

            await _approvalHistoryRepository.AddAsync(history, ct);
            await _invoiceRepository.SaveChangesAsync(ct);

            return Map(invoice);
        }, cancellationToken);
    }

    public async Task<MaintenanceVendorInvoiceDto> RejectAsync(
        Guid tenantId,
        Guid companyId,
        Guid invoiceId,
        Guid userId,
        RejectMaintenanceVendorInvoiceRequest request,
        CancellationToken cancellationToken = default)
    {
        return await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var invoice = await _invoiceRepository.GetByIdAsync(
                tenantId,
                companyId,
                request.AccountingBookId,
                invoiceId,
                ct);

            if (invoice is null)
                throw new KeyNotFoundException(
                    "Vendor invoice was not found.");

            invoice.Reject(userId, request.Reason);

            var history = new FixedAssetMaintenanceVendorInvoiceApprovalHistory(
                tenantId,
                companyId,
                request.AccountingBookId,
                invoiceId,
                MaintenanceVendorInvoiceApprovalStatus.Rejected,
                userId,
                request.Reason);

            await _approvalHistoryRepository.AddAsync(history, ct);
            await _invoiceRepository.SaveChangesAsync(ct);

            return Map(invoice);
        }, cancellationToken);
    }

    public async Task<IReadOnlyList<MaintenanceVendorInvoiceApprovalHistoryDto>>
        GetApprovalHistoryAsync(
            Guid tenantId,
            Guid companyId,
            Guid accountingBookId,
            Guid invoiceId,
            CancellationToken cancellationToken = default)
    {
        var invoice = await _invoiceRepository.GetByIdAsync(
            tenantId,
            companyId,
            accountingBookId,
            invoiceId,
            cancellationToken);

        if (invoice is null)
            throw new KeyNotFoundException(
                "Vendor invoice was not found.");

        var history = await _approvalHistoryRepository.GetByInvoiceAsync(
            tenantId,
            companyId,
            accountingBookId,
            invoiceId,
            cancellationToken);

        return history.Select(x =>
            new MaintenanceVendorInvoiceApprovalHistoryDto(
                x.Id,
                x.InvoiceId,
                x.Status,
                x.ActionByUserId,
                x.ActionAtUtc,
                x.Comments))
            .ToList();
    }

    public async Task EmailInvoiceAsync(
     Guid tenantId,
     Guid companyId,
     Guid invoiceId,
     Guid userId,
     EmailMaintenanceVendorInvoiceRequest request,
     CancellationToken cancellationToken = default)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("A valid user is required.");

        if (string.IsNullOrWhiteSpace(request.RecipientEmail))
            throw new ArgumentException("Recipient email is required.");

        try
        {
            _ = new System.Net.Mail.MailAddress(request.RecipientEmail);
        }
        catch (FormatException)
        {
            throw new ArgumentException("Recipient email is invalid.");
        }

        var invoice = await _invoiceRepository.GetByIdAsync(
            tenantId,
            companyId,
            request.AccountingBookId,
            invoiceId,
            cancellationToken);

        if (invoice is null)
            throw new KeyNotFoundException("Vendor invoice was not found.");

        if (invoice.ApprovalStatus != MaintenanceVendorInvoiceApprovalStatus.Approved)
            throw new InvalidOperationException(
                "Only approved vendor invoices can be emailed.");

        var invoiceDto = Map(invoice);

        var pdfGenerator = new MaintenanceVendorInvoicePdfGenerator();
        var pdf = pdfGenerator.Generate(invoiceDto);

        var message = string.IsNullOrWhiteSpace(request.Message)
            ? "Please find the approved maintenance vendor invoice attached."
            : System.Net.WebUtility.HtmlEncode(request.Message);

        var body = $"""
        <h2>Maintenance Vendor Invoice</h2>
        <p>{message}</p>
        <p><strong>Invoice:</strong> {System.Net.WebUtility.HtmlEncode(invoice.InvoiceNumber)}</p>
        <p><strong>Amount:</strong> {invoice.Amount:N2} {System.Net.WebUtility.HtmlEncode(invoice.CurrencyCode)}</p>
        <p>Please find the invoice PDF attached.</p>
        """;

        var subject = $"Maintenance Invoice {invoice.InvoiceNumber}";

        var attachments = new[]
        {
        new EmailAttachment(
            $"maintenance-invoice-{invoice.InvoiceNumber}.pdf",
            pdf,
            "application/pdf")
    };

        try
        {
            await _emailSender.SendAsync(
                request.RecipientEmail,
                subject,
                body,
                true,
                cancellationToken,
                attachments);

            var history = new FixedAssetMaintenanceVendorInvoiceEmailHistory(
                tenantId,
                companyId,
                request.AccountingBookId,
                invoiceId,
                request.RecipientEmail,
                subject,
                userId,
                true);

            await _unitOfWork.ExecuteInTransactionAsync(async ct =>
            {
                await _emailHistoryRepository.AddAsync(history, ct);
                await _emailHistoryRepository.SaveChangesAsync(ct);
                return history;
            }, cancellationToken);
        }
        catch (Exception ex)
        {
            var errorMessage = ex.Message.Length > 2000
                ? ex.Message[..2000]
                : ex.Message;

            var history = new FixedAssetMaintenanceVendorInvoiceEmailHistory(
                tenantId,
                companyId,
                request.AccountingBookId,
                invoiceId,
                request.RecipientEmail,
                subject,
                userId,
                false,
                errorMessage);

            await _unitOfWork.ExecuteInTransactionAsync(async ct =>
            {
                await _emailHistoryRepository.AddAsync(history, ct);
                await _emailHistoryRepository.SaveChangesAsync(ct);
                return history;
            }, cancellationToken);

            throw;
        }
    }

    public async Task<IReadOnlyList<MaintenanceVendorInvoiceEmailHistoryDto>>
    GetEmailHistoryAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid invoiceId,
        CancellationToken cancellationToken = default)
    {
        var invoice = await _invoiceRepository.GetByIdAsync(
            tenantId,
            companyId,
            accountingBookId,
            invoiceId,
            cancellationToken);

        if (invoice is null)
            throw new KeyNotFoundException("Vendor invoice was not found.");

        var history = await _emailHistoryRepository.GetByInvoiceAsync(
            tenantId,
            companyId,
            accountingBookId,
            invoiceId,
            cancellationToken);

        return history.Select(x => new MaintenanceVendorInvoiceEmailHistoryDto
        {
            Id = x.Id,
            InvoiceId = x.InvoiceId,
            RecipientEmail = x.RecipientEmail,
            Subject = x.Subject,
            SentByUserId = x.SentByUserId,
            SentAtUtc = x.SentAtUtc,
            IsSuccessful = x.IsSuccessful,
            ErrorMessage = x.ErrorMessage
        }).ToList();
    }

    private static MaintenanceVendorInvoiceDto Map(
    FixedAssetMaintenanceVendorInvoice invoice)
    {
        return new MaintenanceVendorInvoiceDto(
            invoice.Id,
            invoice.VendorId,
            invoice.WorkOrderId,
            invoice.InvoiceNumber,
            invoice.InvoiceDate,
            invoice.DueDate,
            invoice.Amount,
            invoice.PaidAmount,
            invoice.OutstandingAmount,
            invoice.IsPaid,
            invoice.CurrencyCode,
            invoice.Notes,
            invoice.ApprovalStatus,
            invoice.SubmittedByUserId,
            invoice.SubmittedAtUtc,
            invoice.ApprovedByUserId,
            invoice.ApprovedAtUtc,
            invoice.RejectedByUserId,
            invoice.RejectedAtUtc,
            invoice.RejectionReason,
            invoice.CreatedAtUtc,
            invoice.UpdatedAtUtc);
    }
}
