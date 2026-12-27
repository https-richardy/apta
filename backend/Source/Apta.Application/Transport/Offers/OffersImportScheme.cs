namespace Apta.Application.Transport.Offers;

public sealed record OffersImportScheme : IDispatchable<Result>
{
    [Description("the identifier of the administrator that owns every offer in the imported table, for example, 'administrator_d3TjZUiCvu32Uq2LiapbNWjKa'")]
    public string AdministratorId { get; init; } = default!;

    [Description("the csv file containing the offers to be imported in batch")]
    public Blob File { get; init; } = default!;
}
