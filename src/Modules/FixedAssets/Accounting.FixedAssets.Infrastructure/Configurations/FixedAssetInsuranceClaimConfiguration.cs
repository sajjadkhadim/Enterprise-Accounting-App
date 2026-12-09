
using Accounting.FixedAssets.Domain.Insurance.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.FixedAssets.Infrastructure.Configurations;

public sealed class FixedAssetInsuranceClaimConfiguration
    : IEntityTypeConfiguration<FixedAssetInsuranceClaim>
{
    public void Configure(EntityTypeBuilder<FixedAssetInsuranceClaim> builder)
    {
        builder.ToTable("fixed_asset_insurance_claims");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.ClaimNumber)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.IncidentDescription)
            .HasMaxLength(2000)
            .IsRequired();

        builder.Property(x => x.ClaimedAmount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(x => x.ApprovedAmount)
            .HasPrecision(18, 2);

        builder.Property(x => x.SettledAmount)
            .HasPrecision(18, 2);

        builder.Property(x => x.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.InsurerReference)
            .HasMaxLength(100);

        builder.Property(x => x.ResolutionNotes)
            .HasMaxLength(2000);

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();

        builder.Property(x => x.ApprovalJournalEntryId);

        builder.Property(x => x.SettlementJournalEntryId);

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.ClaimNumber
        }).IsUnique();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.InsurancePolicyId,
            x.Status
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.FixedAssetId,
            x.IncidentDate
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.ApprovalJournalEntryId
        })
        .IsUnique()
        .HasFilter("approval_journal_entry_id IS NOT NULL");

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CompanyId,
            x.AccountingBookId,
            x.SettlementJournalEntryId
        })
        .IsUnique()
        .HasFilter("settlement_journal_entry_id IS NOT NULL");
        
        builder.HasOne<FixedAssetInsurancePolicy>()
            .WithMany()
            .HasForeignKey(x => x.InsurancePolicyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
