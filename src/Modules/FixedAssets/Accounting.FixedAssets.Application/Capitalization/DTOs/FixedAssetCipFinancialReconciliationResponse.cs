
namespace Accounting.FixedAssets.Application.Capitalization.DTOs;

public sealed record FixedAssetCipFinancialReconciliationResponse(
    Guid ProjectId,
    string ProjectCode,
    string ProjectName,
    string CurrencyCode,
    decimal TotalAccumulatedCost,
    decimal ApprovedCapitalizationAmount,
    decimal CapitalizedFixedAssetCost,
    decimal CipGeneralLedgerBalance,
    decimal CapitalizationJournalDebit,
    decimal CapitalizationJournalCredit,
    decimal CostToApprovalVariance,
    decimal ApprovalToAssetVariance,
    decimal JournalBalanceVariance,
    bool CapitalizationJournalIsPosted,
    bool CipBalanceIsAccountWide,
    bool IsReconciled,
    DateTime GeneratedAtUtc);
