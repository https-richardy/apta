namespace Apta.Domain.Errors;

public static class InstallmentErrors
{
    public static readonly Error DoesNotExist = new(
        Code: "#INSTALLMENTS-ERROR-92623",
        Description: "The specified installment does not exist."
    );
}
