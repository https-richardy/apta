namespace Apta.Application.Mapping;

public sealed class QuotaMapping : Profile
{
    public QuotaMapping()
    {
        CreateMap<Quota, QuotaScheme>()
            .ForMember(destination => destination.Id,
                options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.ProposalId,
                options => options.MapFrom(source => source.ProposalId))
            .ForMember(destination => destination.CustomerName,
                options => options.MapFrom(source => source.Proposal.CustomerName))
            .ForMember(destination => destination.AdministratorName,
                options => options.MapFrom(source => source.Proposal.AdministratorName))
            .ForMember(destination => destination.Group,
                options => options.MapFrom(source => source.Group))
            .ForMember(destination => destination.Number,
                options => options.MapFrom(source => source.Number))
            .ForMember(destination => destination.Asset,
                options => options.MapFrom(source => source.Proposal.Asset))
            .ForMember(destination => destination.Status,
                options => options.MapFrom(source => source.Status))
            .ForMember(destination => destination.TermInMonths,
                options => options.MapFrom(source => source.Proposal.TermInMonths))
            .ForMember(destination => destination.CreditAmount,
                options => options.MapFrom(source => source.Proposal.CreditAmount))
            .ForMember(destination => destination.CreatedAt,
                options => options.MapFrom(source => source.CreatedAt))
            .ForMember(destination => destination.UpdatedAt,
                options => options.MapFrom(source => source.UpdatedAt));

        CreateMap<(Quota Quota, Proposal Proposal), QuotaScheme>()
            .ForMember(destination => destination.Id,
                options => options.MapFrom(source => source.Quota.Id))
            .ForMember(destination => destination.ProposalId,
                options => options.MapFrom(source => source.Quota.ProposalId))
            .ForMember(destination => destination.CustomerName,
                options => options.MapFrom(source => source.Proposal.CustomerName))
            .ForMember(destination => destination.AdministratorName,
                options => options.MapFrom(source => source.Proposal.AdministratorName))
            .ForMember(destination => destination.Group,
                options => options.MapFrom(source => source.Quota.Group))
            .ForMember(destination => destination.Number,
                options => options.MapFrom(source => source.Quota.Number))
            .ForMember(destination => destination.Asset,
                options => options.MapFrom(source => source.Proposal.Asset))
            .ForMember(destination => destination.Status,
                options => options.MapFrom(source => source.Quota.Status))
            .ForMember(destination => destination.TermInMonths,
                options => options.MapFrom(source => source.Proposal.TermInMonths))
            .ForMember(destination => destination.CreditAmount,
                options => options.MapFrom(source => source.Proposal.CreditAmount))
            .ForMember(destination => destination.CreatedAt,
                options => options.MapFrom(source => source.Quota.CreatedAt))
            .ForMember(destination => destination.UpdatedAt,
                options => options.MapFrom(source => source.Quota.UpdatedAt));
    }
}
