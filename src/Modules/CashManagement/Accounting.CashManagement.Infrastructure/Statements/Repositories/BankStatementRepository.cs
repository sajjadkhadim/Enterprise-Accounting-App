
using Accounting.CashManagement.Domain.BankAccounts.Entities;
using Accounting.CashManagement.Domain.Statements.Entities;
using Accounting.CashManagement.Domain.Statements.Enums;
using Accounting.CashManagement.Domain.Statements.Interfaces;
using Accounting.CashManagement.Domain.Transactions.Entities;
using Accounting.CashManagement.Domain.Transactions.Enums;
using Accounting.CashManagement.Domain.Transfers.Entities;
using Accounting.CashManagement.Domain.Transfers.Enums;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.CashManagement.Infrastructure.Statements.Repositories;

public sealed class BankStatementRepository : IBankStatementRepository
{
    private readonly AppDbContext _context;

    public BankStatementRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<BankStatement?> GetByIdAsync(
        Guid statementId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<BankStatement>()
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Include(x => x.Lines)
            .FirstOrDefaultAsync(
                x => x.Id == statementId
                    && x.TenantId == tenantId
                    && x.CompanyId == companyId,
                cancellationToken);
    }

    public async Task<BankStatement?> GetForUpdateAsync(
        Guid statementId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        var statements = await _context.Set<BankStatement>()
            .FromSqlInterpolated($"""
                SELECT *
                FROM bank_statements
                WHERE id = {statementId}
                  AND tenant_id = {tenantId}
                  AND company_id = {companyId}
                FOR UPDATE
                """)
            .IgnoreQueryFilters()
            .AsTracking()
            .Include(x => x.Lines)
            .ToListAsync(cancellationToken);

        return statements.FirstOrDefault();
    }

