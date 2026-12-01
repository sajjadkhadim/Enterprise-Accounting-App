
using Accounting.Application.Abstractions;
using Accounting.CashManagement.Application.Forecasting.DTOs;
using Accounting.CashManagement.Domain.Forecasting.Entities;
using Accounting.CashManagement.Domain.Forecasting.Enums;
using Accounting.CashManagement.Domain.Forecasting.Interfaces;
using Accounting.Domain.Common.Interfaces;

namespace Accounting.CashManagement.Application.Forecasting.Services;

public sealed class CreateForecastAdjustmentService
{
    private readonly IForecastAdjustmentRepository _repository;
    private readonly IForecastAdjustmentAuditLogRepository _auditLogRepository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;
    private readonly IUnitOfWork _unitOfWork;

    public CreateForecastAdjustmentService(
        IForecastAdjustmentRepository repository,
        IForecastAdjustmentAuditLogRepository auditLogRepository,
        ITenantContext tenantContext,
        ICompanyContext companyContext,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _auditLogRepository = auditLogRepository;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
        _unitOfWork = unitOfWork;
    }

    public async Task<ForecastAdjustmentResponse> ExecuteAsync(
        CreateForecastAdjustmentRequest request,
        Guid createdByUserId,
        CancellationToken cancellationToken = default)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            throw new InvalidOperationException(
                "Tenant and company contexts are required.");

        var tenantId = _tenantContext.TenantId!.Value;
        var companyId = _companyContext.CompanyId!.Value;

        if (createdByUserId == Guid.Empty)
            throw new ArgumentException(
                "Creator user ID is required.",
                nameof(createdByUserId));

        return await _unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var accountingBookIsValid =
                    await _repository.AccountingBookIsValidAsync(
                        tenantId,
                        companyId,
                        request.AccountingBookId,
                        ct);

                if (!accountingBookIsValid)
                    throw new InvalidOperationException(
                        "The accounting book does not belong to the current company.");

                if (request.BankAccountId.HasValue)
                {
                    var bankAccountIsValid =
                        await _repository.BankAccountIsValidAsync(
                            tenantId,
                            companyId,
                            request.AccountingBookId,
                            request.BankAccountId.Value,
                            ct);

                    if (!bankAccountIsValid)
                        throw new InvalidOperationException(
                            "The bank account does not belong to the selected accounting book and company.");
                }

                var referenceExists =
                    await _repository.ExistsByReferenceAsync(
                        request.Reference,
                        tenantId,
                        companyId,
                        request.AccountingBookId,
                        ct);

                if (referenceExists)
                    throw new InvalidOperationException(
                        "A forecast adjustment with this reference already exists.");

                var adjustment = new ForecastAdjustment(
                    tenantId,
                    companyId,
                    request.AccountingBookId,
                    request.BankAccountId,
                    request.Reference,
                    request.Description,
                    request.AdjustmentType,
                    request.ExpectedDate,
                    request.Amount,
                    request.CurrencyCode,
                    createdByUserId);

                await _repository.AddAsync(adjustment, ct);
                await _repository.SaveChangesAsync(ct);

                var auditLog = new ForecastAdjustmentAuditLog(
                    tenantId,
                    companyId,
                    adjustment.AccountingBookId,
                    adjustment.Id,
                    adjustment.Reference,
                    "Created",
                    (int)ForecastAdjustmentStatus.Draft,
                    (int)ForecastAdjustmentStatus.Draft,
                    createdByUserId);

                await _auditLogRepository.AddAsync(auditLog, ct);
                await _auditLogRepository.SaveChangesAsync(ct);

                return new ForecastAdjustmentResponse(
                    adjustment.Id,
                    adjustment.AccountingBookId,
                    adjustment.BankAccountId,
                    adjustment.Reference,
                    adjustment.Description,
                    adjustment.AdjustmentType,
                    adjustment.Status,
                    adjustment.ExpectedDate,
                    adjustment.Amount,
                    adjustment.CurrencyCode,
                    adjustment.CreatedByUserId,
                    adjustment.ApprovedByUserId,
                    adjustment.CreatedAtUtc,
                    adjustment.ApprovedAtUtc);
            },
            cancellationToken);
    }
}
