namespace Apta.Application.Transport.Quotas;

public sealed record AssemblyFiltersParameters : IDispatchable<Result<Pagination<AssemblyScheme>>>
{
    [JsonIgnore]
    public string QuotaId { get; init; } = default!;

    [Description("the field to sort the assemblies by, for example, 'Date'")]
    public string? By { get; init; }

    [Description("the sort direction, either 'Ascending' or 'Descending'")]
    public string? Order { get; init; }

    [Description("the current page number, for example, 1")]
    public int Page { get; init; } = 1;

    [Description("the number of items per page, for example, 10")]
    public int PageSize { get; init; } = 10;
}
