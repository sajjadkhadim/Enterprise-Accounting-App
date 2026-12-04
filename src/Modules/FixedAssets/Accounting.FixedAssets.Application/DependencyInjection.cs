using Accounting.FixedAssets.Application.Assets.Services;
using Accounting.FixedAssets.Application.Categories.Services;
using Accounting.FixedAssets.Application.Depreciation.Services;
using Accounting.FixedAssets.Application.Disposal.Services;
using Accounting.FixedAssets.Application.Revaluations.Interfaces;
using Accounting.FixedAssets.Application.Revaluations.Services;
using Accounting.FixedAssets.Application.Transfers.Services;
using Accounting.FixedAssets.Infrastructure.Revaluations.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Accounting.FixedAssets.Application.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddFixedAssetsApplication(
        this IServiceCollection services)
    {
        // Categories
        services.AddScoped<CreateFixedAssetCategoryService>();
        services.AddScoped<GetFixedAssetCategoryService>();

        // Assets
        services.AddScoped<CreateFixedAssetService>();
        services.AddScoped<GetFixedAssetService>();
        services.AddScoped<CapitalizeFixedAssetService>();

        // Depreciation
        services.AddScoped<CreateFixedAssetDepreciationService>();
        services.AddScoped<GetFixedAssetDepreciationService>();
        services.AddScoped<PostFixedAssetDepreciationService>();
        services.AddScoped<ReverseFixedAssetDepreciationService>();
        services.AddScoped<CalculateFixedAssetDepreciationService>();

        // Disposal
        services.AddScoped<CreateFixedAssetDisposalService>();
        services.AddScoped<GetFixedAssetDisposalService>();

        // Transfers
        services.AddScoped<CreateFixedAssetTransferService>();
        services.AddScoped<GetFixedAssetTransferService>();
        services.AddScoped<SaveFixedAssetIntercompanySettingsService>();
        services.AddScoped<GetFixedAssetIntercompanySettingsService>();
        services.AddScoped<PostFixedAssetTransferService>();
        services.AddScoped<CancelFixedAssetTransferService>();
        services.AddScoped<UpdateFixedAssetTransferService>();
        services.AddScoped<ReverseFixedAssetTransferService>();
        services.AddScoped<GetFixedAssetTransferAuditHistoryService>();
        services.AddScoped<ExportFixedAssetTransferAuditHistoryService>();
        services.AddScoped<SubmitFixedAssetTransferForApprovalService>();
        services.AddScoped<ApproveFixedAssetTransferService>();
        services.AddScoped<RejectFixedAssetTransferService>();

        // Revaluations
        services.AddScoped<CreateAssetRevaluationService>();
        services.AddScoped<ApproveAssetRevaluationService>();
        services.AddScoped<RejectAssetRevaluationService>();
        services.AddScoped<ReviseAssetRevaluationService>();
        services.AddScoped<UpdateAssetRevaluationSettingsService>();
        services.AddScoped<GetAssetRevaluationSettingsService>();
        services.AddScoped<IAssetRevaluationAccountValidator, AssetRevaluationAccountValidator>();
        services.AddScoped<PostAssetRevaluationService>();
        services.AddScoped<SubmitAssetRevaluationJournalForApprovalService>();
        services.AddScoped<ApproveAssetRevaluationJournalService>();
        services.AddScoped<FinalizeAssetRevaluationPostingService>();
        services.AddScoped<SubmitAssetRevaluationForApprovalService>();
        services.AddScoped<GetAssetRevaluationService>();
        services.AddScoped<GetAssetRevaluationAuditHistoryService>();
        services.AddScoped<ExportAssetRevaluationAuditHistoryService>();
        services.AddScoped<ReverseAssetRevaluationService>();
        services.AddScoped<UpdateFixedAssetTransferValuationService>();

        return services;
    }
}