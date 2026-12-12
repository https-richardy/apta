namespace Apta.Application.Transport.Offers;

public sealed record OfferDeletionScheme : IDispatchable<Result>
{
    [Description("the unique identifier of the offer to delete, for example, 'offer_d3TjZUiCvu32Uq2LiapbNWjKa'")]
    public string Id { get; init; } = default!;
}
