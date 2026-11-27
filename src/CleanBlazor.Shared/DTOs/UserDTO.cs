namespace CleanBlazor.Shared.DTOs;

/// <summary>A mock user as sent over the wire.</summary>
public class UserDTO
{
    /// <summary>Gets or sets the user's name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the user's role (see <see cref="AppRoles"/>).</summary>
    public string Role { get; set; } = string.Empty;
}
