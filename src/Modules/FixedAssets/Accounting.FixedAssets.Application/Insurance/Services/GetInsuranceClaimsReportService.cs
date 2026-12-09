
using Accounting.FixedAssets.Application.Insurance.DTOs;
using Accounting.FixedAssets.Domain.Insurance.Interfaces;
using Accounting.GeneralLedger.Domain.Journals.Interfaces;

namespace Accounting.FixedAssets.Application.Insurance.Services;

public sealed class GetInsuranceClaimsReportService
{
    private readonly IFixedAssetInsuranceClaimRepository _claimRepository;
    private readonly IFixedAssetInsurancePolicyRepository _policyRepository;
    private readonly IJournalEntryRepository _journalRepository;

    public GetInsuranceClaimsReportService(
        IFixedAssetInsuranceClaimRepository claimRepository,
        IFixedAssetInsurancePolicyRepository policyRepository,
        IJournalEntryRepository journalRepository)
    {
        _claimRepository = claimRepository;
        _policyRepository = policyRepository;
        _journalRepository = journalRepository;
    }

    public async Task<IReadOnlyList<InsuranceClaimReportDto>> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        DateOnly fromDate,
        DateOnly toDate,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty)
            throw new ArgumentException(
                "Tenant, company and accounting book IDs are required.");

        if (fromDate > toDate)
            throw new ArgumentException(
                "From date cannot be after to date.");

        var claims = await _claimRepository
            .GetByAccountingBookAndDateRangeAsync(
                tenantId,
                companyId,
                accountingBookId,
                fromDate,
                toDate,
                cancellationToken);

        var report = new List<InsuranceClaimReportDto>();

        foreach (var claim in claims)
        {
            var policy = await _policyRepository.GetByIdAsync(
                tenantId,
                companyId,
                accountingBookId,
                claim.InsurancePolicyId,
                cancellationToken);

            if (policy is null)
                continue;

            string? approvalJournalNumber = null;
            string? settlementJournalNumber = null;

            if (claim.ApprovalJournalEntryId.HasValue)
            {
                var journal = await _journalRepository.GetByIdAsync(
                    claim.ApprovalJournalEntryId.Value,
                    tenantId,
                    cancellationToken);

                approvalJournalNumber = journal?.JournalNumber;
            }

            if (claim.SettlementJournalEntryId.HasValue)
            {
                var journal = await _journalRepository.GetByIdAsync(
                     claim.SettlementJournalEntryId.Value,
                    tenantId,
                    cancellationToken);

                settlementJournalNumber = journal?.JournalNumber;
            }

            var outstandingAmount = claim.ApprovedAmount - claim.SettledAmount > 0m
                ? claim.ApprovedAmount - claim.SettledAmount
                : 0m;

            report.Add(new InsuranceClaimReportDto(
                claim.Id,
                claim.ClaimNumber,
                claim.InsurancePolicyId,
                policy.PolicyNumber,
                policy.InsurerName,
                claim.FixedAssetId,
                claim.IncidentDate,
                claim.ClaimDate,
                claim.ClaimedAmount,
                claim.ApprovedAmount ?? 0m,
                claim.SettledAmount ?? 0m,
                outstandingAmount ?? 0m,
                policy.CurrencyCode,
                claim.Status.ToString(),
                claim.ApprovalJournalEntryId,
                approvalJournalNumber,
                claim.SettlementJournalEntryId,
                settlementJournalNumber));
        }

        return report;
    }
}
