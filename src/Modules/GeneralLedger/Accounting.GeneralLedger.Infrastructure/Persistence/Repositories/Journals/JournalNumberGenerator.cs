
using Accounting.GeneralLedger.Domain.Journals.Interfaces;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.GeneralLedger.Infrastructure.Persistence.Repositories.Journals;

public sealed class JournalNumberGenerator : IJournalNumberGenerator
{
    private readonly AppDbContext _context;

    public JournalNumberGenerator(AppDbContext context)
    {
        _context = context;
    }

    public async Task<string> GenerateNextAsync(
        Guid tenantId,
        Guid accountingBookId,
        DateOnly journalDate,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException("Tenant ID is required.");

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID is required.");

        var year = journalDate.Year;
        var month = journalDate.Month;

        const string sql = """
            INSERT INTO journal_number_sequences
                (id, tenant_id, accounting_book_id, year, month, last_number)
            VALUES
                (@id, @tenantId, @accountingBookId, @year, @month, 1)
            ON CONFLICT (tenant_id, accounting_book_id, year, month)
            DO UPDATE SET
                last_number = journal_number_sequences.last_number + 1
            RETURNING last_number AS "Value";
            """;

        var parameters = new object[]
        {
            new Npgsql.NpgsqlParameter("id", Guid.NewGuid()),
            new Npgsql.NpgsqlParameter("tenantId", tenantId),
            new Npgsql.NpgsqlParameter("accountingBookId", accountingBookId),
            new Npgsql.NpgsqlParameter("year", year),
            new Npgsql.NpgsqlParameter("month", month)
        };

        var query = _context.Database.SqlQueryRaw<long>(
            sql,
            parameters);

        await using var enumerator = query
            .AsAsyncEnumerable()
            .GetAsyncEnumerator(cancellationToken);

        if (!await enumerator.MoveNextAsync())
        {
            throw new InvalidOperationException(
                "Failed to generate the next journal number.");
        }

        var nextNumber = enumerator.Current;

        return $"JV-{year:D4}-{month:D2}-{nextNumber:D6}";
    }
}
