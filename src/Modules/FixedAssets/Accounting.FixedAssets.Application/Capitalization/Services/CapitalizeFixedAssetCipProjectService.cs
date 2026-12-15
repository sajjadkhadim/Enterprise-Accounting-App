
using Accounting.Application.Abstractions;
using Accounting.FixedAssets.Application.Assets.DTOs;
using Accounting.FixedAssets.Application.Capitalization.DTOs;
using Accounting.FixedAssets.Domain.Assets.Entities;
using Accounting.FixedAssets.Domain.Assets.Enums;
using Accounting.FixedAssets.Domain.Assets.Interfaces;
using Accounting.FixedAssets.Domain.Capitalization.Interfaces;
using Accounting.FixedAssets.Domain.Categories.Interfaces;
using Accounting.FixedAssets.Domain.Depreciation.Enums;
using Accounting.GeneralLedger.Application.Journals.Services;
using Accounting.GeneralLedger.Domain.Journals.Entities;
using Accounting.GeneralLedger.Domain.Journals.Enums;
using Accounting.GeneralLedger.Domain.Journals.Interfaces;
using Accounting.GeneralLedger.Domain.Journals.ValueObjects;

namespace Accounting.FixedAssets.Application.Capitalization.Services;

public sealed class CapitalizeFixedAssetCipProjectService
{
    private readonly IFixedAssetCipProjectRepository _projectRepository;
    private readonly IFixedAssetCipCostRepository _costRepository;
    private readonly IFixedAssetRepository _assetRepository;
    private readonly IFixedAssetCategoryRepository _categoryRepository;
    private readonly IJournalNumberGenerator _journalNumberGenerator;
    private readonly CreateJournalEntryService _createJournalEntryService;
    private readonly IFixedAssetCipCapitalizationApprovalRepository _approvalRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CapitalizeFixedAssetCipProjectService(
        IFixedAssetCipProjectRepository projectRepository,
        IFixedAssetCipCostRepository costRepository,
        IFixedAssetRepository assetRepository,
        IFixedAssetCategoryRepository categoryRepository,
        IJournalNumberGenerator journalNumberGenerator,
        CreateJournalEntryService createJournalEntryService,
        IFixedAssetCipCapitalizationApprovalRepository approvalRepository,
        IUnitOfWork unitOfWork)
    {
        _projectRepository = projectRepository;
        _costRepository = costRepository;
        _assetRepository = assetRepository;
        _categoryRepository = categoryRepository;
        _journalNumberGenerator = journalNumberGenerator;
        _createJournalEntryService = createJournalEntryService;
        _approvalRepository = approvalRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<FixedAssetResponse> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid userId,
        CapitalizeFixedAssetCipProjectRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            userId == Guid.Empty)
        {
            throw new ArgumentException(
                "Tenant ID, company ID, and user ID are required.");
        }

        if (request.ProjectId == Guid.Empty ||
            request.AccountingBookId == Guid.Empty ||
            request.CategoryId == Guid.Empty)
        {
            throw new ArgumentException(
                "Project ID, accounting book ID, and category ID are required.");
        }

        return await _unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var project = await _projectRepository.GetByIdAsync(
                    tenantId,
                    companyId,
                    request.ProjectId,
                    ct);

                if (project is null)
                    throw new InvalidOperationException(
                        "The specified CIP project was not found.");

                if (project.Status != "Completed")
                    throw new InvalidOperationException(
                        "Only completed CIP projects can be capitalized.");

                var costs = await _costRepository.GetByProjectAsync(
                    tenantId,
                    companyId,
                    project.Id,
                    ct);

                if (costs.Count == 0)
                    throw new InvalidOperationException(
                        "The CIP project has no costs to capitalize.");

                if (costs.Any(x => x.IsCapitalized))
                    throw new InvalidOperationException(
                        "The CIP project contains costs that have already been capitalized.");

                if (costs.Any(x =>
                    !string.Equals(
                        x.CurrencyCode,
                        project.CurrencyCode,
                        StringComparison.OrdinalIgnoreCase)))
                {
                    throw new InvalidOperationException(
                        "All CIP costs must use the project's currency.");
                }

                var acquisitionCost = decimal.Round(
                    costs.Sum(x => x.Amount), 2);

                if (acquisitionCost <= 0 ||
                    acquisitionCost != project.TotalAccumulatedCost)
                {
                    throw new InvalidOperationException(
                        "The accumulated CIP cost does not match the project's recorded total.");
                }

                var approvals = await _approvalRepository.GetByProjectAsync(
                        tenantId,
                        companyId,
                        project.Id,
                        ct);

                var approvedRequest = approvals.FirstOrDefault(x =>
                    x.Status == "Approved" &&
                    !x.CapitalizedFixedAssetId.HasValue &&
                    !x.ConsumedAtUtc.HasValue &&
                    x.RequestedAmount == acquisitionCost &&
                    string.Equals(
                        x.CurrencyCode,
                        project.CurrencyCode,
                        StringComparison.OrdinalIgnoreCase));

                if (approvedRequest is null)
                {
                    throw new InvalidOperationException(
                        "CIP capitalization requires an approved request matching the project's current amount and currency.");
                }

