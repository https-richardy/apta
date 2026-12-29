namespace Apta.Domain.Repositories;

public interface IInstallmentRepository : IAggregateCollection<Installment>
{
    public Task<IReadOnlyCollection<Installment>> FilterInstallmentsAsync(
        InstallmentFilters filters,
        CancellationToken cancellation = default
    );

    public Task<System.Numerics.BigInteger> CountInstallmentsAsync(
        InstallmentFilters filters,
        CancellationToken cancellation = default
    );
}
