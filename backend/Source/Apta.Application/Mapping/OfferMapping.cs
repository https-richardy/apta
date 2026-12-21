namespace Apta.Application.Mapping;

public sealed class OfferMapping : Profile
{
    public OfferMapping()
    {
        CreateMap<OfferCreationScheme, Offer>()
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
                options => options.MapFrom(source => source.CommissionRate))
            .ForMember(destination => destination.Id,
                options => options.Ignore())
            .ForMember(destination => destination.IsActive,
                options => options.Ignore())
            .ForMember(destination => destination.CreatedAt,
                options => options.Ignore())
            .ForMember(destination => destination.UpdatedAt,
                options => options.Ignore())
            .ForMember(destination => destination.IsDeleted,
                options => options.Ignore());

        CreateMap<UpdateOfferScheme, Offer>()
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
                options => options.MapFrom(source => source.CommissionRate))
            .ForMember(destination => destination.Id,
                options => options.Ignore())
            .ForMember(destination => destination.IsActive,
                options => options.Ignore())
            .ForMember(destination => destination.CreatedAt,
                options => options.Ignore())
            .ForMember(destination => destination.UpdatedAt,
                options => options.Ignore())
            .ForMember(destination => destination.IsDeleted,
                options => options.Ignore());

        CreateMap<Offer, OfferScheme>()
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
                options => options.MapFrom(source => source.CommissionRate))
            .ForMember(destination => destination.IsActive,
                options => options.MapFrom(source => source.IsActive))
            .ForMember(destination => destination.CreatedAt,
                options => options.MapFrom(source => source.CreatedAt))
            .ForMember(destination => destination.UpdatedAt,
                options => options.MapFrom(source => source.UpdatedAt));
    }
}
