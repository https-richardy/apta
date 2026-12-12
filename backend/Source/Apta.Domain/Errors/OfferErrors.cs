namespace Apta.Domain.Errors;

public static class OfferErrors
{
    public static readonly Error DoesNotExist = new(
        Code: "#OFFERS-ERROR-9DBC2",
        Description: "The specified offer does not exist."
    );
}
