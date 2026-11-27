namespace CleanBlazor.Domain.Entities;

/// <summary>A grouping for to-do items.</summary>
public class TodoCategory
{
    /// <summary>Gets or sets the primary key.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the category name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the items in this category.</summary>
    public List<TodoItem> Items { get; set; } = [];
}
