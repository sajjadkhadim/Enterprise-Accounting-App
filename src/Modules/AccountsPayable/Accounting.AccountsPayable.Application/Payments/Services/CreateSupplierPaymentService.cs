using Accounting.AccountsPayable.Application.Payments.DTOs;
using Accounting.AccountsPayable.Domain.Bills.Entities;
using Accounting.AccountsPayable.Domain.Bills.Enums;
using Accounting.AccountsPayable.Domain.Payments.Entities;
using Accounting.AccountsPayable.Domain.Payments.Enums;
using Accounting.AccountsPayable.Domain.Payments.Interfaces;
using Accounting.Application.Abstractions;

namespace Accounting.AccountsPayable.Application.Payments.Services;

public class CreateSupplierPaymentService
{
    private readonly ISupplierPaymentRepository _paymentRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateSupplierPaymentService(
        ISupplierPaymentRepository paymentRepository,
        IUnitOfWork unitOfWork)
    {
        _paymentRepository = paymentRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<SupplierPaymentResponse> ExecuteAsync(
        CreateSupplierPaymentRequest request,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        ValidateRequest(request, tenantId, companyId);

        return await _unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var supplierExists =
                    await _paymentRepository.SupplierExistsAsync(
                        request.SupplierId,
                        tenantId,
                        companyId,
                        ct);

                if (!supplierExists)
                    throw new ArgumentException(
                        "Supplier does not exist or is inactive.");

                var bankAccountValid =
                    await _paymentRepository.BankAccountIsValidAsync(
                        request.BankAccountId,
                        tenantId,
                        request.AccountingBookId,
                        ct);

                if (!bankAccountValid)
                    throw new ArgumentException(
                        "Bank/cash account is invalid for this accounting book.");

                var numberExists =
                    await _paymentRepository.ExistsByNumberAsync(
                        tenantId,
                        companyId,
                        request.AccountingBookId,
                        request.PaymentNumber.Trim(),
                        ct);

                if (numberExists)
                    throw new InvalidOperationException(
                        "Payment number already exists.");

                var billIds = request.Allocations
                    .Select(x => x.SupplierBillId)
                    .Distinct()
                    .ToList();

                if (billIds.Count != request.Allocations.Count)
                    throw new ArgumentException(
                        "A bill cannot appear more than once in a payment.");

                foreach (var allocation in request.Allocations)
                {
                    if (allocation.SupplierBillId == Guid.Empty ||
                        allocation.Amount <= 0)
                        throw new ArgumentException(
                            "Every allocation requires a bill and a positive amount.");

                    var billIsValid =
                        await _paymentRepository.BillIsValidForPaymentAsync(
                            allocation.SupplierBillId,
                            tenantId,
                            companyId,
                            request.AccountingBookId,
                            request.SupplierId,
                            request.CurrencyCode.Trim().ToUpperInvariant(),
                            ct);

                    if (!billIsValid)
                        throw new InvalidOperationException(
                            "Bill must be posted and belong to the selected supplier, company, accounting book and currency.");

                    var outstanding =
                        await _paymentRepository.GetBillOutstandingBalanceAsync(
                            allocation.SupplierBillId,
                            tenantId,
                            companyId,
                            ct);

                    if (allocation.Amount > outstanding)
                        throw new InvalidOperationException(
                            $"Allocation exceeds the outstanding balance for bill {allocation.SupplierBillId}.");
                }

                var payment = new SupplierPayment(
                    tenantId,
                    companyId,
                    request.AccountingBookId,
                    request.SupplierId,
                    request.PaymentNumber,
                    request.PaymentDate,
                    request.CurrencyCode,
                    request.BankAccountId,
                    (SupplierPaymentMethod)request.PaymentMethod);

                foreach (var allocation in request.Allocations)
                {
                    payment.AddAllocation(
                        allocation.SupplierBillId,
                        allocation.Amount);
                }

                await _paymentRepository.AddAsync(payment, ct);
                await _paymentRepository.SaveChangesAsync(ct);

                return SupplierPaymentResponse.FromEntity(payment);
            },
            cancellationToken);
    }

    private static void ValidateRequest(
        CreateSupplierPaymentRequest request,
        Guid tenantId,
        Guid companyId)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (tenantId == Guid.Empty)
            throw new ArgumentException("Tenant context is required.");

        if (companyId == Guid.Empty)
            throw new ArgumentException("Company context is required.");

        if (request.AccountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book is required.");

        if (request.SupplierId == Guid.Empty)
            throw new ArgumentException("Supplier is required.");

        if (request.BankAccountId == Guid.Empty)
            throw new ArgumentException("Bank/cash account is required.");

        if (!Enum.IsDefined(
                typeof(SupplierPaymentMethod),
                request.PaymentMethod))
            throw new ArgumentException("Invalid payment method.");

        if (string.IsNullOrWhiteSpace(request.PaymentNumber))
            throw new ArgumentException("Payment number is required.");

        if (request.PaymentNumber.Trim().Length > 50)
            throw new ArgumentException(
                "Payment number cannot exceed 50 characters.");

        if (string.IsNullOrWhiteSpace(request.CurrencyCode) ||
            request.CurrencyCode.Trim().Length != 3)
            throw new ArgumentException("A valid currency code is required.");

        if (request.Allocations is null || request.Allocations.Count == 0)
            throw new ArgumentException(
                "At least one bill allocation is required.");

        if (request.Allocations.Any(x =>
                x.SupplierBillId == Guid.Empty ||
                x.Amount <= 0 ||
                decimal.Round(x.Amount, 2) != x.Amount))
            throw new ArgumentException(
                "Allocations must have a valid bill ID and positive amount with at most two decimal places.");
    }
}