namespace Apta.WebApi.Controllers;

[Route("api/v1/simulations")]
[ApiController]
[ApiConventionType(typeof(SimulationsMetadata))]
public sealed class SimulationsController(IDispatcher dispatcher) : ControllerBase
{
    [HttpPost]
    [Authorize]
    [EndpointDescription("simulates offers across administrators based on the provided criteria")]
    public async Task<IActionResult> SimulateAsync([FromBody] SimulationScheme request, CancellationToken cancellation)
    {
        var result = await dispatcher.DispatchAsync(request, cancellation);

        return result switch
        {
            { IsSuccess: true } when result.Data is not null =>
                StatusCode(StatusCodes.Status200OK, result.Data),

            { IsFailure: true } when result.Error == SimulationErrors.CustomerDoesNotExist =>
                StatusCode(StatusCodes.Status404NotFound, result.Error),
        };
    }

    [HttpGet]
    [Authorize]
    [EndpointDescription("searches recorded simulations based on the provided filters")]
    public async Task<IActionResult> FilterSimulationsAsync([FromQuery] SimulationFiltersParameters request, CancellationToken cancellation)
    {
        var result = await dispatcher.DispatchAsync(request, cancellation);

        return result switch
        {
            { IsSuccess: true } when result.Data is not null =>
                StatusCode(StatusCodes.Status200OK, result.Data),
        };
    }
}
