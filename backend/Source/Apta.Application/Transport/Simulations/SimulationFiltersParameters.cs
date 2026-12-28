namespace Apta.Application.Transport.Simulations;

public sealed record SimulationFiltersParameters : IDispatchable<Result<Pagination<SimulationResultScheme>>>
{
    [Description("the unique identifier of the simulation, for example, 'simulation_d3TjZUiCvu32Uq2LiapbNWjKa'")]
    public string? Id { get; init; }

    [Description("the unique identifier of the customer the simulations were made for, for example, 'customer_d3TjZUiCvu32Uq2LiapbNWjKa'")]
    public string? CustomerId { get; init; }

    [Description("the asset segment to filter simulations by, for example, 'RealEstate'")]
    public Assets? Asset { get; init; }

    [Description("the field to sort the simulations by, for example, 'CreatedAt' or 'CreditAmount'")]
    public string? By { get; init; }

    [Description("the sort direction, either 'Ascending' or 'Descending'")]
    public string? Order { get; init; }

    [Description("the current page number, for example, 1")]
    public int Page { get; init; } = 1;

    [Description("the number of items per page, for example, 10")]
    public int PageSize { get; init; } = 10;
}
