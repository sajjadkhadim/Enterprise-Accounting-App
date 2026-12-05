using Accounting.FixedAssets.Domain.Budgets.Enums;

namespace Accounting.FixedAssets.Application.Budgets.DTOs;

public sealed record FixedAssetBudgetResponse(
    Guid Id,
    string BudgetCode,
    string Name,
    string? Description,
    int FiscalYear,
    DateOnly StartDate,
    DateOnly EndDate,
    string CurrencyCode,
    decimal TotalBudgetAmount,
    FixedAssetBudgetStatus Status,
    Guid CreatedByUserId,
    DateTime CreatedAtUtc,
    Guid? ApprovedByUserId,
    DateTime? ApprovedAtUtc,
    IReadOnlyList<FixedAssetBudgetLineResponse> Lines);

public sealed record FixedAssetBudgetLineResponse(
    Guid Id,
    Guid CategoryId,
    string Description,
    DateOnly ExpectedAcquisitionDate,
    int PlannedQuantity,
    decimal UnitBudgetAmount,
    decimal TotalBudgetAmount);