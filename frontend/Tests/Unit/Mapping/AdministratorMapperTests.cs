namespace Apta.WebUI.Tests.Unit.Mapping;

public sealed class AdministratorMapperTests
{
    private readonly IMapper _mapper;
    private readonly Fixture _fixture = new();

    public AdministratorMapperTests()
    {
        var configuration = new MapperConfiguration(configuration =>
        {
            configuration.AddProfile<AdministratorMapper>();
        });

        _mapper = configuration.CreateMapper();
    }

    [Fact(DisplayName = "when mapper configuration is created, mapping configuration is valid")]
    public void When_Configuration_IsCreated_Then_MappingConfigurationIsValid()
    {
        /* arrange: create mapper configuration with administrator profile */
        var configuration = new MapperConfiguration(configuration =>
        {
            configuration.AddProfile<AdministratorMapper>();
        });

        /* act and assert: verify mapper configuration is valid */
        configuration.AssertConfigurationIsValid();
    }

    [Fact(DisplayName = "when administrator scheme is mapped, update administrator scheme fields are copied")]
    public void When_Map_IsCalled_WithAdministratorScheme_Then_UpdateAdministratorSchemeFieldsAreMapped()
    {
        /* arrange: create administrator scheme with representative values */
        var scheme = _fixture.Build<AdministratorScheme>()
            .With(administrator => administrator.Id, "administrator_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(administrator => administrator.Name, "EMBRACON")
            .With(administrator => administrator.Code, "58113812")
            .Create();

        /* act: map administrator scheme into update administrator scheme */
        var update = _mapper.Map<UpdateAdministratorScheme>(scheme);

        /* assert: verify mapped properties */
        Assert.Equal(scheme.Id, update.Id);
        Assert.Equal(scheme.Name, update.Name);
        Assert.Equal(scheme.Code, update.Code);
    }
}
