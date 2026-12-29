using System.ComponentModel.DataAnnotations;

namespace Domain.Models;

public class Item
{
    public Item(string name, string description = "Unknown")
    {
        Name = name;
        Description = description;
    }

    private Item()
    {
        // Required by EF core
    }
    public int Id { get; init; }

    [StringLength(50)] public String Name { get; private set; } = string.Empty;

    [StringLength(300)] public String Description { get; private set; } = string.Empty;
}