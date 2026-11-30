using Accounting.CashManagement.Application.Forecasting.DTOs;
using Accounting.CashManagement.Domain.Forecasting.Interfaces;
using Accounting.CashManagement.Domain.Forecasting.Enums;
using Accounting.Domain.Common.Interfaces;

namespace Accounting.CashManagement.Application.Forecasting.Services;

public sealed class ForecastAdjustmentListService
{
    private readonly IForecastAdjustmentRepository _repository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public ForecastAdjustmentListService(
        IForecastAdjustmentRepository repository,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _repository = repository;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    public async Task<ForecastAdjustmentListResponse> ExecuteAsync(
        Guid accountingBookId,
        ForecastAdjustmentStatus? status = null,
        DateOnly? expectedDateFrom = null,
        DateOnly? expectedDateTo = null,
        Guid? bankAccountId = null,
        int pageNumber = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID is required.");

        if (bankAccountId == Guid.Empty)
            throw new ArgumentException("Bank account ID cannot be empty.");

        if (pageNumber < 1)
            throw new ArgumentOutOfRangeException(nameof(pageNumber));

        if (pageSize < 1 || pageSize > 200)
            throw new ArgumentOutOfRangeException(
                nameof(pageSize),
                "Page size must be between 1 and 200.");

        if (expectedDateFrom.HasValue &&
            expectedDateTo.HasValue &&
            expectedDateFrom.Value > expectedDateTo.Value)
        {
            throw new ArgumentException(
                "Expected date range is invalid.");
        }

        if (status.HasValue && !Enum.IsDefined(status.Value))
            throw new ArgumentException("Invalid forecast adjustment status.");

        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            throw new UnauthorizedAccessException(
                "Tenant and company contexts are required.");

        var tenantId = _tenantContext.TenantId!.Value;
        var companyId = _companyContext.CompanyId!.Value;

        var items = await _repository.SearchAsync(
            tenantId,
            companyId,
            accountingBookId,
            status,
            expectedDateFrom,
            expectedDateTo,
            bankAccountId,
            pageNumber,
            pageSize,
            cancellationToken);

        var totalCount = await _repository.CountAsync(
            tenantId,
            companyId,
            accountingBookId,
            status,
            expectedDateFrom,
            expectedDateTo,
            bankAccountId,
            cancellationToken);

        var responses = items.Select(x =>
            new ForecastAdjustmentResponse(
                x.Id,
                x.AccountingBookId,
                x.BankAccountId,
                x.Reference,
                x.Description,
                x.AdjustmentType,
                x.Status,
                x.ExpectedDate,
                x.Amount,
                x.CurrencyCode,
                x.CreatedByUserId,
                x.ApprovedByUserId,
                x.CreatedAtUtc,
                x.ApprovedAtUtc))
            .ToList();

        return new ForecastAdjustmentListResponse(
            pageNumber,
            pageSize,
            totalCount,
            (int)Math.Ceiling(totalCount / (double)pageSize),
            responses);
    }
}