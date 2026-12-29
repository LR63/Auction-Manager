using Domain.ValueObjects;

namespace Domain.Models;

public class Transaction
{
    public Transaction(User sender, User receiver, Decimal amount)
    {
        Sender = sender;
        Receiver = receiver;
        Amount = new Money(amount);
    }

    private Transaction()
    {
        // Required for EF Core
    }

    public int Id { get; init; }
    public User Sender { get; private set; } = null!;
    public User Receiver { get; private set; } = null!;
    public DateTime TransactionDate { get; private set; } = DateTime.Now;
    public Money Amount { get; private set; } = new(0);
}