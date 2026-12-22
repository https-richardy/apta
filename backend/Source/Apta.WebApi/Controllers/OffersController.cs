namespace Apta.WebApi.Controllers;

[Route("api/v1/offers")]
[ApiController]
[ApiConventionType(typeof(OffersMetadata))]
public sealed class OffersController(IDispatcher dispatcher) : ControllerBase
{
    [HttpGet]
    [Authorize]
    [EndpointDescription("searches for offers based on the provided filters")]
    public async Task<IActionResult> FilterOffersAsync([FromQuery] OfferFiltersParameters request, CancellationToken cancellation)
    {
        var result = await dispatcher.DispatchAsync(request, cancellation);

        return result switch
        {
            { IsSuccess: true } => StatusCode(StatusCodes.Status200OK, result.Data),
        };
    }

    [HttpPost]
    [Authorize]
    [EndpointDescription("creates an offer from the provided data")]
    public async Task<IActionResult> CreateOfferAsync([FromBody] OfferCreationScheme request, CancellationToken cancellation)
    {
        var result = await dispatcher.DispatchAsync(request, cancellation);

        return result switch
        {
            { IsSuccess: true } when result.Data is not null =>
                StatusCode(StatusCodes.Status201Created, result.Data),

            { IsFailure: true } when result.Error == AdministratorErrors.DoesNotExist =>
                StatusCode(StatusCodes.Status404NotFound, result.Error),
        };
    }

    [HttpPut("{id}")]
    [Authorize]
    [EndpointDescription("updates an offer identified by its unique identifier")]
    public async Task<IActionResult> UpdateOfferAsync([FromRoute] string id, [FromBody] UpdateOfferScheme request, CancellationToken cancellation)
    {
        var result = await dispatcher.DispatchAsync(request with { Id = id }, cancellation);

        return result switch
        {
            { IsSuccess: true } when result.Data is not null =>
                StatusCode(StatusCodes.Status200OK, result.Data),

            { IsFailure: true } when result.Error == OfferErrors.DoesNotExist =>
                StatusCode(StatusCodes.Status404NotFound, result.Error),

            { IsFailure: true } when result.Error == AdministratorErrors.DoesNotExist =>
                StatusCode(StatusCodes.Status404NotFound, result.Error),
        };
    }

    [HttpPatch("{id}/activation")]
    [Authorize]
    [EndpointDescription("activates or inactivates an offer identified by its unique identifier")]
    public async Task<IActionResult> ActivateOfferAsync([FromRoute] string id, [FromBody] OfferActivationScheme request, CancellationToken cancellation)
    {
        var result = await dispatcher.DispatchAsync(request with { Id = id }, cancellation);

        return result switch
        {
            { IsSuccess: true } when result.Data is not null =>
                StatusCode(StatusCodes.Status200OK, result.Data),

            { IsFailure: true } when result.Error == OfferErrors.DoesNotExist =>
                StatusCode(StatusCodes.Status404NotFound, result.Error),
        };
    }

    [HttpDelete("{id}")]
    [Authorize]
    [EndpointDescription("deletes an offer identified by its unique identifier")]
    public async Task<IActionResult> DeleteOfferAsync([FromRoute] OfferDeletionScheme request, CancellationToken cancellation)
    {
        var result = await dispatcher.DispatchAsync(request, cancellation);

        return result switch
        {
            { IsSuccess: true } =>
                StatusCode(StatusCodes.Status204NoContent),

            { IsFailure: true } when result.Error == OfferErrors.DoesNotExist =>
                StatusCode(StatusCodes.Status404NotFound, result.Error),
        };
    }

    [HttpPost("import")]
    [Authorize]
    [Consumes(MediaTypeNames.Multipart.FormData)]
    [EndpointDescription("imports an administrator offer table in batch from a csv file, processed asynchronously through the queue")]
    public async Task<IActionResult> ImportOffersAsync([FromForm] OffersImportScheme request, CancellationToken cancellation)
    {
        var result = await dispatcher.DispatchAsync(request, cancellation);

        return result switch
        {
            { IsSuccess: true } =>
                StatusCode(StatusCodes.Status202Accepted),

            { IsFailure: true } when result.Error == OfferErrors.NoFileContent =>
                StatusCode(StatusCodes.Status422UnprocessableEntity, result.Error),
        };
    }
}
