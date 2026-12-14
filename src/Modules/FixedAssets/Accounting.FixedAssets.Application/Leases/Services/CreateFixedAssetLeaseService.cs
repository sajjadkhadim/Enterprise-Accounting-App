
using Accounting.Application.Abstractions;
using Accounting.Domain.ChartOfAccounts.Interfaces;
using Accounting.FixedAssets.Domain.Leases.Entities;
using Accounting.FixedAssets.Domain.Leases.Interfaces;

namespace Accounting.FixedAssets.Application.Leases.Services;

public sealed class CreateFixedAssetLeaseService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IFixedAssetLeaseRepository _leaseRepository;
    private readonly ILeasePaymentScheduleRepository _scheduleRepository;
    private readonly RecordLeaseHistoryService _historyService;
    private readonly CalculateLeaseInitialMeasurementService _measurementService;
    private readonly GenerateLeasePaymentScheduleService _scheduleGenerator;
    private readonly IAccountRepository _accountRepository;
    private readonly IChartOfAccountsRepository _chartRepository;

    public CreateFixedAssetLeaseService(
        IUnitOfWork unitOfWork,
        IFixedAssetLeaseRepository leaseRepository,
        ILeasePaymentScheduleRepository scheduleRepository,
        RecordLeaseHistoryService historyService,
        CalculateLeaseInitialMeasurementService measurementService,
        GenerateLeasePaymentScheduleService scheduleGenerator,
        IAccountRepository accountRepository,
        IChartOfAccountsRepository chartRepository)
    {
        _unitOfWork = unitOfWork;
        _leaseRepository = leaseRepository;
        _scheduleRepository = scheduleRepository;
        _historyService = historyService;
        _measurementService = measurementService;
        _scheduleGenerator = scheduleGenerator;
        _accountRepository = accountRepository;
        _chartRepository = chartRepository;
    }

    public async Task<FixedAssetLease> CreateAsync(
        FixedAssetLease lease,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(lease);

        if (userId == Guid.Empty)
            throw new ArgumentException("User ID is required.");

        return await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            if (lease.LeaseLiabilityAccountId is null ||
                lease.RightOfUseAssetAccountId is null ||
                lease.DepreciationExpenseAccountId is null ||
                lease.InterestExpenseAccountId is null)
            {
                throw new InvalidOperationException(
                    "All four lease ledger accounts must be configured.");
            }

            var existingLease = await _leaseRepository.GetByNumberAsync(
                lease.TenantId,
                lease.CompanyId,
                lease.AccountingBookId,
                lease.LeaseNumber,
                ct);

            if (existingLease is not null)
            {
                throw new InvalidOperationException(
                    "A lease with this number already exists in the selected accounting book.");
            }

            var accountIds = new[]
            {
                lease.LeaseLiabilityAccountId.Value,
                lease.RightOfUseAssetAccountId.Value,
                lease.DepreciationExpenseAccountId.Value,
                lease.InterestExpenseAccountId.Value
            };

            if (accountIds.Any(x => x == Guid.Empty) ||
                accountIds.Distinct().Count() != accountIds.Length)
            {
                throw new InvalidOperationException(
                    "The four lease ledger accounts must be valid and distinct.");
            }

            foreach (var accountId in accountIds)
            {
                var account = await _accountRepository.GetByIdAsync(
                    accountId,
                    lease.TenantId,
                    ct);

                if (account is null ||
                    !account.IsActive ||
                    !account.IsPostingAllowed ||
                    account.ParentAccountId is not null ||
                    await _accountRepository.HasChildrenAsync(accountId, ct))
                {
                    throw new InvalidOperationException(
                        $"Lease ledger account {accountId} must be an active posting-enabled leaf account.");
                }

                var chart = await _chartRepository.GetByIdAsync(
                    account.ChartOfAccountsId,
                    lease.TenantId,
                    ct);

                if (chart is null ||
                    !chart.IsActive ||
                    chart.AccountingBookId != lease.AccountingBookId)
                {
                    throw new InvalidOperationException(
                        $"Lease ledger account {accountId} must belong to an active chart in the selected accounting book.");
                }
            }

            var measurement = _measurementService.Calculate(lease);

            lease.SetInitialMeasurement(
                measurement.InitialLeaseLiability,
                measurement.InitialRightOfUseAsset);

            lease.SetCreatedBy(userId);

            var schedules = _scheduleGenerator.Generate(lease);

            await _leaseRepository.AddAsync(lease, ct);

            await _scheduleRepository.AddRangeAsync(schedules, ct);

            await _historyService.RecordAsync(
                lease.TenantId,
                lease.CompanyId,
                lease.AccountingBookId,
                lease.Id,
                lease.Status,
                "Created",
                userId,
                "Lease created.",
                ct);

            return lease;

        }, cancellationToken);
    }
}
