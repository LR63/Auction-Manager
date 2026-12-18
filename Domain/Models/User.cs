using System.ComponentModel.DataAnnotations;

using Domain.ValueObjects;

namespace Domain.Models;

public class User
{
    public User(String name, Email email, String password = "")
    {
        ArgumentNullException.ThrowIfNull(email);

        Name = name;
        Email = email;
        Password = password;
    }

    private User()
    {
        // Required for EF Core
    }

    public int Id { get; init; }

    [StringLength(50)] public String Name { get; set; } = null!;

    public Email Email { get; set; } = null!;

    public String Password { get; set; } = string.Empty;   // Secure the password

    public Money Money { get; set; } = new(0);
}