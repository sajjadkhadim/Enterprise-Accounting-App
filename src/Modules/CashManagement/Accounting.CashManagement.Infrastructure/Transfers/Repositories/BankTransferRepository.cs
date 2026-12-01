
using Accounting.CashManagement.Domain.BankAccounts.Entities;
using Accounting.CashManagement.Domain.BankAccounts.Enums;
using Accounting.CashManagement.Domain.Transfers.Entities;
using Accounting.CashManagement.Domain.Transfers.Enums;
using Accounting.CashManagement.Domain.Transfers.Interfaces;
using Accounting.Domain.ChartOfAccounts.Entities;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.CashManagement.Infrastructure.Transfers.Repositories;

public sealed class BankTransferRepository : IBankTransferRepository
{
    private readonly AppDbContext _context;

    public BankTransferRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<BankTransfer?> GetByIdAsync(
        Guid transferId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<BankTransfer>()
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(
                t => t.Id == transferId &&
                     t.TenantId == tenantId &&
                     t.CompanyId == companyId,
                cancellationToken);
    }

    public async Task<BankTransfer?> GetForUpdateAsync(
        Guid transferId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        var transfers = await _context.Set<BankTransfer>()
            .FromSqlInterpolated($"""
                SELECT *
                FROM bank_transfers
                WHERE id = {transferId}
                  AND tenant_id = {tenantId}
                  AND company_id = {companyId}
                FOR UPDATE
                """)
            .IgnoreQueryFilters()
            .AsTracking()
            .ToListAsync(cancellationToken);

        return transfers.FirstOrDefault();
    }

    public async Task<bool> ExistsByNumberAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        string transferNumber,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<BankTransfer>()
            .IgnoreQueryFilters()
            .AnyAsync(
                t => t.TenantId == tenantId &&
                     t.CompanyId == companyId &&
                     t.AccountingBookId == accountingBookId &&
                     t.TransferNumber == transferNumber,
                cancellationToken);
    }

    public async Task<bool> BankAccountsAreValidAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid sourceBankAccountId,
        Guid destinationBankAccountId,
        string currencyCode,
        CancellationToken cancellationToken = default)
    {
        var validAccounts = await _context.Set<BankAccount>()
            .IgnoreQueryFilters()
            .Where(a =>
                a.TenantId == tenantId &&
                a.CompanyId == companyId &&
                a.AccountingBookId == accountingBookId &&
                (a.Id == sourceBankAccountId ||
                 a.Id == destinationBankAccountId) &&
                a.Status == BankAccountStatus.Active &&
                a.CurrencyCode == currencyCode)
            .Select(a => a.Id)
            .Distinct()
            .CountAsync(cancellationToken);

        return validAccounts == 2;
    }

    public async Task<IReadOnlyList<BankTransfer>> SearchAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid? sourceBankAccountId = null,
        Guid? destinationBankAccountId = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Set<BankTransfer>()
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(t =>
                t.TenantId == tenantId &&
                t.CompanyId == companyId &&
                t.AccountingBookId == accountingBookId);

        if (sourceBankAccountId.HasValue)
        {
            query = query.Where(
                t => t.SourceBankAccountId == sourceBankAccountId.Value);
        }

        if (destinationBankAccountId.HasValue)
        {
            query = query.Where(
                t => t.DestinationBankAccountId == destinationBankAccountId.Value);
        }

        return await query
            .OrderByDescending(t => t.TransferDate)
            .ThenByDescending(t => t.TransferNumber)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> HasOutstandingTransfersAsync(
        Guid tenantId,
        Guid companyId,
        Guid bankAccountId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Set<BankTransfer>()
            .IgnoreQueryFilters()
            .AnyAsync(x =>
                x.TenantId == tenantId &&
                x.CompanyId == companyId &&
                (x.SourceBankAccountId == bankAccountId ||
                 x.DestinationBankAccountId == bankAccountId) &&
                (x.Status == BankTransferStatus.Draft ||
                 x.Status == BankTransferStatus.PendingApproval),
                cancellationToken);
    }

    public async Task AddAsync(
        BankTransfer transfer,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<BankTransfer>()
            .AddAsync(transfer, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
