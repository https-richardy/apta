namespace Apta.Infrastructure.Persistence.Configurations;

public sealed class OfferConfiguration : IEntityTypeConfiguration<Offer>
{
    public void Configure(EntityTypeBuilder<Offer> builder)
    {
        builder.HasKey(offer => offer.Id);
        builder.Property(offer => offer.Id)
            .HasMaxLength(64)
            .ValueGeneratedNever();

        builder.Property(offer => offer.AdministratorId)
            .IsRequired()
            .HasMaxLength(64);

        builder.Property(offer => offer.Assets)
            .IsRequired()
            .HasMaxLength(100)
            .HasConversion<string>();

        builder.Property(offer => offer.Bids)
            .IsRequired()
            .HasMaxLength(100)
            .HasConversion<string>();

        builder.Property(offer => offer.Description)
            .IsRequired()
            .HasMaxLength(500)
            .HasDefaultValue(string.Empty);

        builder.Property(offer => offer.TermInMonths)
            .IsRequired();

        builder.Property(offer => offer.MinimumCreditAmount)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(offer => offer.MaximumCreditAmount)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(offer => offer.AdministrationFeeRate)
            .IsRequired()
            .HasPrecision(9, 4);

        builder.Property(offer => offer.AdvanceAdministrationFeeRate)
            .IsRequired()
            .HasPrecision(9, 4);

        builder.Property(offer => offer.ReserveFundRate)
            .IsRequired()
            .HasPrecision(9, 4);

        builder.Property(offer => offer.InsuranceRate)
            .IsRequired()
            .HasPrecision(9, 4);

        builder.Property(offer => offer.CommissionRate)
            .IsRequired()
            .HasPrecision(9, 4);

        builder.Property(offer => offer.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(offer => offer.CreatedAt)
            .IsRequired();

        builder.Property(offer => offer.UpdatedAt)
            .IsRequired();

        builder.Property(offer => offer.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);

        builder.HasOne<Administrator>()
            .WithMany()
            .HasForeignKey(offer => offer.AdministratorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(offer => offer.AdministratorId);
        builder.HasIndex(offer => offer.Assets);
        builder.HasIndex(offer => offer.IsActive);
        builder.HasIndex(offer => offer.CreatedAt);
    }
}
