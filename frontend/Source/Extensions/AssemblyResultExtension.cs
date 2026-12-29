namespace Apta.WebUI.Extensions;

public static class AssemblyResultExtension
{
    public static string ToAccentColor(this AssemblyResult result) => result switch
    {
        AssemblyResult.NotContemplated => "#8a8886",
        AssemblyResult.ContemplatedByDraw => "#107c10",
        AssemblyResult.ContemplatedByBid => "#0f6cbd",

        _ => "#8a8886"
    };

    public static Icon ToIcon(this AssemblyResult result) => result switch
    {
        AssemblyResult.NotContemplated => new Size20.Clock(),
        AssemblyResult.ContemplatedByDraw => new Size20.Trophy(),
        AssemblyResult.ContemplatedByBid => new Size20.Handshake(),

        _ => new Size20.Clock()
    };
}
