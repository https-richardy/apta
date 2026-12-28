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
            .ForMember(destination => destination.AdministrationFeeRate,
                options => options.MapFrom(source => source.Offer.AdministrationFeeRate))
            .ForMember(destination => destination.AdvanceAdministrationFeeRate,
                options => options.MapFrom(source => source.Offer.AdvanceAdministrationFeeRate))
            .ForMember(destination => destination.ReserveFundRate,
                options => options.MapFrom(source => source.Offer.ReserveFundRate))
            .ForMember(destination => destination.InsuranceRate,
                options => options.MapFrom(source => source.Offer.InsuranceRate))
            .ForMember(destination => destination.CommissionRate,
                options => options.MapFrom(source => source.Offer.CommissionRate))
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

        CreateMap<SimulationOfferScheme, SimulationOffer>()
            .ForMember(destination => destination.OfferId,
                options => options.MapFrom(source => source.OfferId))
            .ForMember(destination => destination.AdministratorId,
                options => options.MapFrom(source => source.AdministratorId))
            .ForMember(destination => destination.AdministratorName,
                options => options.MapFrom(source => source.AdministratorName))
            .ForMember(destination => destination.Description,
                options => options.MapFrom(source => source.Description))
            .ForMember(destination => destination.Asset,
                options => options.MapFrom(source => source.Asset))
            .ForMember(destination => destination.Bids,
                options => options.MapFrom(source => source.Bids))
            .ForMember(destination => destination.TermInMonths,
                options => options.MapFrom(source => source.TermInMonths))
            .ForMember(destination => destination.CreditAmount,
                options => options.MapFrom(source => source.CreditAmount))
            .ForMember(destination => destination.AdministrationFeeRate,
                options => options.MapFrom(source => source.AdministrationFeeRate))
            .ForMember(destination => destination.AdvanceAdministrationFeeRate,
                options => options.MapFrom(source => source.AdvanceAdministrationFeeRate))
            .ForMember(destination => destination.ReserveFundRate,
                options => options.MapFrom(source => source.ReserveFundRate))
            .ForMember(destination => destination.InsuranceRate,
                options => options.MapFrom(source => source.InsuranceRate))
            .ForMember(destination => destination.CommissionRate,
                options => options.MapFrom(source => source.CommissionRate))
            .ForMember(destination => destination.CommonFund,
                options => options.MapFrom(source => source.CommonFund))
            .ForMember(destination => destination.AdministrationFee,
                options => options.MapFrom(source => source.AdministrationFee))
            .ForMember(destination => destination.AdvanceAdministrationFee,
                options => options.MapFrom(source => source.AdvanceAdministrationFee))
            .ForMember(destination => destination.ReserveFund,
                options => options.MapFrom(source => source.ReserveFund))
            .ForMember(destination => destination.Insurance,
                options => options.MapFrom(source => source.Insurance))
            .ForMember(destination => destination.Installment,
                options => options.MapFrom(source => source.Installment))
            .ForMember(destination => destination.TotalCost,
                options => options.MapFrom(source => source.TotalCost))
            .ForMember(destination => destination.Commission,
                options => options.MapFrom(source => source.Commission))
            .ForMember(destination => destination.Position,
                options => options.Ignore());

        CreateMap<SimulationOffer, SimulationOfferScheme>()
            .ForMember(destination => destination.OfferId,
                options => options.MapFrom(source => source.OfferId))
            .ForMember(destination => destination.AdministratorId,
                options => options.MapFrom(source => source.AdministratorId))
            .ForMember(destination => destination.AdministratorName,
                options => options.MapFrom(source => source.AdministratorName))
            .ForMember(destination => destination.Description,
                options => options.MapFrom(source => source.Description))
            .ForMember(destination => destination.Asset,
                options => options.MapFrom(source => source.Asset))
            .ForMember(destination => destination.Bids,
                options => options.MapFrom(source => source.Bids))
            .ForMember(destination => destination.TermInMonths,
                options => options.MapFrom(source => source.TermInMonths))
            .ForMember(destination => destination.CreditAmount,
                options => options.MapFrom(source => source.CreditAmount))
            .ForMember(destination => destination.AdministrationFeeRate,
                options => options.MapFrom(source => source.AdministrationFeeRate))
            .ForMember(destination => destination.AdvanceAdministrationFeeRate,
                options => options.MapFrom(source => source.AdvanceAdministrationFeeRate))
            .ForMember(destination => destination.ReserveFundRate,
                options => options.MapFrom(source => source.ReserveFundRate))
            .ForMember(destination => destination.InsuranceRate,
                options => options.MapFrom(source => source.InsuranceRate))
            .ForMember(destination => destination.CommissionRate,
                options => options.MapFrom(source => source.CommissionRate))
            .ForMember(destination => destination.CommonFund,
                options => options.MapFrom(source => source.CommonFund))
            .ForMember(destination => destination.AdministrationFee,
                options => options.MapFrom(source => source.AdministrationFee))
            .ForMember(destination => destination.AdvanceAdministrationFee,
                options => options.MapFrom(source => source.AdvanceAdministrationFee))
            .ForMember(destination => destination.ReserveFund,
                options => options.MapFrom(source => source.ReserveFund))
            .ForMember(destination => destination.Insurance,
                options => options.MapFrom(source => source.Insurance))
            .ForMember(destination => destination.Installment,
                options => options.MapFrom(source => source.Installment))
            .ForMember(destination => destination.TotalCost,
                options => options.MapFrom(source => source.TotalCost))
            .ForMember(destination => destination.Commission,
                options => options.MapFrom(source => source.Commission));

        CreateMap<Simulation, SimulationResultScheme>()
            .ForMember(destination => destination.Id,
                options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.CustomerId,
                options => options.MapFrom(source => source.CustomerId))
            .ForMember(destination => destination.CustomerName,
                options => options.MapFrom(source => source.CustomerName))
            .ForMember(destination => destination.Asset,
                options => options.MapFrom(source => source.Asset))
            .ForMember(destination => destination.TermInMonths,
                options => options.MapFrom(source => source.TermInMonths))
            .ForMember(destination => destination.CreditAmount,
                options => options.MapFrom(source => source.CreditAmount))
            .ForMember(destination => destination.MaximumInstallment,
                options => options.MapFrom(source => source.MaximumInstallment))
            .ForMember(destination => destination.CreatedAt,
                options => options.MapFrom(source => source.CreatedAt))
            .ForMember(destination => destination.ExpiresAt,
                options => options.MapFrom(source => source.ExpiresAt))
            .ForMember(destination => destination.Offers,
                options => options.MapFrom((source, _, _, context) => source.Offers
                    .OrderBy(offer => offer.Position)
                    .Select(offer => context.Mapper.Map<SimulationOfferScheme>(offer))
                    .ToList()));
    }
}
