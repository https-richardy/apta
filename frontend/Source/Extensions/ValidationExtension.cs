namespace Apta.WebUI.Extensions;

[ExcludeFromCodeCoverage(Justification = "does not contain any logic that can be tested.")]
internal static class ValidationExtension
{
    public static void AddValidation(this IServiceCollection services)
    {
        services.AddScoped<IValidator<AuthenticationCredentialsScheme>, AuthenticationCredentialsValidator>();
        services.AddScoped<IValidator<AdministratorCreationScheme>, AdministratorCreationValidator>();
        services.AddScoped<IValidator<UpdateAdministratorScheme>, UpdateAdministratorValidator>();
        services.AddScoped<IValidator<CustomersImportScheme>, CustomersImportSchemeValidator>();
        services.AddScoped<IValidator<OfferCreationScheme>, OfferCreationValidator>();
        services.AddScoped<IValidator<UpdateOfferScheme>, UpdateOfferValidator>();
        services.AddScoped<IValidator<OffersImportScheme>, OffersImportSchemeValidator>();
        services.AddScoped<IValidator<SimulationScheme>, SimulationValidator>();
        services.AddScoped<IValidator<ProposalCreationScheme>, ProposalCreationValidator>();
        services.AddScoped<IValidator<QuotaCreationScheme>, QuotaCreationValidator>();
        services.AddScoped<IValidator<AssemblyCreationScheme>, AssemblyCreationValidator>();
    }
}
