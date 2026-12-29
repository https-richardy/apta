namespace Apta.Infrastructure.Persistence;

public sealed class DatabaseContext(DbContextOptions<DatabaseContext> options) : DbContext(options)
{
    public DbSet<Administrator> Administrators { get; private set; }
    public DbSet<Customer> Customers { get; private set; }
    public DbSet<Offer> Offers { get; private set; }
    public DbSet<Proposal> Proposals { get; private set; }
    public DbSet<Quota> Quotas { get; private set; }
    public DbSet<Installment> Installments { get; private set; }
    public DbSet<Assembly> Assemblies { get; private set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        /* https://learn.microsoft.com/en-us/ef/core/modeling/ */
        builder.ApplyConfigurationsFromAssembly(GetType().Assembly);
    }
}
