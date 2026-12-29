namespace Apta.Application.Mapping;

public sealed class InstallmentMapping : Profile
{
    public InstallmentMapping()
    {
        CreateMap<Installment, InstallmentScheme>()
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
            .ForMember(destination => destination.Number,
                options => options.MapFrom(source => source.Number))
            .ForMember(destination => destination.Amount,
                options => options.MapFrom(source => source.Amount))
            .ForMember(destination => destination.DueDate,
                options => options.MapFrom(source => source.DueDate))
            .ForMember(destination => destination.PaidAt,
                options => options.MapFrom(source => source.PaidAt))
            .ForMember(destination => destination.Status,
                options => options.MapFrom(source => source.Status))
            .ForMember(destination => destination.CreatedAt,
                options => options.MapFrom(source => source.CreatedAt))
            .ForMember(destination => destination.UpdatedAt,
                options => options.MapFrom(source => source.UpdatedAt));
    }
}
