using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Accounting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CreateJournalNumberSequences : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "journal_number_sequences",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accounting_book_id = table.Column<Guid>(type: "uuid", nullable: false),
                    year = table.Column<int>(type: "integer", nullable: false),
                    month = table.Column<int>(type: "integer", nullable: false),
                    last_number = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_journal_number_sequences", x => x.id);
                    table.UniqueConstraint("ak_journal_number_sequences_tenant_id_accounting_book_id_year_", x => new { x.tenant_id, x.accounting_book_id, x.year, x.month });
                    table.CheckConstraint("ck_journal_number_sequences_last_number", "\"last_number\" >= 0");
                    table.CheckConstraint("ck_journal_number_sequences_month", "\"month\" >= 1 AND \"month\" <= 12");
                    table.ForeignKey(
                        name: "fk_journal_number_sequences_accounting_books_tenant_id_account",
                        columns: x => new { x.tenant_id, x.accounting_book_id },
                        principalTable: "accounting_books",
                        principalColumns: new[] { "tenant_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "journal_number_sequences");
        }
    }
}
