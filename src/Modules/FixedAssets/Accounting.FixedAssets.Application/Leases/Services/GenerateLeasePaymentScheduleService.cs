
using Accounting.FixedAssets.Domain.Leases.Entities;
using Accounting.FixedAssets.Domain.Leases.Interfaces;

namespace Accounting.FixedAssets.Application.Leases.Services;

public sealed class GenerateLeasePaymentScheduleService
{
    private readonly ILeasePaymentScheduleGenerator _scheduleGenerator;

    public GenerateLeasePaymentScheduleService(
        ILeasePaymentScheduleGenerator scheduleGenerator)
    {
        _scheduleGenerator = scheduleGenerator;
    }

    public IReadOnlyList<LeasePaymentSchedule> Generate(FixedAssetLease lease)
    {
        ArgumentNullException.ThrowIfNull(lease);

        return _scheduleGenerator.Generate(lease);
    }
}
