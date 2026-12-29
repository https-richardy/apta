namespace Apta.Application.Transport.Quotas;

public sealed record DueInstallmentsParameters : IDispatchable<Result<Pagination<InstallmentScheme>>>
{
    [Description("how many days ahead the due installments are listed, overdue ones always included, for example, 7")]
    public int Days { get; init; } = 7;

    [Description("the current page number, for example, 1")]
    public int Page { get; init; } = 1;

    [Description("the number of items per page, for example, 10")]
    public int PageSize { get; init; } = 10;
}
