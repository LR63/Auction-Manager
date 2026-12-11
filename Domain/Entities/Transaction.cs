using System.Runtime.InteropServices.JavaScript;

namespace Domain.Entities;

public class Transaction(User sender, User receiver, int amount)
{
    public int Id { get; set; }
    public User Sender { get; set; } = sender;
    public User Receiver { get; set; } = receiver;
    public DateTime TransactionDate { get; } = DateTime.Now;
    
    public int Amount { get; set; } = amount;
    // public Money Amount {get; set; }     // Uncomment this line and remove previous declaration of Amount
}