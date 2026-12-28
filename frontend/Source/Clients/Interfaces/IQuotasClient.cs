namespace Apta.WebUI.Clients.Interfaces;

public interface IQuotasClient
{
    public Task<Result<Pagination<QuotaScheme>>> GetQuotasAsync(
        QuotaFiltersParameters parameters,
        CancellationToken cancellation = default
    );

    public Task<Result<QuotaScheme>> CreateQuotaAsync(
        QuotaCreationScheme parameters,
        CancellationToken cancellation = default
    );

    public Task<Result<QuotaScheme>> UpdateQuotaStatusAsync(
        QuotaStatusUpdateScheme parameters,
        CancellationToken cancellation = default
    );
}
