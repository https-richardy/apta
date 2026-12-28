namespace Apta.Infrastructure.Persistence.Configurations;

public sealed class SimulationConfiguration : IEntityTypeConfiguration<Simulation>
{
    public void Configure(EntityTypeBuilder<Simulation> builder)
    {
        builder.HasKey(simulation => simulation.Id);
        builder.Property(simulation => simulation.Id)
            .HasMaxLength(64)
            .ValueGeneratedNever();

        builder.Property(simulation => simulation.CustomerId)
            .HasMaxLength(64);

        builder.Property(simulation => simulation.CustomerName)
            .HasMaxLength(200);

        builder.Property(simulation => simulation.Asset)
            .IsRequired()
            .HasMaxLength(100)
            .HasConversion<string>();

        builder.Property(simulation => simulation.TermInMonths);

        builder.Property(simulation => simulation.CreditAmount)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(simulation => simulation.MaximumInstallment)
            .HasPrecision(18, 2);

        builder.Property(simulation => simulation.ExpiresAt);

        builder.Property(simulation => simulation.CreatedAt)
            .IsRequired();

        builder.Property(simulation => simulation.UpdatedAt)
            .IsRequired();

        builder.Property(simulation => simulation.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);

        builder.OwnsMany(simulation => simulation.Offers, offers =>
        {
            offers.ToTable("SimulationOffers");

            offers.WithOwner()
                .HasForeignKey("SimulationId");

            offers.Property<int>("Id")
                .ValueGeneratedOnAdd();

            offers.HasKey("Id");

            offers.Property(offer => offer.OfferId)
                .IsRequired()
                .HasMaxLength(64);

            offers.Property(offer => offer.AdministratorId)
                .IsRequired()
                .HasMaxLength(64);

            offers.Property(offer => offer.AdministratorName)
                .IsRequired()
                .HasMaxLength(200);

            offers.Property(offer => offer.Description)
                .IsRequired()
                .HasMaxLength(500)
                .HasDefaultValue(string.Empty);

            offers.Property(offer => offer.Asset)
                .IsRequired()
                .HasMaxLength(100)
                .HasConversion<string>();

            offers.Property(offer => offer.Bids)
                .IsRequired()
                .HasMaxLength(100)
                .HasConversion<string>();

            offers.Property(offer => offer.Position)
                .IsRequired();

            offers.Property(offer => offer.TermInMonths)
                .IsRequired();

            offers.Property(offer => offer.CreditAmount)
                .IsRequired()
                .HasPrecision(18, 2);

            offers.Property(offer => offer.AdministrationFeeRate)
                .IsRequired()
                .HasPrecision(9, 4);

            offers.Property(offer => offer.AdvanceAdministrationFeeRate)
                .IsRequired()
                .HasPrecision(9, 4);

            offers.Property(offer => offer.ReserveFundRate)
                .IsRequired()
                .HasPrecision(9, 4);

            offers.Property(offer => offer.InsuranceRate)
                .IsRequired()
                .HasPrecision(9, 4);

            offers.Property(offer => offer.CommissionRate)
                .IsRequired()
                .HasPrecision(9, 4);

            offers.Property(offer => offer.CommonFund)
                .IsRequired()
                .HasPrecision(18, 2);

            offers.Property(offer => offer.AdministrationFee)
                .IsRequired()
                .HasPrecision(18, 2);

            offers.Property(offer => offer.AdvanceAdministrationFee)
                .IsRequired()
                .HasPrecision(18, 2);

            offers.Property(offer => offer.ReserveFund)
                .IsRequired()
                .HasPrecision(18, 2);

            offers.Property(offer => offer.Insurance)
                .IsRequired()
                .HasPrecision(18, 2);

            offers.Property(offer => offer.Installment)
                .IsRequired()
                .HasPrecision(18, 2);

            offers.Property(offer => offer.TotalCost)
                .IsRequired()
                .HasPrecision(18, 2);

            offers.Property(offer => offer.Commission)
                .IsRequired()
                .HasPrecision(18, 2);
        });

        builder.HasOne<Customer>()
            .WithMany()
            .HasForeignKey(simulation => simulation.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(simulation => simulation.CustomerId);
        builder.HasIndex(simulation => simulation.Asset);
        builder.HasIndex(simulation => simulation.ExpiresAt);
        builder.HasIndex(simulation => simulation.CreatedAt);
    }
}
