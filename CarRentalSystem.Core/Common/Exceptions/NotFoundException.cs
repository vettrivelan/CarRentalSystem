namespace CarRentalSystem.Core.Common.Exceptions;

/// <summary>
/// Represents a resource not found exception.
/// </summary>
public class NotFoundException : Exception
{
    public NotFoundException(string message)
        : base(message)
    {
    }
}