namespace Apta.WebUI.Transport.Quotas;

public sealed record DueInstallmentsParameters
{
    public int Days { get; set; } = 7;
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
