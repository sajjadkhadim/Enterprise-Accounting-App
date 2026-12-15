
using Accounting.FixedAssets.Domain.Capitalization.Entities;

namespace Accounting.FixedAssets.Application.Capitalization.DTOs;

public record FixedAssetCipProjectResponse(
    Guid Id,
    Guid CompanyId,
    string ProjectCode,
    string ProjectName,
    string CurrencyCode,
    string? Description,
    DateTime StartDateUtc,
    DateTime? ExpectedCompletionDateUtc,
    DateTime? ActualCompletionDateUtc,
    decimal TotalAccumulatedCost,
    string Status)
{
    public static FixedAssetCipProjectResponse FromEntity(
        FixedAssetCipProject project)
    {
        return new FixedAssetCipProjectResponse(
            project.Id,
            project.CompanyId,
            project.ProjectCode,
            project.ProjectName,
            project.CurrencyCode,
            project.Description,
            project.StartDateUtc,
            project.ExpectedCompletionDateUtc,
            project.ActualCompletionDateUtc,
            project.TotalAccumulatedCost,
            project.Status);
    }
}
