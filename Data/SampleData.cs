namespace Moviewrap.Data;

using Moviewrap.Models;

/// <summary>Static data built FROM the models (no database). Replace with theme content.</summary>
public static class SampleData
{
    public static List<SampleItem> Items { get; } = new()
    {
        new SampleItem { Id = 1, Name = "Sample one",   Description = "Replace with real, specific copy.", Price = 120, Category = ItemCategory.Featured },
        new SampleItem { Id = 2, Name = "Sample two",   Description = "Replace with real, specific copy.", Price = 80,  Category = ItemCategory.Popular },
        new SampleItem { Id = 3, Name = "Sample three", Description = "Replace with real, specific copy.", Price = 45,  Category = ItemCategory.New },
        new SampleItem { Id = 4, Name = "Sample four",  Description = "Replace with real, specific copy.", Price = 200, Category = ItemCategory.Featured },
    };
}
