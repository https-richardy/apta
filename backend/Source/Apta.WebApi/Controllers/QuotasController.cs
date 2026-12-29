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

    [HttpGet("{id}/installments")]
    [Authorize]
    [EndpointDescription("searches for the installment schedule of a quota identified by its unique identifier")]
    public async Task<IActionResult> FilterInstallmentsAsync([FromRoute] string id, [FromQuery] InstallmentFiltersParameters request, CancellationToken cancellation)
    {
        var result = await dispatcher.DispatchAsync(request with { QuotaId = id }, cancellation);

        return result switch
        {
            { IsSuccess: true } => StatusCode(StatusCodes.Status200OK, result.Data),
        };
    }

    [HttpGet("installments/due")]
    [Authorize]
    [EndpointDescription("searches for the installments due in the next days and the overdue ones in the office portfolio")]
    public async Task<IActionResult> FilterDueInstallmentsAsync([FromQuery] DueInstallmentsParameters request, CancellationToken cancellation)
    {
        var result = await dispatcher.DispatchAsync(request, cancellation);

        return result switch
        {
            { IsSuccess: true } => StatusCode(StatusCodes.Status200OK, result.Data),
        };
    }

    [HttpPatch("installments/{id}/payment")]
    [Authorize]
    [EndpointDescription("marks an installment identified by its unique identifier as paid on the provided date")]
    public async Task<IActionResult> PayInstallmentAsync([FromRoute] string id, [FromBody] InstallmentPaymentScheme request, CancellationToken cancellation)
    {
        var result = await dispatcher.DispatchAsync(request with { Id = id }, cancellation);

        return result switch
        {
            { IsSuccess: true } when result.Data is not null =>
                StatusCode(StatusCodes.Status200OK, result.Data),

            { IsFailure: true } when result.Error == InstallmentErrors.DoesNotExist =>
                StatusCode(StatusCodes.Status404NotFound, result.Error),
        };
    }


    [HttpPost("{id}/assemblies")]
    [Authorize]
    [EndpointDescription("registers the monthly assembly of a quota identified by its unique identifier, contemplating the quota when the result is a contemplation")]
    public async Task<IActionResult> CreateAssemblyAsync([FromRoute] string id, [FromBody] AssemblyCreationScheme request, CancellationToken cancellation)
    {
        var result = await dispatcher.DispatchAsync(request with { QuotaId = id }, cancellation);

        return result switch
        {
            { IsSuccess: true } when result.Data is not null =>
                StatusCode(StatusCodes.Status201Created, result.Data),

            { IsFailure: true } when result.Error == QuotaErrors.DoesNotExist =>
                StatusCode(StatusCodes.Status404NotFound, result.Error),

            { IsFailure: true } when result.Error == AssemblyErrors.QuotaNotAwaitingContemplation =>
                StatusCode(StatusCodes.Status422UnprocessableEntity, result.Error),
        };
    }

    [HttpGet("{id}/assemblies")]
    [Authorize]
    [EndpointDescription("searches for the assembly history of a quota identified by its unique identifier, from the most recent to the oldest")]
    public async Task<IActionResult> FilterAssembliesAsync([FromRoute] string id, [FromQuery] AssemblyFiltersParameters request, CancellationToken cancellation)
    {
        var result = await dispatcher.DispatchAsync(request with { QuotaId = id }, cancellation);

        return result switch
        {
            { IsSuccess: true } => StatusCode(StatusCodes.Status200OK, result.Data),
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
