using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.ValueObjects;

[ComplexType]
public class AuctionDuration(int minutes = 60)
{
    public TimeSpan Duration { get; } = TimeSpan.FromMinutes(minutes);

    public override string ToString()
    {
        return $"{Duration.TotalMinutes} minutes";
    }

    public override bool Equals(object? obj)
    {
        return obj is AuctionDuration other && Duration.Equals(other.Duration);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Duration);
    }

    public DateTime GetEndDate(DateTime startDate)
    {
        return startDate.Add(Duration);
    }
}