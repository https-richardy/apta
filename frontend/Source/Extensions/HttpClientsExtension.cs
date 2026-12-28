namespace Apta.WebUI.Extensions;

[ExcludeFromCodeCoverage(Justification = "does not contain any logic that can be tested.")]
internal static class HttpClientsExtension
{
    public static void AddClients(this IServiceCollection services, ISettings settings)
    {
        services.AddScoped<HttpErrorInterceptor>();
        services.AddScoped<AuthenticationInterceptor>();

        var authenticationClient = services.AddHttpClient<IAuthenticationClient, AuthenticationClient>(client =>
        {
            client.BaseAddress = new Uri(settings.Authentication.Authority);
        });

        var administratorsClient = services.AddHttpClient<IAdministratorsClient, AdministratorsClient>(client =>
        {
            client.BaseAddress = new Uri(settings.Gateway.Address);
            client.Timeout = TimeSpan.Parse(settings.Gateway.Timeout);
        });

        var customersClient = services.AddHttpClient<ICustomersClient, CustomersClient>(client =>
        {
            client.BaseAddress = new Uri(settings.Gateway.Address);
            client.Timeout = TimeSpan.Parse(settings.Gateway.Timeout);
        });

        var offersClient = services.AddHttpClient<IOffersClient, OffersClient>(client =>
        {
            client.BaseAddress = new Uri(settings.Gateway.Address);
            client.Timeout = TimeSpan.Parse(settings.Gateway.Timeout);
        });

        var simulationsClient = services.AddHttpClient<ISimulationsClient, SimulationsClient>(client =>
        {
            client.BaseAddress = new Uri(settings.Gateway.Address);
            client.Timeout = TimeSpan.Parse(settings.Gateway.Timeout);
        });

        var proposalsClient = services.AddHttpClient<IProposalsClient, ProposalsClient>(client =>
        {
            client.BaseAddress = new Uri(settings.Gateway.Address);
            client.Timeout = TimeSpan.Parse(settings.Gateway.Timeout);
        });

        var quotasClient = services.AddHttpClient<IQuotasClient, QuotasClient>(client =>
        {
            client.BaseAddress = new Uri(settings.Gateway.Address);
            client.Timeout = TimeSpan.Parse(settings.Gateway.Timeout);
        });

        authenticationClient.AddHttpMessageHandler<HttpErrorInterceptor>();
        authenticationClient.AddHttpMessageHandler<AuthenticationInterceptor>();

        administratorsClient.AddHttpMessageHandler<HttpErrorInterceptor>();
        administratorsClient.AddHttpMessageHandler<AuthenticationInterceptor>();

        customersClient.AddHttpMessageHandler<HttpErrorInterceptor>();
        customersClient.AddHttpMessageHandler<AuthenticationInterceptor>();

        offersClient.AddHttpMessageHandler<HttpErrorInterceptor>();
        offersClient.AddHttpMessageHandler<AuthenticationInterceptor>();

        simulationsClient.AddHttpMessageHandler<HttpErrorInterceptor>();
        simulationsClient.AddHttpMessageHandler<AuthenticationInterceptor>();

        proposalsClient.AddHttpMessageHandler<HttpErrorInterceptor>();
        proposalsClient.AddHttpMessageHandler<AuthenticationInterceptor>();

        quotasClient.AddHttpMessageHandler<HttpErrorInterceptor>();
        quotasClient.AddHttpMessageHandler<AuthenticationInterceptor>();
    }
}