    public async Task<bool> ExistsByNumberAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid bankAccountId,
        string statementNumber,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<BankStatement>()
            .IgnoreQueryFilters()
            .AnyAsync(
                x => x.TenantId == tenantId
                    && x.CompanyId == companyId
                    && x.AccountingBookId == accountingBookId
                    && x.BankAccountId == bankAccountId
                    && x.StatementNumber == statementNumber,
                cancellationToken);
    }

    public async Task<bool> BankAccountIsValidAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid bankAccountId,
        string currencyCode,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<BankAccount>()
            .IgnoreQueryFilters()
            .AnyAsync(
                x => x.Id == bankAccountId
                    && x.TenantId == tenantId
                    && x.CompanyId == companyId
                    && x.AccountingBookId == accountingBookId
                    && x.CurrencyCode == currencyCode
                    && x.Status == Domain.BankAccounts.Enums.BankAccountStatus.Active,
                cancellationToken);
    }

    public async Task<IReadOnlyList<BankStatement>> SearchAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid? bankAccountId = null,
        DateOnly? periodStartDate = null,
        DateOnly? periodEndDate = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Set<BankStatement>()
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId
                && x.CompanyId == companyId
                && x.AccountingBookId == accountingBookId);

        if (bankAccountId.HasValue)
            query = query.Where(x => x.BankAccountId == bankAccountId.Value);

        if (periodStartDate.HasValue)
            query = query.Where(x => x.PeriodEndDate >= periodStartDate.Value);

        if (periodEndDate.HasValue)
            query = query.Where(x => x.PeriodStartDate <= periodEndDate.Value);

        return await query
            .OrderByDescending(x => x.StatementDate)
            .ThenByDescending(x => x.StatementNumber)
            .ToListAsync(cancellationToken);
    }

    public async Task<CashTransaction?> GetCashTransactionForMatchingAsync(
    Guid transactionId,
    Guid tenantId,
    Guid companyId,
    Guid accountingBookId,
    Guid bankAccountId,
    CancellationToken cancellationToken = default)
    {
        return await _context.Set<CashTransaction>()
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x =>
                x.Id == transactionId &&
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.BankAccountId == bankAccountId &&
                x.Status == CashTransactionStatus.Posted,
                cancellationToken);
    }

    public async Task<BankTransfer?> GetBankTransferForMatchingAsync(
        Guid transferId,
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid bankAccountId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<BankTransfer>()
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x =>
                x.Id == transferId &&
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                (x.SourceBankAccountId == bankAccountId ||
                 x.DestinationBankAccountId == bankAccountId) &&
                x.Status == BankTransferStatus.Posted,
                cancellationToken);
    }

    public async Task<IReadOnlyList<CashTransaction>> GetCashTransactionCandidatesAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid bankAccountId,
        string currencyCode,
        DateOnly startDate,
        DateOnly endDate,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<CashTransaction>()
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.BankAccountId == bankAccountId &&
                x.Status == CashTransactionStatus.Posted &&
                x.CurrencyCode == currencyCode &&
                x.TransactionDate >= startDate &&
                x.TransactionDate <= endDate)
            .OrderBy(x => x.TransactionDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<BankTransfer>> GetBankTransferCandidatesAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid bankAccountId,
        string currencyCode,
        DateOnly startDate,
        DateOnly endDate,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<BankTransfer>()
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                (x.SourceBankAccountId == bankAccountId ||
                 x.DestinationBankAccountId == bankAccountId) &&
                x.Status == BankTransferStatus.Posted &&
                x.CurrencyCode == currencyCode &&
                x.TransferDate >= startDate &&
                x.TransferDate <= endDate)
            .OrderBy(x => x.TransferDate)
            .ToListAsync(cancellationToken);
    }
    public async Task<IReadOnlyList<BankStatement>> GetForReconciliationReportAsync(
            Guid tenantId,
            Guid companyId,
            Guid accountingBookId,
            Guid? bankAccountId = null,
            DateOnly? periodStartDate = null,
            DateOnly? periodEndDate = null,
            CancellationToken cancellationToken = default)
    {
        var query = _context.Set<BankStatement>()
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Include(x => x.Lines)
            .Where(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId);

        if (bankAccountId.HasValue)
        {
            query = query.Where(x =>
                x.BankAccountId == bankAccountId.Value);
        }

        if (periodStartDate.HasValue)
        {
            query = query.Where(x =>
                x.PeriodEndDate >= periodStartDate.Value);
        }

        if (periodEndDate.HasValue)
        {
            query = query.Where(x =>
                x.PeriodStartDate <= periodEndDate.Value);
        }

        return await query
            .OrderByDescending(x => x.StatementDate)
            .ThenBy(x => x.StatementNumber)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<BankStatementLine>> GetExceptionsAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid? bankAccountId = null,
        DateOnly? periodStartDate = null,
        DateOnly? periodEndDate = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Set<BankStatementLine>()
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(line =>
                line.TenantId == tenantId &&
                line.Status == BankStatementLineStatus.Ignored &&
                line.IgnoreReason != null &&
                line.ResolvedByUserId != null &&
                line.ResolvedAtUtc != null &&
                _context.Set<BankStatement>()
                    .IgnoreQueryFilters()
                    .Any(statement =>
                        statement.Id == line.BankStatementId &&
                        statement.TenantId == tenantId &&
                        statement.CompanyId == companyId &&
                        statement.AccountingBookId == accountingBookId));

        if (bankAccountId.HasValue)
        {
            query = query.Where(line =>
                _context.Set<BankStatement>()
                    .IgnoreQueryFilters()
                    .Any(statement =>
                        statement.Id == line.BankStatementId &&
                        statement.TenantId == tenantId &&
                        statement.CompanyId == companyId &&
                        statement.AccountingBookId == accountingBookId &&
                        statement.BankAccountId == bankAccountId.Value));
        }

        if (periodStartDate.HasValue)
        {
            query = query.Where(line =>
                _context.Set<BankStatement>()
                    .IgnoreQueryFilters()
                    .Any(statement =>
                        statement.Id == line.BankStatementId &&
                        statement.TenantId == tenantId &&
                        statement.CompanyId == companyId &&
                        statement.AccountingBookId == accountingBookId &&
                        statement.PeriodEndDate >= periodStartDate.Value));
        }

        if (periodEndDate.HasValue)
        {
            query = query.Where(line =>
                _context.Set<BankStatement>()
                    .IgnoreQueryFilters()
                    .Any(statement =>
                        statement.Id == line.BankStatementId &&
                        statement.TenantId == tenantId &&
                        statement.CompanyId == companyId &&
                        statement.AccountingBookId == accountingBookId &&
                        statement.PeriodStartDate <= periodEndDate.Value));
        }

        return await query
            .OrderByDescending(line => line.ResolvedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> HasOverlappingStatementPeriodAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid bankAccountId,
        DateOnly periodStartDate,
        DateOnly periodEndDate,
        Guid? excludeStatementId = null,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<BankStatement>()
            .IgnoreQueryFilters()
            .AnyAsync(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                x.AccountingBookId == accountingBookId &&
                x.BankAccountId == bankAccountId &&
                x.Status != BankStatementStatus.Cancelled &&
                x.PeriodStartDate <= periodEndDate &&
                x.PeriodEndDate >= periodStartDate &&
                (!excludeStatementId.HasValue ||
                 x.Id != excludeStatementId.Value),
                cancellationToken);
    }

    public async Task<bool> HasUnreconciledLinesAsync(
        Guid tenantId,
        Guid companyId,
        Guid bankAccountId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<BankStatementLine>()
            .IgnoreQueryFilters()
            .AnyAsync(line =>
                line.TenantId == tenantId &&
                (line.Status == BankStatementLineStatus.Unmatched ||
                 line.Status == BankStatementLineStatus.Matched) &&
                _context.Set<BankStatement>()
                    .IgnoreQueryFilters()
                    .Any(statement =>
                        statement.Id == line.BankStatementId &&
                        statement.TenantId == tenantId &&
                        statement.CompanyId == companyId &&
                        statement.BankAccountId == bankAccountId &&
                        statement.Status != BankStatementStatus.Cancelled),
                cancellationToken);
    }

    public async Task AddAsync(
        BankStatement statement,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<BankStatement>().AddAsync(
            statement,
            cancellationToken);
    }

    public async Task AddLineAsync(
    BankStatementLine line,
    CancellationToken cancellationToken = default)
    {
        await _context.Set<BankStatementLine>()
            .AddAsync(line, cancellationToken);
    }

    public async Task SaveChangesAsync(
    CancellationToken cancellationToken = default)
    {
        try
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            var details = ex.Entries.Select(entry =>
                $"Entity: {entry.Metadata.ClrType.Name}, " +
                $"State: {entry.State}, " +
                $"Keys: {string.Join(", ", entry.Properties
                    .Where(p => p.Metadata.IsPrimaryKey())
                    .Select(p => $"{p.Metadata.Name}={p.CurrentValue}"))}");

            throw new InvalidOperationException(
                "Bank statement concurrency diagnostic: " +
                string.Join(" | ", details),
                ex);
        }
    }
}
