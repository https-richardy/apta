namespace Apta.Domain.Repositories;

public interface IAssemblyRepository : IAggregateCollection<Assembly>
{
    public Task<IReadOnlyCollection<Assembly>> FilterAssembliesAsync(
        AssemblyFilters filters,
        CancellationToken cancellation = default
    );

    public Task<System.Numerics.BigInteger> CountAssembliesAsync(
        AssemblyFilters filters,
        CancellationToken cancellation = default
    );
}
