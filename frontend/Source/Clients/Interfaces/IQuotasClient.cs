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

    public Task<Result<Pagination<InstallmentScheme>>> GetInstallmentsAsync(
        InstallmentFiltersParameters parameters,
        CancellationToken cancellation = default
    );

    public Task<Result<Pagination<InstallmentScheme>>> GetDueInstallmentsAsync(
        DueInstallmentsParameters parameters,
        CancellationToken cancellation = default
    );

    public Task<Result<InstallmentScheme>> PayInstallmentAsync(
        InstallmentPaymentScheme parameters,
        CancellationToken cancellation = default
    );

    public Task<Result<Pagination<AssemblyScheme>>> GetAssembliesAsync(
        AssemblyFiltersParameters parameters,
        CancellationToken cancellation = default
    );

    public Task<Result<AssemblyScheme>> CreateAssemblyAsync(
        AssemblyCreationScheme parameters,
        CancellationToken cancellation = default
    );
}
