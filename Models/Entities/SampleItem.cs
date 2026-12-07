using System.ComponentModel.DataAnnotations;

namespace Moviewrap.Models;

/// <summary>Example domain model. Rename/replace with your theme's entities.</summary>
public class SampleItem
{
    public int Id { get; set; }

    [Required, StringLength(80)]
    public string Name { get; set; } = string.Empty;

    [StringLength(300)]
    public string Description { get; set; } = string.Empty;

    public decimal Price { get; set; }
    public ItemCategory Category { get; set; }
    public bool IsFavorite { get; set; }
}
