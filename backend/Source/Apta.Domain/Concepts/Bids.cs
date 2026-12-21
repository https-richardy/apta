namespace Apta.Domain.Concepts;

[Flags]
public enum Bids
{
    None = 0,
    Free = 1,
    Fixed = 2,
    Embedded = 4
}
