namespace Apta.WebUI.Mapping;

public sealed class CustomerMapper : Profile
{
    public CustomerMapper()
    {
        CreateMap<CustomerScheme, UpdateCustomerScheme>()
            .ForMember(destination => destination.Id,
                options => options.MapFrom(source => source.Id))
            .ForMember(destination => destination.Name,
                options => options.MapFrom(source => source.Name))
            .ForMember(destination => destination.Phone,
                options => options.MapFrom(source => source.Phone))
            .ForMember(destination => destination.Document,
                options => options.MapFrom(source => source.Document));
    }
}
