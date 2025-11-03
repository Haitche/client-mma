namespace Mma.Client.Infrastructures;

/// <summary>
/// Thrown when an ICS import cannot proceed due to missing rooms or conflicting reservations.
/// </summary>
public class ImportException(string message) : Exception(message)
{
}
