namespace Apta.WebUI.Extensions;

[ExcludeFromCodeCoverage(Justification = "this class is responsible for configuring the dependency injection container and does not contain any logic that can be tested.")]
public static class InfrastructureExtension
{
    public static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var settings = services.BindSettings(configuration);

        services.AddFluentUIComponents(library => library.ServiceLifetime = ServiceLifetime.Singleton);
        services.AddDotNetQuery(options =>
        {
            options.ExecutionMode = QueryExecutionMode.Csr;
            options.StaleTime = TimeSpan.FromMinutes(1);
            options.CacheTime = TimeSpan.FromMinutes(5);
        });

        services.AddClients(settings);
        services.AddServices();
        services.AddMapping();
        services.AddBlazoredLocalStorage();
        services.AddBearerAuthentication();
        services.AddValidation();
    }
}
