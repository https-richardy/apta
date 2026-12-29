namespace Apta.Application.Mapping;

public sealed class AssemblyMapping : Profile
{
    public AssemblyMapping()
    {
        CreateMap<Assembly, AssemblyScheme>()
            .ForMember(destination => destination.Id,
                options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.QuotaId,
                options => options.MapFrom(source => source.QuotaId))
            .ForMember(destination => destination.CustomerName,
                options => options.MapFrom(source => source.Quota.Proposal.CustomerName))
            .ForMember(destination => destination.AdministratorName,
                options => options.MapFrom(source => source.Quota.Proposal.AdministratorName))
            .ForMember(destination => destination.Group,
                options => options.MapFrom(source => source.Quota.Group))
            .ForMember(destination => destination.QuotaNumber,
                options => options.MapFrom(source => source.Quota.Number))
            .ForMember(destination => destination.Date,
                options => options.MapFrom(source => source.Date))
            .ForMember(destination => destination.BidAmount,
                options => options.MapFrom(source => source.BidAmount))
            .ForMember(destination => destination.Result,
                options => options.MapFrom(source => source.Result))
            .ForMember(destination => destination.CreatedAt,
                options => options.MapFrom(source => source.CreatedAt))
            .ForMember(destination => destination.UpdatedAt,
                options => options.MapFrom(source => source.UpdatedAt));

        CreateMap<(Assembly Assembly, Quota Quota), AssemblyScheme>()
            .ForMember(destination => destination.Id,
                options => options.MapFrom(source => source.Assembly.Id))
            .ForMember(destination => destination.QuotaId,
                options => options.MapFrom(source => source.Assembly.QuotaId))
            .ForMember(destination => destination.CustomerName,
                options => options.MapFrom(source => source.Quota.Proposal.CustomerName))
            .ForMember(destination => destination.AdministratorName,
                options => options.MapFrom(source => source.Quota.Proposal.AdministratorName))
            .ForMember(destination => destination.Group,
                options => options.MapFrom(source => source.Quota.Group))
            .ForMember(destination => destination.QuotaNumber,
                options => options.MapFrom(source => source.Quota.Number))
            .ForMember(destination => destination.Date,
                options => options.MapFrom(source => source.Assembly.Date))
            .ForMember(destination => destination.BidAmount,
                options => options.MapFrom(source => source.Assembly.BidAmount))
            .ForMember(destination => destination.Result,
                options => options.MapFrom(source => source.Assembly.Result))
            .ForMember(destination => destination.CreatedAt,
                options => options.MapFrom(source => source.Assembly.CreatedAt))
            .ForMember(destination => destination.UpdatedAt,
                options => options.MapFrom(source => source.Assembly.UpdatedAt));
    }
}
