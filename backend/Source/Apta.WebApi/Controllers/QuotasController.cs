namespace Apta.WebApi.Controllers;

[Route("api/v1/quotas")]
[ApiController]
[ApiConventionType(typeof(QuotasMetadata))]
public sealed class QuotasController(IDispatcher dispatcher) : ControllerBase
{
    [HttpGet]
    [Authorize]
    [EndpointDescription("searches for quotas in the office portfolio based on the provided filters")]
    public async Task<IActionResult> FilterQuotasAsync([FromQuery] QuotaFiltersParameters request, CancellationToken cancellation)
    {
        var result = await dispatcher.DispatchAsync(request, cancellation);

        return result switch
        {
            { IsSuccess: true } => StatusCode(StatusCodes.Status200OK, result.Data),
        };
    }

    [HttpPost]
    [Authorize]
    [EndpointDescription("creates the quota born from a formalized proposal with the group and number assigned by the administrator")]
    public async Task<IActionResult> CreateQuotaAsync([FromBody] QuotaCreationScheme request, CancellationToken cancellation)
    {
        var result = await dispatcher.DispatchAsync(request, cancellation);

        return result switch
        {
            { IsSuccess: true } when result.Data is not null =>
                StatusCode(StatusCodes.Status201Created, result.Data),

            { IsFailure: true } when result.Error == ProposalErrors.DoesNotExist =>
                StatusCode(StatusCodes.Status404NotFound, result.Error),
        };
    }

    [HttpPatch("{id}/status")]
    [Authorize]
    [EndpointDescription("updates the status of a quota identified by its unique identifier to the provided status")]
    public async Task<IActionResult> UpdateQuotaStatusAsync([FromRoute] string id, [FromBody] QuotaStatusUpdateScheme request, CancellationToken cancellation)
    {
        var result = await dispatcher.DispatchAsync(request with { Id = id }, cancellation);

        return result switch
        {
            { IsSuccess: true } when result.Data is not null =>
                StatusCode(StatusCodes.Status200OK, result.Data),

            { IsFailure: true } when result.Error == QuotaErrors.DoesNotExist =>
                StatusCode(StatusCodes.Status404NotFound, result.Error),

        };
    }
}
