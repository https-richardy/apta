namespace Apta.Tests.Unit.Validation;

public sealed class OffersImportSchemeValidatorTests
{
    private readonly OffersImportSchemeValidator _validator = new();

    [Fact(DisplayName = "when the import scheme carries a csv file with content, validation succeeds")]
    public void When_Validate_IsCalled_WithValidScheme_Then_ValidationSucceeds()
    {
        /* arrange: create an import scheme with a csv file with a non-null stream */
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

    [Fact(DisplayName = "when the administrator is not informed, an administrator validation error is returned")]
    public void When_Validate_IsCalled_WithoutAdministrator_Then_AdministratorValidationErrorIsReturned()
    {
        /* arrange: create an import scheme without the selected administrator */
        var scheme = new OffersImportScheme
        {
            File = new Blob { FileName = "offers.csv", Stream = Stream.Null }
        };

        /* act: validate the import scheme */
        var result = _validator.Validate(scheme);

        /* assert: verify an administrator validation error */
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == "AdministratorId");
    }
}
