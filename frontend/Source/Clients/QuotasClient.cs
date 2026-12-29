namespace Apta.WebUI.Clients;

public sealed class QuotasClient(HttpClient httpClient, INotificationService notificationService) : IQuotasClient
{
    private readonly HttpClient _httpClient = httpClient;
    private readonly INotificationService _notificationService = notificationService;
    private readonly JsonSerializerOptions _serializer = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public async Task<Result<Pagination<QuotaScheme>>> GetQuotasAsync(QuotaFiltersParameters parameters, CancellationToken cancellation = default)
    {
        var queryString = QueryParametersParser.ToQueryString(parameters);

        var response = await _httpClient.GetAsync($"/api/v1/quotas?{queryString}", cancellation);
        var content = await response.Content.ReadAsStringAsync(cancellation);

        if (!response.IsSuccessStatusCode)
        {
            return Result<Pagination<QuotaScheme>>.Failure(Error.Unknown);
        }

        var quotas = JsonSerializer.Deserialize<Pagination<QuotaScheme>>(content, _serializer);

        return quotas is null
            ? Result<Pagination<QuotaScheme>>.Failure(Error.Unknown)
            : Result<Pagination<QuotaScheme>>.Success(quotas);
    }

    public async Task<Result<QuotaScheme>> CreateQuotaAsync(QuotaCreationScheme parameters, CancellationToken cancellation = default)
    {
        var response = await _httpClient.PostAsJsonAsync("/api/v1/quotas", parameters, _serializer, cancellation);
        var content = await response.Content.ReadAsStringAsync(cancellation);

        if (!response.IsSuccessStatusCode)
        {
            var error = JsonSerializer.Deserialize<Error>(content, _serializer)!;

            await _notificationService.CloseAllMessageBarsAsync();
            await _notificationService.ShowErrorToastAsync(error.Code, error.Description);

            return error is not null
                ? Result<QuotaScheme>.Failure(error)
                : Result<QuotaScheme>.Failure(Error.Unknown);
        }

        var quota = JsonSerializer.Deserialize<QuotaScheme>(content, _serializer);

        return quota is not null
            ? Result<QuotaScheme>.Success(quota)
            : Result<QuotaScheme>.Failure(Error.Unknown);
    }

    public async Task<Result<QuotaScheme>> UpdateQuotaStatusAsync(QuotaStatusUpdateScheme parameters, CancellationToken cancellation = default)
    {
        var response = await _httpClient.PatchAsJsonAsync($"/api/v1/quotas/{parameters.Id}/status", parameters, _serializer, cancellation);
        var content = await response.Content.ReadAsStringAsync(cancellation);

        if (!response.IsSuccessStatusCode)
        {
            var error = JsonSerializer.Deserialize<Error>(content, _serializer)!;

            await _notificationService.CloseAllMessageBarsAsync();
            await _notificationService.ShowErrorToastAsync(error.Code, error.Description);

            return error is not null
                ? Result<QuotaScheme>.Failure(error)
                : Result<QuotaScheme>.Failure(Error.Unknown);
        }

        var quota = JsonSerializer.Deserialize<QuotaScheme>(content, _serializer);

        return quota is not null
            ? Result<QuotaScheme>.Success(quota)
            : Result<QuotaScheme>.Failure(Error.Unknown);
    }

    public async Task<Result<Pagination<InstallmentScheme>>> GetInstallmentsAsync(InstallmentFiltersParameters parameters, CancellationToken cancellation = default)
    {
        var queryString = QueryParametersParser.ToQueryString(parameters);

        var response = await _httpClient.GetAsync($"/api/v1/quotas/{parameters.QuotaId}/installments?{queryString}", cancellation);
        var content = await response.Content.ReadAsStringAsync(cancellation);

        if (!response.IsSuccessStatusCode)
        {
            return Result<Pagination<InstallmentScheme>>.Failure(Error.Unknown);
        }

        var installments = JsonSerializer.Deserialize<Pagination<InstallmentScheme>>(content, _serializer);

        return installments is null
            ? Result<Pagination<InstallmentScheme>>.Failure(Error.Unknown)
            : Result<Pagination<InstallmentScheme>>.Success(installments);
    }

