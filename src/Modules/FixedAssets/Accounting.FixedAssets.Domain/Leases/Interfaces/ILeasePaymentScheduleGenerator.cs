using Accounting.FixedAssets.Domain.Leases.Entities;

namespace Accounting.FixedAssets.Domain.Leases.Interfaces;

public interface ILeasePaymentScheduleGenerator
{
    IReadOnlyList<LeasePaymentSchedule> Generate(
        FixedAssetLease lease);
}