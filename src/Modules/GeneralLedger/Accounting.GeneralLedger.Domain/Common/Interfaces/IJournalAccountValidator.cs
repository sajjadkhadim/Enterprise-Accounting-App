
using Accounting.Domain.ChartOfAccounts.Enums;

namespace Accounting.GeneralLedger.Domain.Common.Interfaces;

public interface IJournalAccountValidator
{
    Task<bool> IsValidPostingAccountAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid accountId,
        CancellationToken cancellationToken = default);

    Task<bool> IsValidPostingAccountOfTypeAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid accountId,
        AccountType expectedAccountType,
        CancellationToken cancellationToken = default);

    Task<CashFlowCategory?> GetPostingAccountCashFlowCategoryAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid accountId,
        CancellationToken cancellationToken = default);

    Task<bool> IsValidPostingAccountOfCategoryAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid accountId,
        AccountCategory expectedAccountCategory,
        CancellationToken cancellationToken = default);
}
