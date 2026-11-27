namespace CleanBlazor.Shared.DTOs;

/// <summary>A category as sent over the wire.</summary>
public class CategoryDTO
{
    /// <summary>Gets or sets the category id.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the category name.</summary>
    public string Name { get; set; } = string.Empty;
}
