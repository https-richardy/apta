namespace Apta.Infrastructure.Persistence.Configurations;

public sealed class ProposalConfiguration : IEntityTypeConfiguration<Proposal>
{
    public void Configure(EntityTypeBuilder<Proposal> builder)
    {
        builder.HasKey(proposal => proposal.Id);
        builder.Property(proposal => proposal.Id)
            .HasMaxLength(64)
            .ValueGeneratedNever();

        builder.Property(proposal => proposal.CustomerId)
            .IsRequired()
            .HasMaxLength(64);

        builder.Property(proposal => proposal.CustomerName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(proposal => proposal.AdministratorId)
            .IsRequired()
            .HasMaxLength(64);

        builder.Property(proposal => proposal.AdministratorName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(proposal => proposal.OfferId)
            .IsRequired()
            .HasMaxLength(64);

        builder.Property(proposal => proposal.Description)
            .IsRequired()
            .HasMaxLength(500)
            .HasDefaultValue(string.Empty);

        builder.Property(proposal => proposal.Asset)
            .IsRequired()
            .HasMaxLength(100)
            .HasConversion<string>();

        builder.Property(proposal => proposal.Bids)
            .IsRequired()
            .HasMaxLength(100)
            .HasConversion<string>();

        builder.Property(proposal => proposal.Stage)
            .IsRequired()
            .HasMaxLength(100)
            .HasConversion<string>();

        builder.Property(proposal => proposal.TermInMonths)
            .IsRequired();

        builder.Property(proposal => proposal.CreditAmount)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(proposal => proposal.AdministrationFeeRate)
            .IsRequired()
            .HasPrecision(9, 4);

        builder.Property(proposal => proposal.AdvanceAdministrationFeeRate)
            .IsRequired()
            .HasPrecision(9, 4);

        builder.Property(proposal => proposal.ReserveFundRate)
            .IsRequired()
            .HasPrecision(9, 4);

        builder.Property(proposal => proposal.InsuranceRate)
            .IsRequired()
            .HasPrecision(9, 4);

        builder.Property(proposal => proposal.CommissionRate)
            .IsRequired()
            .HasPrecision(9, 4);

        builder.Property(proposal => proposal.CommonFund)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(proposal => proposal.AdministrationFee)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(proposal => proposal.AdvanceAdministrationFee)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(proposal => proposal.ReserveFund)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(proposal => proposal.Insurance)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(proposal => proposal.Installment)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(proposal => proposal.TotalCost)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(proposal => proposal.Commission)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(proposal => proposal.CreatedAt)
            .IsRequired();

        builder.Property(proposal => proposal.UpdatedAt)
            .IsRequired();

        builder.Property(proposal => proposal.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);

        builder.HasOne<Customer>()
            .WithMany()
            .HasForeignKey(proposal => proposal.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Administrator>()
            .WithMany()
            .HasForeignKey(proposal => proposal.AdministratorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Offer>()
            .WithMany()
            .HasForeignKey(proposal => proposal.OfferId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(proposal => proposal.CustomerId);
        builder.HasIndex(proposal => proposal.AdministratorId);
        builder.HasIndex(proposal => proposal.OfferId);
        builder.HasIndex(proposal => proposal.Stage);
        builder.HasIndex(proposal => proposal.CreatedAt);
    }
}
