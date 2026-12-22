namespace Apta.Application.Transport.Offers;

public sealed record OffersImportScheme : IDispatchable<Result>
{
    [Description("the unique identifier of the administrator whose offer table is being replaced, for example, 'administrator_d3TjZUiCvu32Uq2LiapbNWjKa'")]
    public string AdministratorId { get; init; } = default!;

    [Description("the csv file containing the administrator offer table to be imported in batch")]
    public Blob File { get; init; } = default!;
}
