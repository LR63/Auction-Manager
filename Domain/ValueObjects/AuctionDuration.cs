using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.ValueObjects;

public class AuctionDuration

{
    public AuctionDuration(int? minutes)
    {
        Duration = TimeSpan.FromMinutes(minutes ?? 60);
    }

    private AuctionDuration()
    {
        // Required by EF core
    }

    public TimeSpan Duration { get; private set; }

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