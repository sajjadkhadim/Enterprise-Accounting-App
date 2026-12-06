
using Accounting.Application.Abstractions;
using Accounting.Domain.ChartOfAccounts.Entities;
using Accounting.Domain.ChartOfAccounts.Interfaces;
using Accounting.Domain.Common.Interfaces;

namespace Accounting.Application.ChartOfAccounts.Services;

public sealed class MoveAccountInHierarchyService
{
    private readonly IAccountRepository _accountRepository;
    private readonly ITenantContext _tenantContext;
    private readonly IUnitOfWork _unitOfWork;

    public MoveAccountInHierarchyService(
        IAccountRepository accountRepository,
        ITenantContext tenantContext,
        IUnitOfWork unitOfWork)
    {
        _accountRepository = accountRepository;
        _tenantContext = tenantContext;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> ExecuteAsync(
        Guid accountId,
        Guid? newParentAccountId,
        CancellationToken cancellationToken = default)
    {
        if (!_tenantContext.TenantId.HasValue)
        {
            throw new InvalidOperationException(
                "An authenticated tenant context is required.");
        }

        var tenantId = _tenantContext.TenantId.Value;

        return await _unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var account = await _accountRepository.GetByIdAsync(
                    accountId,
                    tenantId,
                    ct);

                if (account is null)
                    return false;

                var accounts = await _accountRepository.GetByChartAsync(
                    tenantId,
                    account.ChartOfAccountsId,
                    ct);

                var accountsById = accounts.ToDictionary(x => x.Id);

                Account? newParent = null;

                if (newParentAccountId.HasValue)
                {
                    if (!accountsById.TryGetValue(
                        newParentAccountId.Value,
                        out newParent))
                    {
                        throw new InvalidOperationException(
                            "The selected parent account does not exist in this chart.");
                    }
                }

                ValidateNoCircularHierarchy(
                    account,
                    newParent,
                    accountsById);

                var newLevel = newParent is null
                    ? 1
                    : newParent.Level + 1;

                account.MoveToParent(newParentAccountId, newLevel);

                UpdateDescendantLevels(account, accounts);

                await _accountRepository.SaveChangesAsync(ct);

                return true;
            },
            cancellationToken);
    }

    private static void ValidateNoCircularHierarchy(
        Account account,
        Account? newParent,
        IReadOnlyDictionary<Guid, Account> accountsById)
    {
        var visited = new HashSet<Guid>();

        var current = newParent;

        while (current is not null)
        {
            if (current.Id == account.Id)
            {
                throw new InvalidOperationException(
                    "An account cannot be moved beneath itself or one of its descendants.");
            }

            if (!visited.Add(current.Id))
            {
                throw new InvalidOperationException(
                    "The existing account hierarchy contains a circular relationship.");
            }

            if (!current.ParentAccountId.HasValue)
                break;

            if (!accountsById.TryGetValue(
                current.ParentAccountId.Value,
                out current))
            {
                throw new InvalidOperationException(
                    "The existing account hierarchy contains an invalid parent reference.");
            }
        }
    }

    private static void UpdateDescendantLevels(
        Account movedAccount,
        IReadOnlyList<Account> accounts)
    {
        var childrenByParent = accounts
            .GroupBy(x => x.ParentAccountId)
            .ToDictionary(
                group => group.Key,
                group => group.ToList());

        var visited = new HashSet<Guid> { movedAccount.Id };
        var queue = new Queue<Account>();

        queue.Enqueue(movedAccount);

        while (queue.Count > 0)
        {
            var parent = queue.Dequeue();

            if (!childrenByParent.TryGetValue(
                parent.Id,
                out var children))
            {
                continue;
            }

            foreach (var child in children)
            {
                if (!visited.Add(child.Id))
                {
                    throw new InvalidOperationException(
                        "The account hierarchy contains a circular relationship.");
                }

                child.UpdateHierarchyLevel(parent.Level + 1);

                queue.Enqueue(child);
            }
        }
    }
}
