namespace CleanBlazor.Domain.Entities;

/// <summary>A single to-do item.</summary>
public class TodoItem
{
    /// <summary>Gets or sets the primary key.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets whether the item is done.</summary>
    public bool IsCompleted { get; set; }

    /// <summary>Gets or sets the owning category's key.</summary>
    public int CategoryId { get; set; }

    /// <summary>Gets or sets the owning category.</summary>
    public TodoCategory? Category { get; set; }
}
