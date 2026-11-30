namespace Domain.Entities;

public class User(String name = "newuser", String email = "", String password = "")
{
    public String Name { get; set; } = name;
    public String Email { get; set; } = email;
    public String Password { get; set; } = password;

}