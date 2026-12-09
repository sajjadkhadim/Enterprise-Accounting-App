
using Accounting.Application.Abstractions;
using Accounting.FixedAssets.Domain.Insurance.Entities;
using Accounting.FixedAssets.Domain.Insurance.Enums;
using Accounting.FixedAssets.Domain.Insurance.Interfaces;

namespace Accounting.FixedAssets.Application.Insurance.Services;

public sealed class RecordInsurancePremiumPaymentService
{
    private readonly IFixedAssetInsurancePolicyRepository _policyRepository;
    private readonly IFixedAssetInsurancePremiumPaymentRepository _paymentRepository;
    private readonly IFixedAssetInsuranceAuditLogRepository _auditRepository;
    private readonly IUnitOfWork _unitOfWork;

    public RecordInsurancePremiumPaymentService(
        IFixedAssetInsurancePolicyRepository policyRepository,
        IFixedAssetInsurancePremiumPaymentRepository paymentRepository,
        IFixedAssetInsuranceAuditLogRepository auditRepository,
        IUnitOfWork unitOfWork)
    {
        _policyRepository = policyRepository;
        _paymentRepository = paymentRepository;
        _auditRepository = auditRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid policyId,
        Guid userId,
        DateOnly paymentDate,
        decimal amount,
        string currencyCode,
        string? paymentReference = null,
        string? notes = null,
        CancellationToken cancellationToken = default)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("User ID is required.");

        return await _unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var policy = await _policyRepository.GetForUpdateAsync(
                    tenantId, companyId, accountingBookId, policyId, ct);

                if (policy is null)
                    throw new InvalidOperationException("Insurance policy was not found.");

                if (policy.Status != InsurancePolicyStatus.Active)
                    throw new InvalidOperationException(
                        "Premium payments can only be recorded for active policies.");

                var normalizedCurrency = currencyCode.Trim().ToUpperInvariant();

                if (normalizedCurrency != policy.CurrencyCode)
                    throw new InvalidOperationException(
                        "Payment currency must match the insurance policy currency.");

                if (paymentDate < policy.PolicyStartDate ||
                    paymentDate > policy.PolicyEndDate)
                    throw new InvalidOperationException(
                        "Payment date must fall within the policy period.");

                var payment = new FixedAssetInsurancePremiumPayment(
                    tenantId,
                    companyId,
                    accountingBookId,
                    policyId,
                    paymentDate,
                    amount,
                    normalizedCurrency,
                    paymentReference,
                    notes);

                await _paymentRepository.AddAsync(payment, ct);

                await _auditRepository.AddAsync(
                    new FixedAssetInsuranceAuditLog(
                        tenantId,
                        companyId,
                        accountingBookId,
                        policyId,
                        null,
                        null,
                        InsuranceAuditAction.PremiumPaymentRecorded,
                        null,
                        amount.ToString("0.00"),
                        $"Premium payment of {amount:0.00} {normalizedCurrency} recorded for policy {policy.PolicyNumber}.",
                        userId),
                    ct);

                await _paymentRepository.SaveChangesAsync(ct);

                return payment.Id;
            },
            cancellationToken);
    }
}