    public async Task<Result<Pagination<InstallmentScheme>>> GetDueInstallmentsAsync(DueInstallmentsParameters parameters, CancellationToken cancellation = default)
    {
        var queryString = QueryParametersParser.ToQueryString(parameters);

        var response = await _httpClient.GetAsync($"/api/v1/quotas/installments/due?{queryString}", cancellation);
        var content = await response.Content.ReadAsStringAsync(cancellation);

        if (!response.IsSuccessStatusCode)
        {
            return Result<Pagination<InstallmentScheme>>.Failure(Error.Unknown);
        }

        var installments = JsonSerializer.Deserialize<Pagination<InstallmentScheme>>(content, _serializer);

        return installments is null
            ? Result<Pagination<InstallmentScheme>>.Failure(Error.Unknown)
            : Result<Pagination<InstallmentScheme>>.Success(installments);
    }

    public async Task<Result<InstallmentScheme>> PayInstallmentAsync(InstallmentPaymentScheme parameters, CancellationToken cancellation = default)
    {
        var response = await _httpClient.PatchAsJsonAsync($"/api/v1/quotas/installments/{parameters.Id}/payment", parameters, _serializer, cancellation);
        var content = await response.Content.ReadAsStringAsync(cancellation);

        if (!response.IsSuccessStatusCode)
        {
            var error = JsonSerializer.Deserialize<Error>(content, _serializer)!;

            await _notificationService.CloseAllMessageBarsAsync();
            await _notificationService.ShowErrorToastAsync(error.Code, error.Description);

            return error is not null
                ? Result<InstallmentScheme>.Failure(error)
                : Result<InstallmentScheme>.Failure(Error.Unknown);
        }

        var installment = JsonSerializer.Deserialize<InstallmentScheme>(content, _serializer);

        return installment is not null
            ? Result<InstallmentScheme>.Success(installment)
            : Result<InstallmentScheme>.Failure(Error.Unknown);
    }
    public async Task<Result<Pagination<AssemblyScheme>>> GetAssembliesAsync(AssemblyFiltersParameters parameters, CancellationToken cancellation = default)
    {
        var queryString = QueryParametersParser.ToQueryString(parameters);

        var response = await _httpClient.GetAsync($"/api/v1/quotas/{parameters.QuotaId}/assemblies?{queryString}", cancellation);
        var content = await response.Content.ReadAsStringAsync(cancellation);

        if (!response.IsSuccessStatusCode)
        {
            return Result<Pagination<AssemblyScheme>>.Failure(Error.Unknown);
        }

        var assemblies = JsonSerializer.Deserialize<Pagination<AssemblyScheme>>(content, _serializer);

        return assemblies is null
            ? Result<Pagination<AssemblyScheme>>.Failure(Error.Unknown)
            : Result<Pagination<AssemblyScheme>>.Success(assemblies);
    }

    public async Task<Result<AssemblyScheme>> CreateAssemblyAsync(AssemblyCreationScheme parameters, CancellationToken cancellation = default)
    {
        var response = await _httpClient.PostAsJsonAsync($"/api/v1/quotas/{parameters.QuotaId}/assemblies", parameters, _serializer, cancellation);
        var content = await response.Content.ReadAsStringAsync(cancellation);

        if (!response.IsSuccessStatusCode)
        {
            var error = JsonSerializer.Deserialize<Error>(content, _serializer)!;

            await _notificationService.CloseAllMessageBarsAsync();
            await _notificationService.ShowErrorToastAsync(error.Code, error.Description);

            return error is not null
                ? Result<AssemblyScheme>.Failure(error)
                : Result<AssemblyScheme>.Failure(Error.Unknown);
        }

        var assembly = JsonSerializer.Deserialize<AssemblyScheme>(content, _serializer);

        return assembly is not null
            ? Result<AssemblyScheme>.Success(assembly)
            : Result<AssemblyScheme>.Failure(Error.Unknown);
    }
}

