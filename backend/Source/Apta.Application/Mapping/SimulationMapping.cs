namespace Apta.Application.Mapping;

public sealed class SimulationMapping : Profile
{
    public SimulationMapping()
    {
        CreateMap<(Offer Offer, Administrator Administrator, decimal CreditAmount), SimulationOfferScheme>()
            .ForMember(destination => destination.OfferId,
                options => options.MapFrom(source => source.Offer.Id))
            .ForMember(destination => destination.AdministratorId,
                options => options.MapFrom(source => source.Offer.AdministratorId))
            .ForMember(destination => destination.AdministratorName,
                options => options.MapFrom(source => source.Administrator.Name))
            .ForMember(destination => destination.Description,
                options => options.MapFrom(source => source.Offer.Description ?? string.Empty))
            .ForMember(destination => destination.Asset,
                options => options.MapFrom(source => source.Offer.Asset))
            .ForMember(destination => destination.Bids,
                options => options.MapFrom(source => source.Offer.Bids))
            .ForMember(destination => destination.TermInMonths,
                options => options.MapFrom(source => source.Offer.TermInMonths))
            .ForMember(destination => destination.CreditAmount,
                options => options.MapFrom(source => source.CreditAmount))
            .ForMember(destination => destination.CommonFund,
                options => options.MapFrom(source => Math.Round(source.CreditAmount / source.Offer.TermInMonths, 2, MidpointRounding.AwayFromZero)))
            .ForMember(destination => destination.AdministrationFee,
                options => options.MapFrom(source => Math.Round(source.CreditAmount * source.Offer.AdministrationFeeRate / 100 / source.Offer.TermInMonths, 2, MidpointRounding.AwayFromZero)))
            .ForMember(destination => destination.AdvanceAdministrationFee,
                options => options.MapFrom(source => Math.Round(source.CreditAmount * source.Offer.AdvanceAdministrationFeeRate / 100, 2, MidpointRounding.AwayFromZero)))
            .ForMember(destination => destination.ReserveFund,
                options => options.MapFrom(source => Math.Round(source.CreditAmount * source.Offer.ReserveFundRate / 100 / source.Offer.TermInMonths, 2, MidpointRounding.AwayFromZero)))
            .ForMember(destination => destination.Insurance,
                options => options.MapFrom(source => Math.Round(source.CreditAmount * source.Offer.InsuranceRate / 100 / source.Offer.TermInMonths, 2, MidpointRounding.AwayFromZero)))
            .ForMember(destination => destination.Installment,
                options => options.Ignore())
            .ForMember(destination => destination.TotalCost,
                options => options.Ignore())
            .ForMember(destination => destination.Commission,
                options => options.MapFrom(source => Math.Round(source.CreditAmount * source.Offer.CommissionRate / 100, 2, MidpointRounding.AwayFromZero)));
    }
}
