using Domain.ValueObjects;

namespace Tests.Domain;

public class ValueObjectsTests
{

    // -------------------- Emails ---------------------
    [Fact]
    public void TestEmail1()
    {
        // Tests with invalid emails
        Assert.Throws<ArgumentException>(() => new Email(""));
        Assert.Throws<ArgumentException>(() => new Email("jean123"));
        Assert.Throws<ArgumentException>(() => new Email("jean123@"));
        Assert.Throws<ArgumentException>(() => new Email("@gmail.com"));
        Assert.Throws<ArgumentException>(() => new Email("jean123@gmail"));
        Assert.Throws<ArgumentException>(() => new Email("jean123@gmail."));
        Assert.Throws<ArgumentException>(() => new Email("jean123@gmail.com."));
    }

    [Fact]
    public void TestEmail2()
    {
        // Tests with valid emails
        Email email1 = new("jean123@gmail.com");
        Assert.Equal("jean123", email1.User);
        Assert.Equal("gmail.com", email1.Host);
        Assert.Equal("jean123@gmail.com", email1.ToString());

        Email email2 = new("JEAN123@GMAIL.COM");
        Assert.True(email1.Equals(email2));
        Assert.True(email1.GetHashCode().Equals(email2.GetHashCode()));

        Email email3 = new("Jean123@yahoo.com");
        Assert.False(email1.Equals(email3));
    }

    // -------------------- Money ---------------------
    [Fact]
    public void TestMoney1()
    {
        // Tests Equals and ToString
        Money money1 = new(100m, "USD");
        Money money2 = new(91.45m, "EUR");
        Money money3 = new(100m, "EUR");

        Assert.Equal("100 USD", money1.ToString());
        Assert.Equal("91.45 EUR", money2.ToString());

        Assert.True(money1.Equals(money2.ChangeCurrency("USD")));
        Assert.False(money1.ChangeCurrency("USD").Equals(money3));
    }

    [Fact]
    public void TestMoney2()
    {
        // Tests Add
        Money money1 = new(100m, "USD");
        Money money2 = new(50m, "USD");
        Money money3 = new(91.45m, "EUR");
        Assert.Equal("150 USD", money1.Add(money2).ToString());
        Assert.Throws<InvalidOperationException>(() => money1.Add(money3));
    }

    [Fact]
    public void TestMoney3()
    {
        // Tests ChangeCurrency
        Money money1 = new(100m, "USD");
        Money money2 = new(91.45m, "EUR");
        Assert.Equal("100 USD", money1.ChangeCurrency("USD").ToString());
        Assert.Equal("91.45 EUR", money2.ChangeCurrency("EUR").ToString());

        Assert.Equal("91.45 EUR", money1.ChangeCurrency("EUR").ToString());
        Assert.Equal("100 USD", money2.ChangeCurrency("USD").ToString());
        Assert.Throws<InvalidOperationException>(() => money1.ChangeCurrency("ABC"));
    }

    [Fact]
    public void TestMoney4()
    {
        // Tests null or space values as a currency
        Assert.Throws<InvalidOperationException>(() => new Money(100m, ""));
        Assert.Throws<InvalidOperationException>(() => new Money(100m, "  "));
    }

    // -------------------- AuctionDuration ---------------------
    [Fact]
    public void TestAuctionDuration1()
    {
        // Tests GetEndDate
        AuctionDuration duration1 = new(120);
        DateTime startDate = new(2026, 11, 21, 0, 0, 0, DateTimeKind.Utc);
        Assert.Equal(new DateTime(2026, 11, 21, 2, 0, 0, DateTimeKind.Utc), duration1.GetEndDate(startDate));
    }
}