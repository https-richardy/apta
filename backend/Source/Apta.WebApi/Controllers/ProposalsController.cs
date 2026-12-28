namespace Apta.WebApi.Controllers;

[Route("api/v1/proposals")]
[ApiController]
[ApiConventionType(typeof(ProposalsMetadata))]
public sealed class ProposalsController(IDispatcher dispatcher) : ControllerBase
{
    [HttpGet]
    [Authorize]
    [EndpointDescription("searches for proposals based on the provided filters")]
    public async Task<IActionResult> FilterProposalsAsync([FromQuery] ProposalFiltersParameters request, CancellationToken cancellation)
    {
        var result = await dispatcher.DispatchAsync(request, cancellation);

        return result switch
        {
            { IsSuccess: true } => StatusCode(StatusCodes.Status200OK, result.Data),
        };
    }

    [HttpPost]
    [Authorize]
    [EndpointDescription("creates a proposal with a snapshot of the quoted offer terms for the provided customer")]
    public async Task<IActionResult> CreateProposalAsync([FromBody] ProposalCreationScheme request, CancellationToken cancellation)
    {
        var result = await dispatcher.DispatchAsync(request, cancellation);

        return result switch
        {
            { IsSuccess: true } when result.Data is not null =>
                StatusCode(StatusCodes.Status201Created, result.Data),

            { IsFailure: true } when result.Error == CustomerErrors.DoesNotExist =>
                StatusCode(StatusCodes.Status404NotFound, result.Error),

            { IsFailure: true } when result.Error == OfferErrors.DoesNotExist =>
                StatusCode(StatusCodes.Status404NotFound, result.Error),

            { IsFailure: true } when result.Error == AdministratorErrors.DoesNotExist =>
                StatusCode(StatusCodes.Status404NotFound, result.Error),

            { IsFailure: true } when result.Error == ProposalErrors.CreditAmountOutsideOfferRange =>
                StatusCode(StatusCodes.Status422UnprocessableEntity, result.Error),
        };
    }

    [HttpPatch("{id}/stage")]
    [Authorize]
    [EndpointDescription("moves a proposal identified by its unique identifier to the provided stage")]
    public async Task<IActionResult> MoveProposalAsync([FromRoute] string id, [FromBody] ProposalMoveScheme request, CancellationToken cancellation)
    {
        var result = await dispatcher.DispatchAsync(request with { Id = id }, cancellation);

        return result switch
        {
            { IsSuccess: true } when result.Data is not null =>
                StatusCode(StatusCodes.Status200OK, result.Data),

            { IsFailure: true } when result.Error == ProposalErrors.DoesNotExist =>
                StatusCode(StatusCodes.Status404NotFound, result.Error),
        };
    }

    [HttpGet("{id}/customer")]
    [Authorize]
    [EndpointDescription("returns the customer view of a proposal identified by its unique identifier, without the office commission")]
    public async Task<IActionResult> ProposalCustomerViewAsync([FromRoute] ProposalCustomerViewParameters request, CancellationToken cancellation)
    {
        var result = await dispatcher.DispatchAsync(request, cancellation);

        return result switch
        {
            { IsSuccess: true } when result.Data is not null =>
                StatusCode(StatusCodes.Status200OK, result.Data),

            { IsFailure: true } when result.Error == ProposalErrors.DoesNotExist =>
                StatusCode(StatusCodes.Status404NotFound, result.Error),
        };
    }
}
