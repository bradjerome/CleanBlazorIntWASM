using System.ComponentModel.DataAnnotations;

namespace CleanBlazor.Shared.DTOs;

/// <summary>Data needed to sign in as a mock user.</summary>
public class LoginDTO
{
    /// <summary>Gets or sets the name of the mock user to sign in as.</summary>
    [Required(ErrorMessage = "Please choose a user.")]
    [StringLength(100, ErrorMessage = "User name must be 100 characters or fewer.")]
    public string UserName { get; set; } = string.Empty;
}
