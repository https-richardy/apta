namespace Apta.WebUI.Extensions;

public static class StageExtension
{
    public static string ToAccentColor(this Stage stage) => stage switch
    {
        Stage.Negotiation => "#0f6cbd",
        Stage.Submission => "#8764b8",
        Stage.Analysis => "#ca8a00",
        Stage.Approved => "#107c10",
        Stage.Formalized => "#0e7490",
        Stage.Lost => "#8a8886",
        Stage.Refused => "#d13438",

        _ => "#8a8886"
    };

    public static Icon ToIcon(this Stage stage) => stage switch
    {
        Stage.Negotiation => new Size20.Handshake(),
        Stage.Submission => new Size20.DocumentEdit(),
        Stage.Analysis => new Size20.DocumentSearch(),
        Stage.Approved => new Size20.CheckmarkCircle(),
        Stage.Formalized => new Size20.DocumentCheckmark(),
        Stage.Lost => new Size20.DismissCircle(),
        Stage.Refused => new Size20.PersonProhibited(),

        _ => new Size20.Handshake()
    };
}
