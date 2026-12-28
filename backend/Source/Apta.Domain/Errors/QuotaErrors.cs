namespace Apta.Domain.Errors;

public static class QuotaErrors
{
    public static readonly Error DoesNotExist = new(
        Code: "#QUOTAS-ERROR-624E1",
        Description: "The specified quota does not exist."
    );
}
