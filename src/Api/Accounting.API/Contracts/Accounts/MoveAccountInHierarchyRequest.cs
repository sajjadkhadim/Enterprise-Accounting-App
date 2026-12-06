
namespace Accounting.API.Contracts.Accounts;

public sealed class MoveAccountInHierarchyRequest
{
    public Guid? ParentAccountId { get; init; }
}
