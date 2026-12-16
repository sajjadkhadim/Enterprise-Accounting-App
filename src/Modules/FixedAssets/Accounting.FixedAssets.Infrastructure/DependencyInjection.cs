
using Accounting.FixedAssets.Application.Assets.Interfaces;
using Accounting.FixedAssets.Application.Assets.Services;
using Accounting.FixedAssets.Application.Budgets.Interfaces;
using Accounting.FixedAssets.Application.Capitalization.DTOs;
using Accounting.FixedAssets.Application.Capitalization.Interfaces;
using Accounting.FixedAssets.Application.Disposal.Interfaces;
using Accounting.FixedAssets.Application.Insurance.Interfaces;
using Accounting.FixedAssets.Application.Periods.Interfaces;
using Accounting.FixedAssets.Application.Reconciliation.Interfaces;
using Accounting.FixedAssets.Domain.Assets.Interfaces;
using Accounting.FixedAssets.Domain.Capitalization.Interfaces;
using Accounting.FixedAssets.Domain.Categories.Interfaces;
using Accounting.FixedAssets.Domain.Depreciation.Interfaces;
using Accounting.FixedAssets.Domain.Disposal.Interfaces;
using Accounting.FixedAssets.Domain.Impairment.Interfaces;
using Accounting.FixedAssets.Domain.Insurance.Interfaces;
using Accounting.FixedAssets.Domain.Inventory.Interfaces;
using Accounting.FixedAssets.Domain.Leases.Interfaces;
using Accounting.FixedAssets.Domain.Maintenance.Interfaces;
using Accounting.FixedAssets.Domain.PhysicalVerification.Interfaces;
using Accounting.FixedAssets.Domain.Reconciliation.Interfaces;
using Accounting.FixedAssets.Domain.Retirement.Interfaces;
using Accounting.FixedAssets.Domain.Revaluations.Interfaces;
using Accounting.FixedAssets.Domain.Transfers.Interfaces;
using Accounting.FixedAssets.Infrastructure.Assets.Repositories;
using Accounting.FixedAssets.Infrastructure.BackgroundJobs;
using Accounting.FixedAssets.Infrastructure.Capitalization.Repositories;
using Accounting.FixedAssets.Infrastructure.Capitalization.Services;
using Accounting.FixedAssets.Infrastructure.Categories.Repositories;
using Accounting.FixedAssets.Infrastructure.Configurations;
using Accounting.FixedAssets.Infrastructure.Depreciation.Repositories;
using Accounting.FixedAssets.Infrastructure.Disposal.Repositories;
using Accounting.FixedAssets.Infrastructure.Disposal.Validators;
using Accounting.FixedAssets.Infrastructure.Impairment.Repositories;
using Accounting.FixedAssets.Infrastructure.Insurance.Repositories;
using Accounting.FixedAssets.Infrastructure.Insurance.Services;
using Accounting.FixedAssets.Infrastructure.Inventory.Repositories;
using Accounting.FixedAssets.Infrastructure.Leases.Repositories;
using Accounting.FixedAssets.Infrastructure.Maintenance.Repositories;
using Accounting.FixedAssets.Infrastructure.Maintenance.Services;
using Accounting.FixedAssets.Infrastructure.Persistence.Reconciliation.Repositories;
using Accounting.FixedAssets.Infrastructure.PhysicalVerification.Repositories;
using Accounting.FixedAssets.Infrastructure.Repositories;
using Accounting.FixedAssets.Infrastructure.Retirement.Repositories;
using Accounting.FixedAssets.Infrastructure.Revaluations.Repositories;
using Accounting.FixedAssets.Infrastructure.Transfers.Repositories;
using Accounting.Infrastructure.Persistence.Configurations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Accounting.FixedAssets.Infrastructure.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddFixedAssetsInfrastructure(
        this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IAppDbContextModelConfiguration, FixedAssetsModelConfiguration>();

        services.AddScoped<IFixedAssetCategoryRepository, FixedAssetCategoryRepository>();
        services.AddScoped<IFixedAssetRepository, FixedAssetRepository>();
        services.AddScoped<IFixedAssetDepreciationRepository, FixedAssetDepreciationRepository>();
        services.AddScoped<IFixedAssetDisposalRepository, FixedAssetDisposalRepository>();
        services.AddScoped<IFixedAssetDisposalSettingsRepository, FixedAssetDisposalSettingsRepository>();
        services.AddScoped<IFixedAssetDisposalAccountValidator, FixedAssetDisposalAccountValidator>();
        services.AddScoped<IFixedAssetCategoryMeasurementHistoryRepository, FixedAssetCategoryMeasurementHistoryRepository>();

        services.AddScoped<IFixedAssetTransferRepository, FixedAssetTransferRepository>();
        services.AddScoped<IFixedAssetTransferAccountingBookRepository, FixedAssetTransferAccountingBookRepository>();
        services.AddScoped<IFixedAssetIntercompanySettingsRepository, FixedAssetIntercompanySettingsRepository>();
        services.AddScoped<IFixedAssetTransferAccountRepository, FixedAssetTransferAccountRepository>();
        services.AddScoped<IFixedAssetTransferAuditLogRepository, FixedAssetTransferAuditLogRepository>();
        services.AddScoped<IAssetRevaluationRepository, AssetRevaluationRepository>();
        services.AddScoped<IAssetRevaluationAuditLogRepository, AssetRevaluationAuditLogRepository>();
        services.AddScoped<IAssetRevaluationSettingsRepository, AssetRevaluationSettingsRepository>();

        services.AddScoped<IFixedAssetRegisterRepository, FixedAssetRegisterRepository>();
        services.AddScoped<IFixedAssetDashboardRepository, FixedAssetDashboardRepository>();
        services.AddScoped<IFixedAssetBudgetRepository, FixedAssetBudgetRepository>();
        services.AddScoped<IFixedAssetBudgetVarianceRepository, FixedAssetBudgetVarianceRepository>();
        services.AddScoped<IFixedAssetDepreciationForecastRepository, FixedAssetDepreciationForecastRepository>();
        services.AddScoped<IFixedAssetPeriodCloseRepository, FixedAssetPeriodCloseRepository>();
        services.AddScoped<IFixedAssetGlReconciliationRepository, FixedAssetGlReconciliationRepository>();
        services.AddScoped<IFixedAssetBalanceHistoryRepository, FixedAssetBalanceHistoryRepository>();
        services.AddScoped<IFixedAssetDepreciationVarianceRepository, FixedAssetDepreciationVarianceRepository>();
        services.AddScoped<IFixedAssetDepreciationVarianceSettingsRepository, FixedAssetDepreciationVarianceSettingsRepository>();
        services.AddScoped<IFixedAssetDepreciationAssumptionsRepository, FixedAssetDepreciationAssumptionsRepository>();

        services.AddScoped<IFixedAssetPhysicalVerificationRepository, FixedAssetPhysicalVerificationRepository>();
        services.AddScoped<IFixedAssetPhysicalVerificationItemRepository, FixedAssetPhysicalVerificationItemRepository>();
        services.AddScoped<IFixedAssetPhysicalVerificationAuditLogRepository, FixedAssetPhysicalVerificationAuditLogRepository>();

        services.AddScoped<IFixedAssetInsurancePolicyRepository, FixedAssetInsurancePolicyRepository>();
        services.AddScoped<IFixedAssetInsuranceCoverageRepository, FixedAssetInsuranceCoverageRepository>();
        services.AddScoped<IFixedAssetInsuranceClaimRepository, FixedAssetInsuranceClaimRepository>();
        services.AddScoped<IFixedAssetInsuranceAuditLogRepository, FixedAssetInsuranceAuditLogRepository>();
        services.AddScoped<IFixedAssetInsurancePremiumPaymentRepository, FixedAssetInsurancePremiumPaymentRepository>();
        services.AddScoped<IFixedAssetInsuranceSettingsRepository, FixedAssetInsuranceSettingsRepository>();
        services.AddScoped<IFixedAssetInsuranceRenewalHistoryRepository, FixedAssetInsuranceRenewalHistoryRepository>();

        services.AddScoped<IFixedAssetInsuranceNotificationSettingsRepository, FixedAssetInsuranceNotificationSettingsRepository>();
        services.AddScoped<IInsuranceRenewalReminderScheduler, InsuranceRenewalReminderScheduler>();

        services.AddScoped<IFixedAssetMaintenanceScheduleRepository, FixedAssetMaintenanceScheduleRepository>();
        services.AddScoped<IFixedAssetMaintenanceWorkOrderRepository, FixedAssetMaintenanceWorkOrderRepository>();

        services.AddScoped<IFixedAssetMaintenanceNotificationSettingsRepository, FixedAssetMaintenanceNotificationSettingsRepository>();
        services.AddScoped<IFixedAssetMaintenanceNotificationRecipientRepository, FixedAssetMaintenanceNotificationRecipientRepository>();

        services.AddScoped<IFixedAssetMaintenanceVendorRepository, FixedAssetMaintenanceVendorRepository>();
        services.AddScoped<IFixedAssetMaintenanceVendorInvoiceRepository, FixedAssetMaintenanceVendorInvoiceRepository>();
        services.AddScoped<IFixedAssetMaintenanceVendorInvoiceApprovalHistoryRepository, FixedAssetMaintenanceVendorInvoiceApprovalHistoryRepository>();
        services.AddScoped<IFixedAssetMaintenanceVendorInvoicePaymentRepository, FixedAssetMaintenanceVendorInvoicePaymentRepository>();
        services.AddScoped<IFixedAssetMaintenanceVendorInvoiceEmailHistoryRepository, FixedAssetMaintenanceVendorInvoiceEmailHistoryRepository>();

        services.AddScoped<IFixedAssetRetirementRepository, FixedAssetRetirementRepository>();
        services.AddScoped<IFixedAssetRetirementHistoryRepository, FixedAssetRetirementHistoryRepository>();

        services.AddScoped<IFixedAssetImpairmentRepository, FixedAssetImpairmentRepository>();
        services.AddScoped<IFixedAssetImpairmentHistoryRepository, FixedAssetImpairmentHistoryRepository>();
        services.AddScoped<IFixedAssetImpairmentAccountsRepository, FixedAssetImpairmentAccountsRepository>();

        services.AddScoped<IFixedAssetLeaseRepository, FixedAssetLeaseRepository>();
        services.AddScoped<ILeasePaymentScheduleRepository, LeasePaymentScheduleRepository>();
        services.AddScoped<ILeaseLiabilityTransactionRepository, LeaseLiabilityTransactionRepository>();
        services.AddScoped<IFixedAssetLeaseModificationRepository, FixedAssetLeaseModificationRepository>();
        services.AddScoped<IFixedAssetLeaseHistoryRepository, FixedAssetLeaseHistoryRepository>();
        services.AddScoped<ILeasePaymentTransactionRepository, LeasePaymentTransactionRepository>();

        services.AddScoped<IFixedAssetBarcodeRepository, FixedAssetBarcodeRepository>();
        services.AddScoped<IFixedAssetBarcodeScanRepository, FixedAssetBarcodeScanRepository>();

        services.AddScoped<IFixedAssetCipProjectRepository, FixedAssetCipProjectRepository>();
        services.AddScoped<IFixedAssetCipCostRepository, FixedAssetCipCostRepository>();
        services.AddScoped<IFixedAssetCipCapitalizationApprovalRepository, FixedAssetCipCapitalizationApprovalRepository>();
        services.AddScoped<IFixedAssetCipPeriodCloseRepository, FixedAssetCipPeriodCloseRepository>();
        services.AddScoped<IFixedAssetCipPeriodCloseAuditRepository, FixedAssetCipPeriodCloseAuditRepository>();
        services.AddScoped<IFixedAssetCipPeriodReopeningRequestRepository, FixedAssetCipPeriodReopeningRequestRepository>();
        services.AddScoped<IFixedAssetCipBudgetAlertRepository, FixedAssetCipBudgetAlertRepository>();
        services.AddScoped<IFixedAssetCipBudgetNotificationSettingsRepository, FixedAssetCipBudgetNotificationSettingsRepository>();
        services.AddScoped<IFixedAssetCipBudgetForecastSnapshotRepository, FixedAssetCipBudgetForecastSnapshotRepository>();
        services.AddScoped<IFixedAssetCipProjectDocumentRepository, FixedAssetCipProjectDocumentRepository>();

        services.Configure<DocumentStorageOptions>(configuration.GetSection(DocumentStorageOptions.SectionName));

        services.AddScoped<IDocumentStorageService, LocalDocumentStorageService>();

        services.AddScoped<IFixedAssetCipProjectDocumentVersionRepository, FixedAssetCipProjectDocumentVersionRepository>();

        services.AddHostedService<InsuranceRenewalReminderBackgroundService>();
        services.AddHostedService<MaintenanceOverdueBackgroundService>();

        return services;
    }
}
