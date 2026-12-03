
using Accounting.Application.Abstractions;
using Accounting.FixedAssets.Domain.Revaluations.Enums;
using Accounting.FixedAssets.Domain.Revaluations.Interfaces;
using Accounting.GeneralLedger.Application.Journals.Services;

namespace Accounting.FixedAssets.Application.Revaluations.Services;

public sealed class ApproveAssetRevaluationJournalService
{
    private readonly IAssetRevaluationRepository _revaluationRepository;
    private readonly ApproveJournalEntryService _approveJournalService;
    private readonly IUnitOfWork _unitOfWork;

    public ApproveAssetRevaluationJournalService(
        IAssetRevaluationRepository revaluationRepository,
        ApproveJournalEntryService approveJournalService,
        IUnitOfWork unitOfWork)
    {
        _revaluationRepository = revaluationRepository;
        _approveJournalService = approveJournalService;
        _unitOfWork = unitOfWork;
    }

    public async Task ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid revaluationId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            revaluationId == Guid.Empty ||
            userId == Guid.Empty)
        {
            throw new ArgumentException("All identifiers are required.");
        }

        await _unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var revaluation =
                    await _revaluationRepository.GetForUpdateAsync(
                        tenantId,
                        companyId,
                        accountingBookId,
                        revaluationId,
                        ct)
                    ?? throw new InvalidOperationException(
                        "Asset revaluation was not found.");

                if (revaluation.Status != AssetRevaluationStatus.Approved)
                {
                    throw new InvalidOperationException(
                        "The asset revaluation must be approved before its journal can be approved.");
                }

                if (!revaluation.JournalEntryId.HasValue ||
                    revaluation.JournalEntryId.Value == Guid.Empty)
                {
                    throw new InvalidOperationException(
                        "The revaluation does not have an associated journal entry.");
                }

                await _approveJournalService.ExecuteWithinTransactionAsync(
                    revaluation.JournalEntryId.Value,
                    tenantId,
                    userId,
                    ct);

                return true;
            },
            cancellationToken);
    }
}
