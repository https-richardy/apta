namespace Apta.Domain.Errors;

public static class OfferErrors
{
    public static readonly Error DoesNotExist = new(
        Code: "#OFFERS-ERROR-9DBC2",
        Description: "The specified offer does not exist."
    );

    public static readonly Error NoFileContent = new(
        Code: "#OFFERS-ERROR-79268",
        Description: "The offer import file is empty."
    );

    public static readonly Error InvalidImportFile = new(
        Code: "#OFFERS-ERROR-0D2B1",
        Description: "The offer import file could not be parsed."
    );
}
