namespace Apta.WebUI.Tests.Unit.Mapping;

public sealed class CustomerMapperTests
{
    private readonly IMapper _mapper;
    private readonly Fixture _fixture = new();

    public CustomerMapperTests()
    {
        var configuration = new MapperConfiguration(configuration =>
        {
            configuration.AddProfile<CustomerMapper>();
        });

        _mapper = configuration.CreateMapper();
    }

    [Fact(DisplayName = "when mapper configuration is created, mapping configuration is valid")]
    public void When_Configuration_IsCreated_Then_MappingConfigurationIsValid()
    {
        /* arrange: create mapper configuration with customer profile */
        var configuration = new MapperConfiguration(configuration =>
        {
            configuration.AddProfile<CustomerMapper>();
        });

        /* act and assert: verify mapper configuration is valid */
        configuration.AssertConfigurationIsValid();
    }

    [Fact(DisplayName = "when customer scheme is mapped, update customer scheme fields are copied")]
    public void When_Map_IsCalled_WithCustomerScheme_Then_UpdateCustomerSchemeFieldsAreMapped()
    {
        /* arrange: create customer scheme with representative values */
        var scheme = _fixture.Build<CustomerScheme>()
            .With(customer => customer.Id, "customer_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(customer => customer.Name, "João da Silva")
            .Create();

        /* act: map customer scheme into update customer scheme */
        var update = _mapper.Map<UpdateCustomerScheme>(scheme);

        /* assert: verify mapped properties */
        Assert.Equal(scheme.Id, update.Id);
        Assert.Equal(scheme.Name, update.Name);

        /* assert: verify contact fields */
        Assert.Equal(scheme.Phone, update.Phone);
        Assert.Equal(scheme.Document, update.Document);
    }
}
