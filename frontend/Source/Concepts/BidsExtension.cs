namespace Apta.WebUI.Concepts;

public static class BidsExtension
{
    public static string ToLabel(this Bids bids) => bids switch
    {
        Bids.Free => "Livre",
        Bids.Fixed => "Fixo",
        Bids.Embedded => "Embutido",
        _ => bids.ToString()
    };

    public static IReadOnlyCollection<Bids> ToModalities(this Bids bids) =>
        Enum.GetValues<Bids>()
            .Where(bid => bid != Bids.None && bids.HasFlag(bid))
            .ToArray();
}
