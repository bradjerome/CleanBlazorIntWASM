namespace CleanBlazor.Application.Exceptions;

/// <summary>Thrown when a requested item does not exist. Maps to HTTP 404.</summary>
public class NotFoundException(string message) : Exception(message);
