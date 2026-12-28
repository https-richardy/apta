namespace Apta.WebUI.Clients;

public sealed class SimulationsClient(HttpClient httpClient, INotificationService notificationService) : ISimulationsClient
{
    private readonly HttpClient _httpClient = httpClient;
    private readonly INotificationService _notificationService = notificationService;
    private readonly JsonSerializerOptions _serializer = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public async Task<Result<SimulationResultScheme>> SimulateAsync(SimulationScheme parameters, CancellationToken cancellation = default)
    {
        var response = await _httpClient.PostAsJsonAsync("/api/v1/simulations", parameters, _serializer, cancellation);
        var content = await response.Content.ReadAsStringAsync(cancellation);

        if (!response.IsSuccessStatusCode)
        {
            var error = JsonSerializer.Deserialize<Error>(content, _serializer)!;

            await _notificationService.CloseAllMessageBarsAsync();
            await _notificationService.ShowErrorToastAsync(error.Code, error.Description);

            return error is not null
                ? Result<SimulationResultScheme>.Failure(error)
                : Result<SimulationResultScheme>.Failure(Error.Unknown);
        }

        var result = JsonSerializer.Deserialize<SimulationResultScheme>(content, _serializer);

        return result is not null
            ? Result<SimulationResultScheme>.Success(result)
            : Result<SimulationResultScheme>.Failure(Error.Unknown);
    }

    public async Task<Result<Pagination<SimulationResultScheme>>> GetSimulationsAsync(SimulationFiltersParameters parameters, CancellationToken cancellation = default)
    {
        var queryString = QueryParametersParser.ToQueryString(parameters);

        var response = await _httpClient.GetAsync($"/api/v1/simulations?{queryString}", cancellation);
        var content = await response.Content.ReadAsStringAsync(cancellation);

        if (!response.IsSuccessStatusCode)
        {
            return Result<Pagination<SimulationResultScheme>>.Failure(Error.Unknown);
        }

        var simulations = JsonSerializer.Deserialize<Pagination<SimulationResultScheme>>(content, _serializer);

        return simulations is null
            ? Result<Pagination<SimulationResultScheme>>.Failure(Error.Unknown)
            : Result<Pagination<SimulationResultScheme>>.Success(simulations);
    }
}
