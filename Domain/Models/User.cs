using System.ComponentModel.DataAnnotations;

using Domain.ValueObjects;

namespace Domain.Models;

public class User(String name = "newuser", Email? email = null, String password = "")
{
    public int Id { get; init; }

    [StringLength(50)]
    public String Name { get; set; } = name;

    public Email Email { get; set; } = email ?? new Email("");

    public String Password { get; set; } = password;    // Secure the password

    public Money Money { get; set; } = new(0);
}