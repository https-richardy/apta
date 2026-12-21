namespace Apta.WebUI.Mapping;

public sealed class OfferMapper : Profile
{
    public OfferMapper()
    {
        CreateMap<OfferScheme, UpdateOfferScheme>()
            .ForMember(destination => destination.Id,
                options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.AdministratorId,
                options => options.MapFrom(source => source.AdministratorId))
            .ForMember(destination => destination.Assets,
                options => options.MapFrom(source => source.Assets))
            .ForMember(destination => destination.Bids,
                options => options.MapFrom(source => source.Bids))
            .ForMember(destination => destination.Description,
                options => options.MapFrom(source => source.Description ?? string.Empty))
            .ForMember(destination => destination.TermInMonths,
                options => options.MapFrom(source => source.TermInMonths))
            .ForMember(destination => destination.MinimumCreditAmount,
                options => options.MapFrom(source => source.MinimumCreditAmount))
            .ForMember(destination => destination.MaximumCreditAmount,
                options => options.MapFrom(source => source.MaximumCreditAmount))
            .ForMember(destination => destination.AdministrationFeeRate,
                options => options.MapFrom(source => source.AdministrationFeeRate))
            .ForMember(destination => destination.AdvanceAdministrationFeeRate,
                options => options.MapFrom(source => source.AdvanceAdministrationFeeRate))
            .ForMember(destination => destination.ReserveFundRate,
                options => options.MapFrom(source => source.ReserveFundRate))
            .ForMember(destination => destination.InsuranceRate,
                options => options.MapFrom(source => source.InsuranceRate))
            .ForMember(destination => destination.CommissionRate,
                options => options.MapFrom(source => source.CommissionRate));
    }
}
