namespace Apta.WebUI.Clients;

public sealed class ProposalsClient(HttpClient httpClient, INotificationService notificationService) : IProposalsClient
{
    private readonly HttpClient _httpClient = httpClient;
    private readonly INotificationService _notificationService = notificationService;
    private readonly JsonSerializerOptions _serializer = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public async Task<Result<ProposalScheme>> CreateProposalAsync(ProposalCreationScheme parameters, CancellationToken cancellation = default)
    {
        var response = await _httpClient.PostAsJsonAsync("/api/v1/proposals", parameters, _serializer, cancellation);
        var content = await response.Content.ReadAsStringAsync(cancellation);

        if (!response.IsSuccessStatusCode)
        {
            var error = JsonSerializer.Deserialize<Error>(content, _serializer)!;

            await _notificationService.CloseAllMessageBarsAsync();
            await _notificationService.ShowErrorToastAsync(error.Code, error.Description);

            return error is not null
                ? Result<ProposalScheme>.Failure(error)
                : Result<ProposalScheme>.Failure(Error.Unknown);
        }

        var proposal = JsonSerializer.Deserialize<ProposalScheme>(content, _serializer);

        return proposal is not null
            ? Result<ProposalScheme>.Success(proposal)
            : Result<ProposalScheme>.Failure(Error.Unknown);
    }

    public async Task<Result<Pagination<ProposalScheme>>> GetProposalsAsync(ProposalFiltersParameters parameters, CancellationToken cancellation = default)
    {
        var queryString = QueryParametersParser.ToQueryString(parameters);

        var response = await _httpClient.GetAsync($"/api/v1/proposals?{queryString}", cancellation);
        var content = await response.Content.ReadAsStringAsync(cancellation);

        if (!response.IsSuccessStatusCode)
        {
            return Result<Pagination<ProposalScheme>>.Failure(Error.Unknown);
        }

        var proposals = JsonSerializer.Deserialize<Pagination<ProposalScheme>>(content, _serializer);

        return proposals is null
            ? Result<Pagination<ProposalScheme>>.Failure(Error.Unknown)
            : Result<Pagination<ProposalScheme>>.Success(proposals);
    }

    public async Task<Result<ProposalScheme>> UpdateProposalStageAsync(ProposalStageUpdateScheme parameters, CancellationToken cancellation = default)
    {
        var response = await _httpClient.PatchAsJsonAsync($"/api/v1/proposals/{parameters.Id}/stage", parameters, _serializer, cancellation);
        var content = await response.Content.ReadAsStringAsync(cancellation);

        if (!response.IsSuccessStatusCode)
        {
            var error = JsonSerializer.Deserialize<Error>(content, _serializer)!;

            await _notificationService.CloseAllMessageBarsAsync();
            await _notificationService.ShowErrorToastAsync(error.Code, error.Description);

            return error is not null
                ? Result<ProposalScheme>.Failure(error)
                : Result<ProposalScheme>.Failure(Error.Unknown);
        }

        var proposal = JsonSerializer.Deserialize<ProposalScheme>(content, _serializer);

        return proposal is not null
            ? Result<ProposalScheme>.Success(proposal)
            : Result<ProposalScheme>.Failure(Error.Unknown);
    }
}
