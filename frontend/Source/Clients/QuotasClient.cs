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
}
