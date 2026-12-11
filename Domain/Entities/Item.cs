using System.ComponentModel.DataAnnotations;

namespace Domain.Entities;

public class Item(string name="Unknown", string description="Unknown")
{
    public int Id { get; init; }
    
    [StringLength(50)]
    public String Name { get; set; } = name;
    
    [StringLength(300)]
    public String Description { get; set; } = description;
}