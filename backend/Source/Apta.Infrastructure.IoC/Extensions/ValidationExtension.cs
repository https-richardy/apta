namespace Apta.Infrastructure.IoC.Extensions;

[ExcludeFromCodeCoverage(Justification = "does not contain any logic that can be tested.")]
internal static class ValidationExtension
{
    public static void AddValidation(this IServiceCollection services)
    {
        services.AddScoped<IValidator<AdministratorCreationScheme>, AdministratorCreationSchemeValidator>();
        services.AddScoped<IValidator<AdministratorFiltersParameters>, AdministratorFiltersParametersValidator>();
        services.AddScoped<IValidator<UpdateAdministratorScheme>, UpdateAdministratorSchemeValidator>();

        services.AddScoped<IValidator<CustomerCreationScheme>, CustomerCreationSchemeValidator>();
        services.AddScoped<IValidator<CustomerFiltersParameters>, CustomerFiltersParametersValidator>();
        services.AddScoped<IValidator<UpdateCustomerScheme>, UpdateCustomerSchemeValidator>();
        services.AddScoped<IValidator<CustomersImportScheme>, CustomersImportSchemeValidator>();

        services.AddScoped<IValidator<OfferCreationScheme>, OfferCreationSchemeValidator>();
        services.AddScoped<IValidator<OfferFiltersParameters>, OfferFiltersParametersValidator>();
        services.AddScoped<IValidator<UpdateOfferScheme>, UpdateOfferSchemeValidator>();
        services.AddScoped<IValidator<OffersImportScheme>, OffersImportSchemeValidator>();

        services.AddScoped<IValidator<SimulationScheme>, SimulationSchemeValidator>();

        services.AddScoped<IValidator<ProposalCreationScheme>, ProposalCreationSchemeValidator>();
        services.AddScoped<IValidator<ProposalFiltersParameters>, ProposalFiltersParametersValidator>();
        services.AddScoped<IValidator<ProposalStageUpdateScheme>, ProposalStageUpdateSchemeValidator>();

        services.AddScoped<IValidator<QuotaCreationScheme>, QuotaCreationSchemeValidator>();
        services.AddScoped<IValidator<QuotaFiltersParameters>, QuotaFiltersParametersValidator>();
        services.AddScoped<IValidator<QuotaStatusUpdateScheme>, QuotaStatusUpdateSchemeValidator>();
        services.AddScoped<IValidator<InstallmentFiltersParameters>, InstallmentFiltersParametersValidator>();
        services.AddScoped<IValidator<DueInstallmentsParameters>, DueInstallmentsParametersValidator>();
        services.AddScoped<IValidator<InstallmentPaymentScheme>, InstallmentPaymentSchemeValidator>();
        services.AddScoped<IValidator<AssemblyCreationScheme>, AssemblyCreationSchemeValidator>();
        services.AddScoped<IValidator<AssemblyFiltersParameters>, AssemblyFiltersParametersValidator>();
    }
}
