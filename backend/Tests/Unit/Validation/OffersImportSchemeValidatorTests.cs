namespace Apta.Tests.Unit.Validation;

public sealed class OffersImportSchemeValidatorTests
{
    private readonly OffersImportSchemeValidator _validator = new();

    [Fact(DisplayName = "when the import scheme carries an administrator and a csv file with content, validation succeeds")]
    public void When_Validate_IsCalled_WithValidScheme_Then_ValidationSucceeds()
    {
        /* arrange: create an import scheme with an administrator and a csv file with a non-null stream */
        var scheme = new OffersImportScheme
        {
            AdministratorId = "administrator_d3TjZUiCvu32Uq2LiapbNWjKa",
            File = new Blob { FileName = "offers.csv", Stream = Stream.Null }
        };

        /* act: validate the import scheme */
        var result = _validator.Validate(scheme);

        /* assert: verify validation succeeded */
        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact(DisplayName = "when the administrator identifier is missing, an administrator validation error is returned")]
    public void When_Validate_IsCalled_WithoutAdministrator_Then_AdministratorValidationErrorIsReturned()
    {
        /* arrange: create an import scheme without an administrator identifier */
        var scheme = new OffersImportScheme
        {
            AdministratorId = string.Empty,
            File = new Blob { FileName = "offers.csv", Stream = Stream.Null }
        };

        /* act: validate the import scheme */
        var result = _validator.Validate(scheme);

        /* assert: verify an administrator validation error */
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(OffersImportScheme.AdministratorId));
    }

    [Fact(DisplayName = "when the administrator identifier format is invalid, an administrator validation error is returned")]
    public void When_Validate_IsCalled_WithMalformedAdministrator_Then_AdministratorValidationErrorIsReturned()
    {
        /* arrange: create an import scheme whose administrator identifier does not match the expected format */
        var scheme = new OffersImportScheme
        {
            AdministratorId = "88888888",
            File = new Blob { FileName = "offers.csv", Stream = Stream.Null }
        };

        /* act: validate the import scheme */
        var result = _validator.Validate(scheme);

        /* assert: verify an administrator validation error */
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(OffersImportScheme.AdministratorId));
    }

    [Fact(DisplayName = "when the file is not a csv, a file name validation error is returned")]
    public void When_Validate_IsCalled_WithNonCsvFile_Then_FileNameValidationErrorIsReturned()
    {
        /* arrange: create an import scheme whose file is not a csv */
        var scheme = new OffersImportScheme
        {
            AdministratorId = "administrator_d3TjZUiCvu32Uq2LiapbNWjKa",
            File = new Blob { FileName = "offers.txt", Stream = Stream.Null }
        };

        /* act: validate the import scheme */
        var result = _validator.Validate(scheme);

        /* assert: verify a file name validation error */
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == "File.FileName");
    }

    [Fact(DisplayName = "when the file has no stream, a file content validation error is returned")]
    public void When_Validate_IsCalled_WithoutStream_Then_FileContentValidationErrorIsReturned()
    {
        /* arrange: create an import scheme whose file carries no stream */
        var scheme = new OffersImportScheme
        {
            AdministratorId = "administrator_d3TjZUiCvu32Uq2LiapbNWjKa",
            File = new Blob { FileName = "offers.csv", Stream = null! }
        };

        /* act: validate the import scheme */
        var result = _validator.Validate(scheme);

        /* assert: verify a file content validation error */
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == "File.Stream");
    }
}
