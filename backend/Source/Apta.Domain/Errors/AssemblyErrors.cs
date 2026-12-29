namespace Apta.Domain.Errors;

public static class AssemblyErrors
{
    public static readonly Error QuotaNotAwaitingContemplation = new(
        Code: "#ASSEMBLIES-ERROR-9BD82",
        Description: "The specified quota is not awaiting contemplation."
    );
}
