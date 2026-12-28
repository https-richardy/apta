namespace Apta.Infrastructure.Persistence.Configurations;

public sealed class QuotaConfiguration : IEntityTypeConfiguration<Quota>
{
    public void Configure(EntityTypeBuilder<Quota> builder)
    {
        builder.HasKey(quota => quota.Id);
        builder.Property(quota => quota.Id)
            .HasMaxLength(64)
            .ValueGeneratedNever();

        builder.Property(quota => quota.ProposalId)
            .IsRequired()
            .HasMaxLength(64);

        builder.Property(quota => quota.Group)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(quota => quota.Number)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(quota => quota.Status)
            .IsRequired()
            .HasMaxLength(100)
            .HasConversion<string>();

        builder.Property(quota => quota.CreatedAt)
            .IsRequired();

        builder.Property(quota => quota.UpdatedAt)
            .IsRequired();

        builder.Property(quota => quota.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);

        builder.HasOne(quota => quota.Proposal)
            .WithMany()
            .HasForeignKey(quota => quota.ProposalId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(quota => quota.ProposalId)
            .IsUnique();

        builder.HasIndex(quota => quota.Status);
        builder.HasIndex(quota => quota.CreatedAt);

        builder.Navigation(quota => quota.Proposal)
            .AutoInclude();
    }
}
