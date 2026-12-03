using Accounting.FixedAssets.Application.Assets.Services;
using Accounting.FixedAssets.Application.Categories.Services;
using Accounting.FixedAssets.Application.Depreciation.Services;
using Accounting.FixedAssets.Application.Disposal.Services;
using Accounting.FixedAssets.Application.Transfers.Services;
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

        return services;
    }
}