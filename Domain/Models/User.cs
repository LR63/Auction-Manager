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

    [StringLength(50)] public String Name { get; private set; } = null!;

    public Email Email { get; private set; } = null!;

    public String Password { get; private set; } = string.Empty;   // Secure the password

    public Money Money { get; private set; } = new(0);

    public override bool Equals(object? obj)
    {
        ArgumentNullException.ThrowIfNull(obj);
        User other = (User)obj;
        return other.Id == Id;
    }
    public override int GetHashCode()
    {
        return HashCode.Combine(Id);
    }

    public void ChangeEmail(Email newEmail)
    {
        ArgumentNullException.ThrowIfNull(newEmail);
        Email = newEmail;
    }

    public void ChangePassword(string password)
    {
        ArgumentNullException.ThrowIfNull(password);
        Password = password;
    }

    public void ChangeName(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        Name = name;
    }
}