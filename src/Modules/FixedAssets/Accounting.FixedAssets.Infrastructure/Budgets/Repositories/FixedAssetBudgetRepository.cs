
using Accounting.FixedAssets.Application.Budgets.Interfaces;
using Accounting.FixedAssets.Domain.Budgets.Entities;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.FixedAssets.Infrastructure.Repositories;

public sealed class FixedAssetBudgetRepository : IFixedAssetBudgetRepository
{
    private readonly AppDbContext _context;

    public FixedAssetBudgetRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> ExistsByCodeAsync(
        Guid tenantId, Guid companyId, Guid accountingBookId,
        string budgetCode, CancellationToken cancellationToken = default)
    {
        var normalizedCode = budgetCode.Trim();

        return await _context.Set<FixedAssetBudget>()
            .AsNoTracking()
            .AnyAsync(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.BudgetCode == normalizedCode,
                cancellationToken);
    }

    public async Task AddAsync(
        FixedAssetBudget budget,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<FixedAssetBudget>()
            .AddAsync(budget, cancellationToken);
    }

    public async Task AddLinesAsync(
        IEnumerable<FixedAssetBudgetLine> lines,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<FixedAssetBudgetLine>()
            .AddRangeAsync(lines, cancellationToken);
    }

    public async Task<FixedAssetBudget?> GetByIdAsync(
        Guid tenantId, Guid companyId, Guid accountingBookId,
        Guid budgetId, CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetBudget>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.Id == budgetId &&
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId,
                cancellationToken);
    }

    public async Task<IReadOnlyList<FixedAssetBudgetLine>> GetLinesAsync(
        Guid tenantId, Guid budgetId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetBudgetLine>()
            .AsNoTracking()
            .Where(x => x.TenantId == tenantId && x.BudgetId == budgetId)
            .OrderBy(x => x.ExpectedAcquisitionDate)
            .ThenBy(x => x.Description)
            .ToListAsync(cancellationToken);
    }

    public async Task<FixedAssetBudgetLine?> GetLineByIdAsync(
        Guid tenantId,
        Guid budgetId,
        Guid lineId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<FixedAssetBudgetLine>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.Id == lineId &&
                x.TenantId == tenantId &&
                x.BudgetId == budgetId,
                cancellationToken);
    }

    public async Task AddLineAsync(
    Guid tenantId,
    Guid companyId,
    Guid accountingBookId,
    FixedAssetBudgetLine line,
    CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(line);

        await using var transaction =
            await _context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            var budget = await GetBudgetForUpdateAsync(
                tenantId,
                companyId,
                accountingBookId,
                line.BudgetId,
                cancellationToken);

            if (budget is null)
                throw new KeyNotFoundException(
                    "Fixed asset budget was not found.");

            var currentTotal = await _context
                .Set<FixedAssetBudgetLine>()
                .Where(x =>
                    x.TenantId == tenantId &&
                    x.BudgetId == line.BudgetId)
                .SumAsync(
                    x => (decimal?)x.TotalBudgetAmount,
                    cancellationToken) ?? 0m;

            budget.RecalculateTotalBudgetAmount(
                currentTotal + line.TotalBudgetAmount);

            await _context.Set<FixedAssetBudgetLine>().AddAsync(
                line, cancellationToken);

            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task UpdateLineAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid budgetId,
        Guid lineId,
        Guid categoryId,
        string description,
        DateOnly expectedAcquisitionDate,
        int plannedQuantity,
        decimal unitBudgetAmount,
        CancellationToken cancellationToken = default)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            var budget = await GetBudgetForUpdateAsync(
                tenantId, companyId, accountingBookId,
                budgetId, cancellationToken);

            if (budget is null)
                throw new KeyNotFoundException(
                    "Fixed asset budget was not found.");

            var line = await _context.Set<FixedAssetBudgetLine>()
                .FirstOrDefaultAsync(x =>
                    x.Id == lineId &&
                    x.TenantId == tenantId &&
                    x.BudgetId == budgetId,
                    cancellationToken);

            if (line is null)
                throw new KeyNotFoundException(
                    "Fixed asset budget line was not found.");

            line.Update(
                categoryId,
                description,
                expectedAcquisitionDate,
                plannedQuantity,
                unitBudgetAmount);

            // Calculate all other lines from the database,
            // then add the updated line amount.
            var otherLinesTotal = await _context.Set<FixedAssetBudgetLine>()
                .Where(x =>
                    x.TenantId == tenantId &&
                    x.BudgetId == budgetId &&
                    x.Id != lineId)
                .SumAsync(
                    x => (decimal?)x.TotalBudgetAmount,
                    cancellationToken) ?? 0m;

            budget.RecalculateTotalBudgetAmount(
                otherLinesTotal + line.TotalBudgetAmount);

            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task DeleteLineAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid budgetId,
        Guid lineId,
        CancellationToken cancellationToken = default)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            var budget = await GetBudgetForUpdateAsync(
                tenantId, companyId, accountingBookId,
                budgetId, cancellationToken);

            if (budget is null)
                throw new KeyNotFoundException(
                    "Fixed asset budget was not found.");

            var line = await _context.Set<FixedAssetBudgetLine>()
                .FirstOrDefaultAsync(x =>
                    x.Id == lineId &&
                    x.TenantId == tenantId &&
                    x.BudgetId == budgetId,
                    cancellationToken);

            if (line is null)
                throw new KeyNotFoundException(
                    "Fixed asset budget line was not found.");

            var remainingTotal = await _context.Set<FixedAssetBudgetLine>()
                .Where(x =>
                    x.TenantId == tenantId &&
                    x.BudgetId == budgetId &&
                    x.Id != lineId)
                .SumAsync(x => (decimal?)x.TotalBudgetAmount, cancellationToken)
                ?? 0m;

            if (remainingTotal <= 0)
                throw new InvalidOperationException(
                    "A budget must contain at least one line.");

            budget.RecalculateTotalBudgetAmount(remainingTotal);

            _context.Set<FixedAssetBudgetLine>().Remove(line);

            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public Task SubmitForApprovalAsync(
        Guid tenantId, Guid companyId, Guid accountingBookId,
        Guid budgetId, CancellationToken cancellationToken = default)
    {
        return ExecuteStatusChangeAsync(
            tenantId, companyId, accountingBookId, budgetId,
            budget => budget.SubmitForApproval(), cancellationToken);
    }

    public Task ApproveAsync(
        Guid tenantId, Guid companyId, Guid accountingBookId,
        Guid budgetId, Guid approvedByUserId,
        CancellationToken cancellationToken = default)
    {
        return ExecuteStatusChangeAsync(
            tenantId, companyId, accountingBookId, budgetId,
            budget => budget.Approve(approvedByUserId), cancellationToken);
    }

    public Task RejectAsync(
        Guid tenantId, Guid companyId, Guid accountingBookId,
        Guid budgetId, CancellationToken cancellationToken = default)
    {
        return ExecuteStatusChangeAsync(
            tenantId, companyId, accountingBookId, budgetId,
            budget => budget.Reject(), cancellationToken);
    }

    public Task ReviseAsync(
        Guid tenantId, Guid companyId, Guid accountingBookId,
        Guid budgetId, CancellationToken cancellationToken = default)
    {
        return ExecuteStatusChangeAsync(
            tenantId, companyId, accountingBookId, budgetId,
            budget => budget.Revise(), cancellationToken);
    }

    public Task CloseAsync(
        Guid tenantId, Guid companyId, Guid accountingBookId,
        Guid budgetId, CancellationToken cancellationToken = default)
    {
        return ExecuteStatusChangeAsync(
            tenantId, companyId, accountingBookId, budgetId,
            budget => budget.Close(), cancellationToken);
    }

    public Task CancelAsync(
        Guid tenantId, Guid companyId, Guid accountingBookId,
        Guid budgetId, CancellationToken cancellationToken = default)
    {
        return ExecuteStatusChangeAsync(
            tenantId, companyId, accountingBookId, budgetId,
            budget => budget.Cancel(), cancellationToken);
    }

    private async Task ExecuteStatusChangeAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid budgetId,
        Action<FixedAssetBudget> changeStatus,
        CancellationToken cancellationToken)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            var budget = await GetBudgetForUpdateAsync(
                tenantId, companyId, accountingBookId,
                budgetId, cancellationToken);

            if (budget is null)
                throw new KeyNotFoundException(
                    "Fixed asset budget was not found.");

            changeStatus(budget);

            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    private async Task<FixedAssetBudget?> GetBudgetForUpdateAsync(
        Guid tenantId,
        Guid budgetId,
        CancellationToken cancellationToken)
    {
        return await _context.Set<FixedAssetBudget>()
            .FromSqlInterpolated($"""
                SELECT *
                FROM fixed_asset_budgets
                WHERE id = {budgetId}
                  AND tenant_id = {tenantId}
                FOR UPDATE
                """)
            .FirstOrDefaultAsync(cancellationToken);
    }

    private async Task<FixedAssetBudget?> GetBudgetForUpdateAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid budgetId,
        CancellationToken cancellationToken)
    {
        return await _context.Set<FixedAssetBudget>()
            .FromSqlInterpolated($"""
                SELECT *
                FROM fixed_asset_budgets
                WHERE id = {budgetId}
                  AND tenant_id = {tenantId}
                  AND company_id = {companyId}
                  AND accounting_book_id = {accountingBookId}
                FOR UPDATE
                """)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
