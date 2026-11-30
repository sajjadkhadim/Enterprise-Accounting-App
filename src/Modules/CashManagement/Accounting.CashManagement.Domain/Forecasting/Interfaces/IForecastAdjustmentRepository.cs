using Accounting.CashManagement.Domain.Forecasting.Entities;
using Accounting.CashManagement.Domain.Forecasting.Enums;

namespace Accounting.CashManagement.Domain.Forecasting.Interfaces;

public interface IForecastAdjustmentRepository
{
    Task<ForecastAdjustment?> GetByIdAsync(
        Guid adjustmentId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);

    Task<ForecastAdjustment?> GetForUpdateAsync(
        Guid adjustmentId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByReferenceAsync(
        string reference,
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default);


    Task<IReadOnlyList<ForecastAdjustment>> GetApprovedAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        DateOnly asOfDate,
        DateOnly forecastEndDate,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ForecastAdjustment>> SearchAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        ForecastAdjustmentStatus? status = null,
        DateOnly? expectedDateFrom = null,
        DateOnly? expectedDateTo = null,
        Guid? bankAccountId = null,
        int pageNumber = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default);

    Task<int> CountAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        ForecastAdjustmentStatus? status = null,
        DateOnly? expectedDateFrom = null,
        DateOnly? expectedDateTo = null,
        Guid? bankAccountId = null,
        CancellationToken cancellationToken = default);

    Task<bool> AccountingBookIsValidAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        CancellationToken cancellationToken = default);

    Task<bool> BankAccountIsValidAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid bankAccountId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        ForecastAdjustment adjustment,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}