namespace Apta.Infrastructure.Persistence.Configurations;

public sealed class InstallmentConfiguration : IEntityTypeConfiguration<Installment>
{
    public void Configure(EntityTypeBuilder<Installment> builder)
    {
        builder.HasKey(installment => installment.Id);
        builder.Property(installment => installment.Id)
            .HasMaxLength(64)
            .ValueGeneratedNever();

        builder.Property(installment => installment.QuotaId)
            .IsRequired()
            .HasMaxLength(64);

        builder.Property(installment => installment.Number)
            .IsRequired();

        builder.Property(installment => installment.Amount)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(installment => installment.DueDate)
            .IsRequired();

        builder.Property(installment => installment.PaidAt);

        builder.Property(installment => installment.CreatedAt)
            .IsRequired();

        builder.Property(installment => installment.UpdatedAt)
            .IsRequired();

        builder.Property(installment => installment.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Ignore(installment => installment.Status);

        builder.HasOne(installment => installment.Quota)
            .WithMany()
            .HasForeignKey(installment => installment.QuotaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(installment => new { installment.QuotaId, installment.Number })
            .IsUnique();

        builder.HasIndex(installment => installment.DueDate);

        builder.Navigation(installment => installment.Quota)
            .AutoInclude();
    }
}
