namespace Apta.WebUI.Extensions;

public static class QuotaStatusExtension
{
    public static string ToAccentColor(this QuotaStatus status) => status switch
    {
        QuotaStatus.AwaitingContemplation => "#ca8a00",
        QuotaStatus.Contemplated => "#107c10",
        QuotaStatus.CreditUsed => "#0f6cbd",
        QuotaStatus.Closed => "#8a8886",

        _ => "#8a8886"
    };

    public static Icon ToIcon(this QuotaStatus status) => status switch
    {
        QuotaStatus.AwaitingContemplation => new Size20.Clock(),
        QuotaStatus.Contemplated => new Size20.Trophy(),
        QuotaStatus.CreditUsed => new Size20.Wallet(),
        QuotaStatus.Closed => new Size20.CheckmarkCircle(),

        _ => new Size20.Clock()
    };
}
