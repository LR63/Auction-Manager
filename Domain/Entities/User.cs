using System.ComponentModel.DataAnnotations;

namespace Domain.Entities;

public class User(String name = "newuser", String email = "", String password = "")
{
    public int Id { get; init; }
    
    [StringLength(50)]
    public String Name { get; set; } = name;
    
    public String Email { get; set; } = email;      // Change to class Email
    
    public String Password { get; set; } = password;    // Secure the password
}