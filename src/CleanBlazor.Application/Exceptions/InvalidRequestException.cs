namespace CleanBlazor.Application.Exceptions;

/// <summary>Thrown when a request breaks a business rule. Maps to HTTP 400.</summary>
public class InvalidRequestException(string message) : Exception(message);
