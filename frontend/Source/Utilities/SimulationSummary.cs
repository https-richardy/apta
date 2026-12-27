namespace Apta.WebUI.Utilities;

public static class SimulationSummary
{
    public static string From(SimulationResultScheme result, IReadOnlyCollection<SimulationOfferScheme> items)
    {
        var summary = new StringBuilder();

        summary.AppendLine($"Simulação de consórcio — {result.Asset.ToDisplayName()}");
        summary.AppendLine($"Carta de crédito: {result.CreditAmount:C2}");

        foreach (var item in items)
        {
            summary.AppendLine();
            summary.AppendLine($"{item.AdministratorName} — parcela de {item.Installment:C2} em {item.TermInMonths} meses");
            summary.AppendLine($"Fundo comum: {item.CommonFund:C2} | Taxa de administração: {item.AdministrationFee:C2} | Fundo de reserva: {item.ReserveFund:C2} | Seguro: {item.Insurance:C2}");
            summary.AppendLine($"Custo total do plano: {item.TotalCost:C2}");
        }

        return summary.ToString().TrimEnd();
    }
}
