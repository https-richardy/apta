namespace Apta.WebUI.Mapping;

public sealed class AdministratorMapper : Profile
{
    public AdministratorMapper()
    {
        CreateMap<AdministratorScheme, UpdateAdministratorScheme>()
            .ForMember(destination => destination.Id,
                options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.Name,
                options => options.MapFrom(source => source.Name))
            .ForMember(destination => destination.Code,
                options => options.MapFrom(source => source.Code));
    }
}
