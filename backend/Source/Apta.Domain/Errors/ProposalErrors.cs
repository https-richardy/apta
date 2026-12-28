namespace Apta.Domain.Errors;

public static class ProposalErrors
{
    public static readonly Error DoesNotExist = new(
        Code: "#PROPOSALS-ERROR-C137C",
        Description: "The specified proposal does not exist."
    );

    public static readonly Error CreditAmountOutsideOfferRange = new(
        Code: "#PROPOSALS-ERROR-B2902",
        Description: "The credit amount is outside the range covered by the offer."
    );
}
