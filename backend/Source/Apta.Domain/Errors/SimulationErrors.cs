namespace Apta.Domain.Errors;

public static class SimulationErrors
{
    public static readonly Error CustomerDoesNotExist = new(
        Code: "#SIMULATIONS-ERROR-7402B",
        Description: "The customer identified for the simulation does not exist."
    );
}
