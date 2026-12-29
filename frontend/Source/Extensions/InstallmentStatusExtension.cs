namespace Apta.WebUI.Extensions;

public static class InstallmentStatusExtension
{
    public static string ToAccentColor(this InstallmentStatus status) => status switch
    {
        InstallmentStatus.Pending => "#ca8a00",
        InstallmentStatus.Paid => "#107c10",
        InstallmentStatus.Overdue => "#d13438",

        _ => "#8a8886"
    };

    public static Icon ToIcon(this InstallmentStatus status) => status switch
    {
        InstallmentStatus.Pending => new Size20.Clock(),
        InstallmentStatus.Paid => new Size20.CheckmarkCircle(),
        InstallmentStatus.Overdue => new Size20.Warning(),

        _ => new Size20.Clock()
    };
}
