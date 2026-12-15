
namespace Accounting.FixedAssets.Application.Capitalization.DTOs;

public sealed record FixedAssetCipPeriodCloseValidationResponse(
    Guid AccountingBookId,
    Guid FiscalPeriodId,
    int TotalProjects,
    int OpenProjects,
    int CompletedProjects,
    int PendingApprovalProjects,
    int ApprovedAwaitingCapitalizationProjects,
    int UnpostedCapitalizationJournals,
    int ReconciledProjects,
    int UnreconciledCapitalizedProjects,
    bool IsReadyToClose,
    IReadOnlyList<string> ValidationIssues,
    DateTime GeneratedAtUtc);
