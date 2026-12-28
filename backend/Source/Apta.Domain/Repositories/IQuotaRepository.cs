namespace Apta.Domain.Repositories;

public interface IQuotaRepository : IAggregateCollection<Quota>
{
    public Task<IReadOnlyCollection<Quota>> FilterQuotasAsync(
        QuotaFilters filters,
        CancellationToken cancellation = default
    );

    public Task<System.Numerics.BigInteger> CountQuotasAsync(
        QuotaFilters filters,
        CancellationToken cancellation = default
    );
}