                var category = await _categoryRepository.GetByIdAsync(
                    tenantId,
                    companyId,
                    request.AccountingBookId,
                    request.CategoryId,
                    ct);

                if (category is null)
                    throw new InvalidOperationException(
                        "The specified fixed asset category was not found.");

                if (!category.IsActive)
                    throw new InvalidOperationException(
                        "The specified fixed asset category is inactive.");

                if (category.ConstructionInProgressAccountId == Guid.Empty)
                    throw new InvalidOperationException(
                        "The category's Construction-in-Progress account is not configured.");

                var assetName = string.IsNullOrWhiteSpace(request.AssetName)
                    ? project.ProjectName
                    : request.AssetName.Trim();

                var asset = new FixedAsset(
                    tenantId,
                    companyId,
                    request.AccountingBookId,
                    request.CategoryId,
                    request.AssetCode,
                    assetName,
                    AssetAcquisitionType.Transfer,
                    request.AcquisitionDate,
                    acquisitionCost,
                    request.ResidualValue,
                    project.CurrencyCode,
                    request.DepreciationMethod,
                    request.DepreciationFrequency,
                    request.UsefulLifeMonths);

                if (request.DepreciationMethod ==
                    DepreciationMethod.UnitsOfProduction)
                {
                    if (!request.EstimatedTotalUnits.HasValue ||
                        string.IsNullOrWhiteSpace(
                            request.ProductionUnitOfMeasure))
                    {
                        throw new ArgumentException(
                            "Estimated total units and production unit of measure are required.");
                    }

                    asset.ConfigureProductionCapacity(
                        request.EstimatedTotalUnits.Value,
                        request.ProductionUnitOfMeasure);
                }
                else if (request.EstimatedTotalUnits.HasValue ||
                         !string.IsNullOrWhiteSpace(
                             request.ProductionUnitOfMeasure))
                {
                    throw new ArgumentException(
                        "Production capacity can only be supplied for Units of Production depreciation.");
                }

                // Generate the journal number inside the transaction.
                var journalNumber =
                    await _journalNumberGenerator.GenerateNextAsync(
                        tenantId,
                        request.AccountingBookId,
                        request.CapitalizationDate,
                        ct);

                var journal = new JournalEntry(
                    tenantId,
                    companyId,
                    request.AccountingBookId,
                    journalNumber,
                    $"CIP capitalization: {project.ProjectCode} - {project.ProjectName} to asset {asset.AssetCode}",
                    request.CapitalizationDate,
                    JournalType.Adjustment,
                    JournalSource.FixedAssets);

                var currency = project.CurrencyCode;

                // Debit: Fixed Assets.
                journal.AddLine(
                    category.AssetAccountId,
                    $"Capitalization of CIP project {project.ProjectCode}",
                    new Money(acquisitionCost, currency),
                    Money.Zero(currency),
                    CashFlowActivity.Excluded);

                // Credit: Construction in Progress.
                journal.AddLine(
                    category.ConstructionInProgressAccountId,
                    $"Transfer from CIP project {project.ProjectCode}",
                    Money.Zero(currency),
                    new Money(acquisitionCost, currency),
                    CashFlowActivity.Excluded);

                if (!journal.IsBalanced())
                    throw new InvalidOperationException(
                        "The CIP capitalization journal is not balanced.");

                // Creates the journal and audit log within our existing transaction.
                // The journal remains Draft for the normal approval workflow.
                await _createJournalEntryService.ExecuteWithinTransactionAsync(
                    journal,
                    tenantId,
                    userId,
                    ct);

                // Associate while the asset is still Draft.
                asset.AssociateAcquisitionJournal(journal.Id);

                asset.Capitalize(request.CapitalizationDate);

                var capitalizedAtUtc = DateTime.UtcNow;

                approvedRequest.MarkConsumed(
                    asset.Id,
                    journal.Id,
                    capitalizedAtUtc);
                foreach (var cost in costs)
                {
                    cost.MarkCapitalized(
                        asset.Id,
                        capitalizedAtUtc);
                }

                project.MarkCapitalized();

                await _assetRepository.AddAsync(asset, ct);

                await _assetRepository.SaveChangesAsync(ct);

                await _approvalRepository.SaveChangesAsync(ct);

                return new FixedAssetResponse(
                    asset.Id,
                    asset.CategoryId,
                    asset.AssetCode,
                    asset.Name,
                    asset.Description,
                    asset.SerialNumber,
                    asset.AcquisitionType,
                    asset.AcquisitionDate,
                    asset.CapitalizationDate ?? asset.AcquisitionDate,
                    asset.AcquisitionCost,
                    asset.ResidualValue,
                    asset.AccumulatedDepreciation,
                    asset.NetBookValue,
                    asset.CurrencyCode,
                    asset.DepreciationMethod,
                    asset.DepreciationFrequency,
                    asset.UsefulLifeMonths,
                    asset.EstimatedTotalUnits,
                    asset.ProductionUnitOfMeasure,
                    asset.Status,
                    asset.CreatedAtUtc,
                    asset.UpdatedAtUtc ?? asset.CreatedAtUtc);
            },
            cancellationToken);
    }
}
