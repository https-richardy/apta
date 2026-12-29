namespace Apta.Tests.Unit.Validation;

public sealed class AssemblyCreationSchemeValidatorTests
{
    private readonly Fixture _fixture = new();
    private readonly AssemblyCreationSchemeValidator _validator = new();

    [Fact(DisplayName = "when the assembly date is today and the bid is positive, validation succeeds")]
    public void When_Validate_IsCalled_WithDateTodayAndPositiveBid_Then_ValidationSucceeds()
    {
        /* arrange: create an assembly scheme held today with a bid */
        var scheme = _fixture.Build<AssemblyCreationScheme>()
            .With(assembly => assembly.Date, DateOnly.FromDateTime(DateTime.UtcNow))
            .With(assembly => assembly.BidAmount, 75000m)
            .With(assembly => assembly.Result, AssemblyResult.NotContemplated)
            .Create();

        /* act: validate the scheme */
        var result = _validator.Validate(scheme);

        /* assert: verify validation succeeded */
        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact(DisplayName = "when the assembly has no bid, validation succeeds")]
    public void When_Validate_IsCalled_WithoutBid_Then_ValidationSucceeds()
    {
        /* arrange: create an assembly scheme without a bid */
        var scheme = _fixture.Build<AssemblyCreationScheme>()
            .With(assembly => assembly.Date, DateOnly.FromDateTime(DateTime.UtcNow))
            .With(assembly => assembly.BidAmount, (decimal?)null)
            .With(assembly => assembly.Result, AssemblyResult.ContemplatedByDraw)
            .Create();

        /* act: validate the scheme */
        var result = _validator.Validate(scheme);

        /* assert: verify validation succeeded */
        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact(DisplayName = "when the assembly date is in the future and the bid is not positive, validation fails")]
    public void When_Validate_IsCalled_WithFutureDateAndInvalidBid_Then_ValidationFails()
    {
        /* arrange: create an assembly scheme in the future with an invalid bid */
        var scheme = _fixture.Build<AssemblyCreationScheme>()
            .With(assembly => assembly.Date, DateOnly.FromDateTime(DateTime.UtcNow).AddDays(1))
            .With(assembly => assembly.BidAmount, 0m)
            .With(assembly => assembly.Result, AssemblyResult.NotContemplated)
            .Create();

        /* act: validate the scheme */
        var result = _validator.Validate(scheme);

        /* assert: verify validation failed on the date and the bid */
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(AssemblyCreationScheme.Date));
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(AssemblyCreationScheme.BidAmount));
    }
}
