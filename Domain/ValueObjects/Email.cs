using System.ComponentModel.DataAnnotations.Schema;
using System.Text.RegularExpressions;

namespace Domain.ValueObjects;

public partial class Email
{
    [GeneratedRegex(@"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$")]
    private static partial Regex EmailRegex { get; }

    public string Host { get; private set; } = null!;
    public string User { get; private set; } = null!;
    public string Address { get; private set; } = null!;

    public Email(string email)
    {
        if (String.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException("Email cannot be null or empty.");
        }

        if (!EmailRegex.IsMatch(email))
        {
            throw new ArgumentException("Email is not valid.");
        }

        string[] parts = email.Split('@');
        this.Address = email;
        this.User = parts[0];
        this.Host = parts[1];
    }

    private Email()
    {
        // Required by EF core
    }

    public override string ToString()
    {
        return Address;
    }

    public override bool Equals(object? obj)
    {
        return obj is Email other && Address.Equals(other.Address, StringComparison.OrdinalIgnoreCase);
    }

    public override int GetHashCode()
    {
        return StringComparer.OrdinalIgnoreCase.GetHashCode(Address);
    }
}