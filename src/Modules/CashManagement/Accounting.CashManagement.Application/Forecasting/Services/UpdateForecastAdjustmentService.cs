
using Accounting.Application.Abstractions;
using Accounting.CashManagement.Application.Forecasting.DTOs;
using Accounting.CashManagement.Domain.Forecasting.Interfaces;
using Accounting.Domain.Common.Interfaces;

namespace Accounting.CashManagement.Application.Forecasting.Services;

public sealed class UpdateForecastAdjustmentService
{
    private readonly IForecastAdjustmentRepository _repository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateForecastAdjustmentService(
        IForecastAdjustmentRepository repository,
        ITenantContext tenantContext,
        ICompanyContext companyContext,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
        _unitOfWork = unitOfWork;
    }

    public async Task<ForecastAdjustmentResponse> ExecuteAsync(
        Guid adjustmentId,
        UpdateForecastAdjustmentRequest request,
        CancellationToken cancellationToken = default)
    {
        if (adjustmentId == Guid.Empty)
            throw new ArgumentException(
                "Adjustment ID is required.",
                nameof(adjustmentId));

        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            throw new InvalidOperationException(
                "Tenant and company contexts are required.");

        var tenantId = _tenantContext.TenantId!.Value;
        var companyId = _companyContext.CompanyId!.Value;

        return await _unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var adjustment = await _repository.GetForUpdateAsync(
                    adjustmentId,
                    tenantId,
                    companyId,
                    ct);

                if (adjustment is null)
                    throw new KeyNotFoundException(
                        "Forecast adjustment was not found.");

                var accountingBookIsValid =
                    await _repository.AccountingBookIsValidAsync(
                        tenantId,
                        companyId,
                        adjustment.AccountingBookId,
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
                            adjustment.AccountingBookId,
                            request.BankAccountId.Value,
                            ct);

                    if (!bankAccountIsValid)
                        throw new InvalidOperationException(
                            "The bank account does not belong to the selected accounting book and company.");
                }

                if (!string.Equals(
                    adjustment.Reference,
                    request.Reference?.Trim(),
                    StringComparison.Ordinal))
                {
                    var referenceExists =
                        await _repository.ExistsByReferenceAsync(
                            request.Reference,
                            tenantId,
                            companyId,
                            adjustment.AccountingBookId,
                            ct);

                    if (referenceExists)
                        throw new InvalidOperationException(
                            "A forecast adjustment with this reference already exists.");
                }

                adjustment.UpdateDetails(
                    request.BankAccountId,
                    request.Reference,
                    request.Description,
                    request.AdjustmentType,
                    request.ExpectedDate,
                    request.Amount,
                    request.CurrencyCode);

                await _repository.SaveChangesAsync(ct);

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
