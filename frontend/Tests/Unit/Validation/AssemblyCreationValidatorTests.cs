namespace Apta.WebUI.Tests.Unit.Validation;

public sealed class AssemblyCreationValidatorTests
{
    private readonly Fixture _fixture = new();
    private readonly AssemblyCreationValidator _validator = new();

    [Fact(DisplayName = "when registering an assembly with date and bid, no validation errors are returned")]
    public void When_Validate_IsCalled_WithDateAndBid_Then_NoValidationErrorsAreReturned()
    {
        /* arrange: create an assembly creation scheme with date and bid */
        var request = _fixture.Build<AssemblyCreationScheme>()
            .With(assembly => assembly.QuotaId, "quota_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(assembly => assembly.Date, DateOnly.FromDateTime(DateTime.Now))
            .With(assembly => assembly.BidAmount, 75000m)
            .With(assembly => assembly.Result, AssemblyResult.NotContemplated)
            .Create();

        /* act: validate the assembly creation scheme */
        var result = _validator.Validate(request);

        /* assert: verify the scheme is valid */
        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact(DisplayName = "when registering an assembly without date and with an invalid bid, assembly validation errors are returned")]
    public void When_Validate_IsCalled_WithoutDateAndWithInvalidBid_Then_AssemblyValidationErrorsAreReturned()
    {
        /* arrange: create an assembly creation scheme without date and with an invalid bid */
        var request = _fixture.Build<AssemblyCreationScheme>()
            .With(assembly => assembly.QuotaId, "quota_d3TjZUiCvu32Uq2LiapbNWjKa")
            .With(assembly => assembly.Date, (DateOnly?)null)
            .With(assembly => assembly.BidAmount, 0m)
            .With(assembly => assembly.Result, AssemblyResult.NotContemplated)
            .Create();

        /* act: validate the assembly creation scheme */
        var result = _validator.Validate(request);

        /* assert: verify the assembly validation errors */
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(AssemblyCreationScheme.Date));
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(AssemblyCreationScheme.BidAmount));
    }
}
