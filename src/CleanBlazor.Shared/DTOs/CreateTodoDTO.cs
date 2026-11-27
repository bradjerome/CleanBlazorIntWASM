using System.ComponentModel.DataAnnotations;

namespace CleanBlazor.Shared.DTOs;

/// <summary>Data needed to create a to-do item.</summary>
public class CreateTodoDTO
{
    /// <summary>Gets or sets the title.</summary>
    [Required(ErrorMessage = "Please enter a title.")]
    [StringLength(200, ErrorMessage = "Title must be 200 characters or fewer.")]
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the category id.</summary>
    [Range(1, int.MaxValue, ErrorMessage = "Please select a category.")]
    public int CategoryId { get; set; }
}
