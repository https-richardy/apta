namespace Apta.WebUI.Clients;

public sealed class OffersClient(HttpClient httpClient, INotificationService notificationService) : IOffersClient
{
    private readonly HttpClient _httpClient = httpClient;
    private readonly INotificationService _notificationService = notificationService;
    private readonly JsonSerializerOptions _serializer = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public async Task<Result<OfferScheme>> CreateOfferAsync(OfferCreationScheme parameters, CancellationToken cancellation = default)
    {
        var response = await _httpClient.PostAsJsonAsync("/api/v1/offers", parameters, _serializer, cancellation);
        var content = await response.Content.ReadAsStringAsync(cancellation);

        if (!response.IsSuccessStatusCode)
        {
            var error = JsonSerializer.Deserialize<Error>(content, _serializer)!;

            await _notificationService.CloseAllMessageBarsAsync();
            await _notificationService.ShowErrorToastAsync(error.Code, error.Description);

            return error is not null
                ? Result<OfferScheme>.Failure(error)
                : Result<OfferScheme>.Failure(Error.Unknown);
        }

        var offer = JsonSerializer.Deserialize<OfferScheme>(content, _serializer);

        return offer is not null
            ? Result<OfferScheme>.Success(offer)
            : Result<OfferScheme>.Failure(Error.Unknown);
    }

    public async Task<Result<OfferScheme>> UpdateOfferAsync(UpdateOfferScheme parameters, CancellationToken cancellation = default)
    {
        var response = await _httpClient.PutAsJsonAsync($"/api/v1/offers/{parameters.Id}", parameters, _serializer, cancellation);
        var content = await response.Content.ReadAsStringAsync(cancellation);

        if (!response.IsSuccessStatusCode)
        {
            var error = JsonSerializer.Deserialize<Error>(content, _serializer)!;

            await _notificationService.CloseAllMessageBarsAsync();
            await _notificationService.ShowErrorToastAsync(error.Code, error.Description);

            return error is not null
                ? Result<OfferScheme>.Failure(error)
                : Result<OfferScheme>.Failure(Error.Unknown);
        }

        var offer = JsonSerializer.Deserialize<OfferScheme>(content, _serializer);

        return offer is not null
            ? Result<OfferScheme>.Success(offer)
            : Result<OfferScheme>.Failure(Error.Unknown);
    }


    public async Task<Result<OfferScheme>> ActivateOfferAsync(OfferActivationScheme parameters, CancellationToken cancellation = default)
    {
        var response = await _httpClient.PatchAsJsonAsync($"/api/v1/offers/{parameters.Id}/activation", parameters, _serializer, cancellation);
        var content = await response.Content.ReadAsStringAsync(cancellation);

        if (!response.IsSuccessStatusCode)
        {
            var error = JsonSerializer.Deserialize<Error>(content, _serializer)!;

            await _notificationService.CloseAllMessageBarsAsync();
            await _notificationService.ShowErrorToastAsync(error.Code, error.Description);

            return error is not null
                ? Result<OfferScheme>.Failure(error)
                : Result<OfferScheme>.Failure(Error.Unknown);
        }

        var offer = JsonSerializer.Deserialize<OfferScheme>(content, _serializer);

        return offer is not null
            ? Result<OfferScheme>.Success(offer)
            : Result<OfferScheme>.Failure(Error.Unknown);
    }

    public async Task<Result> DeleteOfferAsync(OfferDeletionScheme parameters, CancellationToken cancellation = default)
    {
        var response = await _httpClient.DeleteAsync($"/api/v1/offers/{parameters.Id}", cancellation);

        if (!response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync(cancellation);
            var error = JsonSerializer.Deserialize<Error>(content, _serializer)!;

            await _notificationService.CloseAllMessageBarsAsync();
            await _notificationService.ShowErrorToastAsync(error.Code, error.Description);

            return error is not null
                ? Result.Failure(error)
                : Result.Failure(Error.Unknown);
        }

        return Result.Success();
    }

    public async Task<Result<Pagination<OfferScheme>>> GetOffersAsync(OfferFiltersParameters parameters, CancellationToken cancellation = default)
    {
        var queryString = QueryParametersParser.ToQueryString(parameters);

        var response = await _httpClient.GetAsync($"/api/v1/offers?{queryString}", cancellation);
        var content = await response.Content.ReadAsStringAsync(cancellation);

        if (!response.IsSuccessStatusCode)
        {
            return Result<Pagination<OfferScheme>>.Failure(Error.Unknown);
        }

        var offers = JsonSerializer.Deserialize<Pagination<OfferScheme>>(content, _serializer);

        return offers is null
            ? Result<Pagination<OfferScheme>>.Failure(Error.Unknown)
            : Result<Pagination<OfferScheme>>.Success(offers);
    }

    public async Task<Result> ImportOffersAsync(OffersImportScheme parameters, CancellationToken cancellation = default)
    {
        using var payload = new MultipartFormDataContent();
        using var file = new StreamContent(parameters.Content);

        file.Headers.ContentType = new MediaTypeHeaderValue(MediaTypeNames.Text.Csv);

        payload.Add(new StringContent(parameters.AdministratorId), "administratorId");
        payload.Add(file, "file", parameters.FileName);

        var response = await _httpClient.PostAsync("/api/v1/offers/import", payload, cancellation);

        if (!response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync(cancellation);
            var error = JsonSerializer.Deserialize<Error>(content, _serializer)!;

            await _notificationService.CloseAllMessageBarsAsync();
            await _notificationService.ShowErrorToastAsync(error.Code, error.Description);

            return error is not null
                ? Result.Failure(error)
                : Result.Failure(Error.Unknown);
        }

        return Result.Success();
    }
}
