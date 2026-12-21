namespace Apta.Application.Transport.Offers;

public sealed record OfferActivationScheme : IDispatchable<Result<OfferScheme>>
{
    [JsonIgnore]
    public string Id { get; init; } = default!;

    [Description("whether the offer is active and available for new simulations, for example, true")]
    public bool IsActive { get; init; }
}
