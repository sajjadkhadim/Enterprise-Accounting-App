using Accounting.FixedAssets.Application.Assets.Interfaces;
using Accounting.FixedAssets.Application.Assets.Services;
using Accounting.FixedAssets.Application.Budgets.Services;
using Accounting.FixedAssets.Application.Capitalization.Interfaces;
using Accounting.FixedAssets.Application.Capitalization.Services;
using Accounting.FixedAssets.Application.Categories.Services;
using Accounting.FixedAssets.Application.Depreciation.Services;
using Accounting.FixedAssets.Application.Disposal.Services;
using Accounting.FixedAssets.Application.Impairment.Interfaces;
using Accounting.FixedAssets.Application.Impairment.Services;
using Accounting.FixedAssets.Application.Insurance.Interfaces;
using Accounting.FixedAssets.Application.Insurance.Services;
using Accounting.FixedAssets.Application.Inventory.Services;
using Accounting.FixedAssets.Application.Leases.Services;
using Accounting.FixedAssets.Application.Maintenance.Interfaces;
using Accounting.FixedAssets.Application.Maintenance.Services;
using Accounting.FixedAssets.Application.Periods.Services;
using Accounting.FixedAssets.Application.PhysicalVerification.Services;
using Accounting.FixedAssets.Application.Reconciliation.Services;
using Accounting.FixedAssets.Application.Retirement.Services;
using Accounting.FixedAssets.Application.Revaluations.Interfaces;
using Accounting.FixedAssets.Application.Revaluations.Services;
using Accounting.FixedAssets.Application.Transfers.Services;
using Accounting.FixedAssets.Domain.Leases.Interfaces;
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
        services.AddScoped<ChangeFixedAssetCategoryMeasurementModelService>();

        // Assets
        services.AddScoped<CreateFixedAssetService>();
        services.AddScoped<GetFixedAssetService>();
        services.AddScoped<CapitalizeFixedAssetService>();
        services.AddScoped<ExportFixedAssetRegisterService>();
        services.AddScoped<GetFixedAssetRegisterService>();
        services.AddScoped<ExportFixedAssetRegisterService>();
        services.AddScoped<ExportFixedAssetRegisterPdfService>();
        services.AddScoped<GetFixedAssetDashboardService>();
        services.AddScoped<IFixedAssetAcquisitionService, CreateFixedAssetAcquisitionService>();
        services.AddScoped<PostFixedAssetAcquisitionService>();
        services.AddScoped<GetFixedAssetMovementHistoryService>();

        // Budgets
        services.AddScoped<CreateFixedAssetBudgetService>();
        services.AddScoped<GetFixedAssetBudgetService>();
        services.AddScoped<SubmitFixedAssetBudgetForApprovalService>();
        services.AddScoped<ApproveFixedAssetBudgetService>();
        services.AddScoped<RejectFixedAssetBudgetService>();
        services.AddScoped<ReviseFixedAssetBudgetService>();
        services.AddScoped<CloseFixedAssetBudgetService>();
        services.AddScoped<CancelFixedAssetBudgetService>();
        services.AddScoped<AddFixedAssetBudgetLineService>();
        services.AddScoped<UpdateFixedAssetBudgetLineService>();
        services.AddScoped<DeleteFixedAssetBudgetLineService>();
        services.AddScoped<GetFixedAssetBudgetVarianceService>();
        services.AddScoped<ExportFixedAssetBudgetVarianceService>();
        services.AddScoped<GetFixedAssetDepreciationForecastService>();
        services.AddScoped<ExportFixedAssetDepreciationForecastService>();
        services.AddScoped<ExportFixedAssetDepreciationForecastPdfService>();

        // Capitalization
        services.AddScoped<CreateFixedAssetCipProjectService>();
        services.AddScoped<GetFixedAssetCipProjectsService>();
        services.AddScoped<CreateFixedAssetCipCostService>();
        services.AddScoped<GetFixedAssetCipCostsService>();
        services.AddScoped<CompleteFixedAssetCipProjectService>();
        services.AddScoped<CancelFixedAssetCipProjectService>();
        services.AddScoped<CapitalizeFixedAssetCipProjectService>();
        services.AddScoped<IFixedAssetCipReportingService, FixedAssetCipReportingService>();
        services.AddScoped<RequestFixedAssetCipCapitalizationApprovalService>();
        services.AddScoped<ReviewFixedAssetCipCapitalizationApprovalService>();
        services.AddScoped<GetFixedAssetCipCapitalizationApprovalsService>();
        services.AddScoped<IFixedAssetCipCapitalizationApprovalService, FixedAssetCipCapitalizationApprovalService>();
        services.AddScoped<IFixedAssetCipCapitalizationAuditReportingService, FixedAssetCipCapitalizationAuditReportingService>();
        services.AddScoped<IFixedAssetCipFinancialReconciliationService, FixedAssetCipFinancialReconciliationService>();
        services.AddScoped<IFixedAssetCipReconciliationDashboardService, FixedAssetCipReconciliationDashboardService>();
        services.AddScoped<IFixedAssetCipPeriodCloseValidationService, FixedAssetCipPeriodCloseValidationService>();
        services.AddScoped<IFixedAssetCipPeriodCloseService, CloseFixedAssetCipPeriodService>();
        services.AddScoped<IFixedAssetCipPeriodCloseAuditService, FixedAssetCipPeriodCloseAuditService>();
        services.AddScoped<IFixedAssetCipPeriodReopeningService, FixedAssetCipPeriodReopeningService>();
        services.AddScoped<IFixedAssetCipPeriodRecloseService, RecloseFixedAssetCipPeriodService>();
        services.AddScoped<IFixedAssetCipPeriodCloseReportingService, FixedAssetCipPeriodCloseReportingService>();
        services.AddScoped<ExportFixedAssetCipPeriodClosePdfService>();
        services.AddScoped<ExportFixedAssetCipPeriodCloseExcelService>();
        services.AddScoped<IFixedAssetCipPeriodCloseDashboardService, FixedAssetCipPeriodCloseDashboardService>();
        services.AddScoped<ExportFixedAssetCipPeriodCloseDashboardPdfService>();
        services.AddScoped<ExportFixedAssetCipPeriodCloseDashboardExcelService>();
        services.AddScoped<IFixedAssetCipProjectBudgetService, FixedAssetCipProjectBudgetService>();
        services.AddScoped<IFixedAssetCipBudgetDashboardService, FixedAssetCipBudgetDashboardService>();
        services.AddScoped<IFixedAssetCipBudgetAlertService, FixedAssetCipBudgetAlertService>();
        services.AddScoped<IFixedAssetCipBudgetAlertDashboardService, FixedAssetCipBudgetAlertDashboardService>();
        services.AddScoped<ExportFixedAssetCipBudgetAlertDashboardPdfService>();
        services.AddScoped<ExportFixedAssetCipBudgetAlertDashboardExcelService>();
        services.AddScoped<IFixedAssetCipBudgetAlertEscalationService, FixedAssetCipBudgetAlertEscalationService>();
        services.AddScoped<IFixedAssetCipBudgetNotificationSettingsService, FixedAssetCipBudgetNotificationSettingsService>();
        services.AddScoped<IFixedAssetCipBudgetAlertNotificationHistoryService, FixedAssetCipBudgetAlertNotificationHistoryService>();
        services.AddScoped<IFixedAssetCipBudgetAlertNotificationDashboardService, FixedAssetCipBudgetAlertNotificationDashboardService>();
        services.AddScoped<ExportFixedAssetCipBudgetAlertNotificationDashboardPdfService>();
        services.AddScoped<ExportFixedAssetCipBudgetAlertNotificationDashboardExcelService>();
        services.AddScoped<IFixedAssetCipBudgetForecastService, FixedAssetCipBudgetForecastService>();
        services.AddScoped<IFixedAssetCipBudgetForecastDashboardService, FixedAssetCipBudgetForecastDashboardService>();
        services.AddScoped<ExportFixedAssetCipBudgetForecastDashboardPdfService>();
        services.AddScoped<ExportFixedAssetCipBudgetForecastDashboardExcelService>();
        services.AddScoped<IFixedAssetCipBudgetForecastAccuracyService, FixedAssetCipBudgetForecastAccuracyService>();
        services.AddScoped<IFixedAssetCipBudgetForecastAccuracyDashboardService, FixedAssetCipBudgetForecastAccuracyDashboardService>();
        services.AddScoped<ExportFixedAssetCipBudgetForecastAccuracyDashboardPdfService>();
        services.AddScoped<ExportFixedAssetCipBudgetForecastAccuracyDashboardExcelService>();
        services.AddScoped<IFixedAssetCipBudgetForecastTrendService, FixedAssetCipBudgetForecastTrendService>();
        services.AddScoped<IFixedAssetCipBudgetForecastRiskService, FixedAssetCipBudgetForecastRiskService>();
        services.AddScoped<IFixedAssetCipBudgetForecastRiskDashboardService, FixedAssetCipBudgetForecastRiskDashboardService>();
        services.AddScoped<ExportFixedAssetCipBudgetForecastRiskDashboardPdfService>();
        services.AddScoped<ExportFixedAssetCipBudgetForecastRiskDashboardExcelService>();
        services.AddScoped<IFixedAssetCipPortfolioDashboardService, FixedAssetCipPortfolioDashboardService>();
        services.AddScoped<ExportFixedAssetCipPortfolioDashboardPdfService>();
        services.AddScoped<ExportFixedAssetCipPortfolioDashboardExcelService>();
        services.AddScoped<IFixedAssetCipProjectDocumentService, FixedAssetCipProjectDocumentService>();


        // Depreciation
        services.AddScoped<CreateFixedAssetDepreciationService>();
        services.AddScoped<GetFixedAssetDepreciationService>();
        services.AddScoped<PostFixedAssetDepreciationService>();
        services.AddScoped<ReverseFixedAssetDepreciationService>();
        services.AddScoped<CalculateFixedAssetDepreciationService>();
        services.AddScoped<FixedAssetDepreciationCalculator>();
        services.AddScoped<ForecastFixedAssetDepreciationService>();
        services.AddScoped<GetFixedAssetDepreciationVarianceService>();
        services.AddScoped<ExportFixedAssetDepreciationVarianceService>();
        services.AddScoped<ExportFixedAssetDepreciationVariancePdfService>();
        services.AddScoped<UpdateFixedAssetDepreciationVarianceSettingsService>();
        services.AddScoped<GetFixedAssetDepreciationVarianceSettingsService>();
        services.AddScoped<UpdateFixedAssetDepreciationAssumptionsService>();

        // Disposal
        services.AddScoped<CreateFixedAssetDisposalService>();
        services.AddScoped<GetFixedAssetDisposalService>();
        services.AddScoped<SaveFixedAssetDisposalSettingsService>();
        services.AddScoped<GetFixedAssetDisposalSettingsService>();
        services.AddScoped<CreateFixedAssetDisposalJournalService>();
        services.AddScoped<PostFixedAssetDisposalService>();
        services.AddScoped<ListFixedAssetDisposalsService>();
        services.AddScoped<SubmitFixedAssetDisposalService>();
        services.AddScoped<ApproveFixedAssetDisposalService>();
        services.AddScoped<RejectFixedAssetDisposalService>();
        services.AddScoped<CancelFixedAssetDisposalService>();
        services.AddScoped<GetFixedAssetDisposalReportService>();
        services.AddScoped<ExportFixedAssetDisposalsExcelService>();
        services.AddScoped<ExportFixedAssetDisposalsPdfService>();

        // Impairment
        services.AddScoped<CreateFixedAssetImpairmentService>();
        services.AddScoped<GetFixedAssetImpairmentService>();
        services.AddScoped<ListFixedAssetImpairmentsService>();
        services.AddScoped<SubmitFixedAssetImpairmentService>();
        services.AddScoped<ApproveFixedAssetImpairmentService>();
        services.AddScoped<RejectFixedAssetImpairmentService>();
        services.AddScoped<CancelFixedAssetImpairmentService>();
        services.AddScoped<RecordFixedAssetImpairmentHistoryService>();
        services.AddScoped<GetFixedAssetImpairmentHistoryService>();
        services.AddScoped<ConfigureFixedAssetImpairmentAccountsService>();
        services.AddScoped<ValidateFixedAssetImpairmentAccountsService>();
        services.AddScoped<CreateFixedAssetImpairmentJournalService>();
        services.AddScoped<FixedAssetImpairmentReversalCalculator>();
        services.AddScoped<IHypotheticalCarryingAmountService, CalculateHypotheticalCarryingAmountService>();
        services.AddScoped<PostFixedAssetImpairmentService>();

        // Insurance
        services.AddScoped<CreateInsurancePolicyService>();
        services.AddScoped<ActivateInsurancePolicyService>();
        services.AddScoped<AddInsuranceAssetCoverageService>();
        services.AddScoped<RemoveInsuranceAssetCoverageService>();
        services.AddScoped<CreateInsuranceClaimService>();
        services.AddScoped<SubmitInsuranceClaimService>();
        services.AddScoped<StartInsuranceClaimReviewService>();
        services.AddScoped<ApproveInsuranceClaimService>();
        services.AddScoped<RejectInsuranceClaimService>();
        services.AddScoped<SettleInsuranceClaimService>();
        services.AddScoped<RecordInsurancePremiumPaymentService>();
        services.AddScoped<CancelInsurancePolicyService>();
        services.AddScoped<ExpireInsurancePoliciesService>();
        services.AddScoped<UpdateInsuranceAssetCoverageService>();
        services.AddScoped<RenewInsurancePolicyService>();
        services.AddScoped<GetInsuranceExpiryReportService>();
        services.AddScoped<GetInsurancePolicyStatusReportService>();
        services.AddScoped<GetInsuranceCoverageReportService>();
        services.AddScoped<ConfigureInsuranceSettingsService>();
        services.AddScoped<GetInsurancePremiumExpenseReportService>();
        services.AddScoped<GetInsuranceClaimsReportService>();
        services.AddScoped<GetInsurancePolicyRenewalHistoryService>();
        services.AddScoped<IInsuranceNotificationSettingsService, InsuranceNotificationSettingsService>();
        services.AddScoped<IInsuranceRenewalReminderService, InsuranceRenewalReminderService>();

        // Inventory
        services.AddScoped<CreateFixedAssetBarcodeService>();
        services.AddScoped<GetFixedAssetBarcodesService>();
        services.AddScoped<DeactivateFixedAssetBarcodeService>();
        services.AddScoped<GenerateFixedAssetBarcodeImageService>();
        services.AddScoped<GenerateFixedAssetBarcodeLabelService>();
        services.AddScoped<ScanFixedAssetBarcodeService>();
        services.AddScoped<GetFixedAssetBarcodeScanHistoryService>();

        // Leases
        services.AddScoped<ILeaseDiscountingCalculator, LeaseDiscountingCalculator>();
        services.AddScoped<ILeasePaymentScheduleGenerator, LeasePaymentScheduleGenerator>();
        services.AddScoped<CalculateLeaseInitialMeasurementService>();
        services.AddScoped<GenerateLeasePaymentScheduleService>();
        services.AddScoped<RecordLeaseHistoryService>();
        services.AddScoped<CreateFixedAssetLeaseService>();
        services.AddScoped<ApproveFixedAssetLeaseService>();
        services.AddScoped<ActivateFixedAssetLeaseService>();
        services.AddScoped<GetLeasePaymentSchedulesService>();
        services.AddScoped<RecordLeasePaymentService>();
        services.AddScoped<GetLeasePaymentTransactionsService>();
        services.AddScoped<ApproveLeasePaymentService>();
        services.AddScoped<PostLeasePaymentService>();
        services.AddScoped<SubmitFixedAssetLeaseService>();

        // Maintenance   
        services.AddScoped<IFixedAssetMaintenanceService, FixedAssetMaintenanceService>();
        services.AddScoped<IFixedAssetMaintenanceNotificationSettingsService, FixedAssetMaintenanceNotificationSettingsService>();
        services.AddScoped<IFixedAssetMaintenanceNotificationRecipientService, FixedAssetMaintenanceNotificationRecipientService>();
        services.AddScoped<IFixedAssetMaintenanceReminderService, FixedAssetMaintenanceReminderService>();

        services.AddScoped<IFixedAssetMaintenanceVendorService, FixedAssetMaintenanceVendorService>();
        services.AddScoped<IFixedAssetMaintenanceVendorInvoiceService, FixedAssetMaintenanceVendorInvoiceService>();

        // Periods
        services.AddScoped<GetFixedAssetPeriodCloseReadinessService>();

        // PhysicalVerification
        services.AddScoped<CreateFixedAssetPhysicalVerificationService>();
        services.AddScoped<StartFixedAssetPhysicalVerificationService>();
        services.AddScoped<RecordFixedAssetPhysicalVerificationService>();
        services.AddScoped<SubmitFixedAssetPhysicalVerificationForReviewService>();
        services.AddScoped<CompleteFixedAssetPhysicalVerificationService>();
        services.AddScoped<GetFixedAssetPhysicalVerificationAuditHistoryService>();
        services.AddScoped<GetFixedAssetPhysicalVerificationReportService>();

        // Reconciliation
        services.AddScoped<GetFixedAssetGlReconciliationService>();
        services.AddScoped<RecordFixedAssetBalanceHistoryService>();
        services.AddScoped<RecordFixedAssetOpeningBalanceService>();
        services.AddScoped<CorrectFixedAssetOpeningBalanceHistoryService>();

        // Retirement
        services.AddScoped<CreateFixedAssetRetirementService>();
        services.AddScoped<GetFixedAssetRetirementService>();
        services.AddScoped<ListFixedAssetRetirementsService>();
        services.AddScoped<UpdateFixedAssetRetirementService>();
        services.AddScoped<SubmitFixedAssetRetirementService>();
        services.AddScoped<ApproveFixedAssetRetirementService>();
        services.AddScoped<RejectFixedAssetRetirementService>();
        services.AddScoped<CancelFixedAssetRetirementService>();
        services.AddScoped<CompleteFixedAssetRetirementService>();
        services.AddScoped<GetFixedAssetRetirementReportService>();
        services.AddScoped<ExportFixedAssetRetirementReportToExcelService>();
        services.AddScoped<ExportFixedAssetRetirementReportToPdfService>();
        services.AddScoped<RecordFixedAssetRetirementHistoryService>();
        services.AddScoped<GetFixedAssetRetirementHistoryService>();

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