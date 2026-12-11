using Domain.ValueObjects;

namespace Domain.Models;

public class Transaction(User sender, User receiver, int amount)
{
    public int Id { get; set; }
    public User Sender { get; set; } = sender;
    public User Receiver { get; set; } = receiver;
    public DateTime TransactionDate { get; } = DateTime.Now;

    public Money Amount { get; set; } = new(amount);
}