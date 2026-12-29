namespace Apta.Infrastructure.Persistence.Configurations;

public sealed class AssemblyConfiguration : IEntityTypeConfiguration<Assembly>
{
    public void Configure(EntityTypeBuilder<Assembly> builder)
    {
        builder.HasKey(assembly => assembly.Id);
        builder.Property(assembly => assembly.Id)
            .HasMaxLength(64)
            .ValueGeneratedNever();

        builder.Property(assembly => assembly.QuotaId)
            .IsRequired()
            .HasMaxLength(64);

        builder.Property(assembly => assembly.BidAmount)
            .HasPrecision(18, 2);

        builder.Property(assembly => assembly.Date)
            .IsRequired();

        builder.Property(assembly => assembly.Result)
            .IsRequired()
            .HasMaxLength(100)
            .HasConversion<string>();

        builder.Property(assembly => assembly.CreatedAt)
            .IsRequired();

        builder.Property(assembly => assembly.UpdatedAt)
            .IsRequired();

        builder.Property(assembly => assembly.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);

        builder.HasOne(assembly => assembly.Quota)
            .WithMany()
            .HasForeignKey(assembly => assembly.QuotaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(assembly => new { assembly.QuotaId, assembly.Date });

        builder.Navigation(assembly => assembly.Quota)
            .AutoInclude();
    }
}
