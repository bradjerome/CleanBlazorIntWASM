namespace CleanBlazor.Shared.DTOs;

/// <summary>A to-do item as sent over the wire.</summary>
public class TodoItemDTO
{
    /// <summary>Gets or sets the item id.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets whether the item is done.</summary>
    public bool IsCompleted { get; set; }

    /// <summary>Gets or sets the category name.</summary>
    public string CategoryName { get; set; } = string.Empty;
}
