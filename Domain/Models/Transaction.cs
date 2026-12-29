using Domain.ValueObjects;

namespace Domain.Models;

public class Transaction
{
    public Transaction(int senderId, int receiverId, Decimal amount)
    {
        SenderId = senderId;
        ReceiverId = receiverId;
        Amount = new Money(amount);
    }

    private Transaction()
    {
        // Required for EF Core
    }

    public int Id { get; init; }
    public int SenderId { get; private set; }
    public int ReceiverId { get; private set; }
    public DateTime TransactionDate { get; private set; } = DateTime.Now;
    public Money Amount { get; private set; } = new(0);
}