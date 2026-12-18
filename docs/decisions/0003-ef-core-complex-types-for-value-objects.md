---
# These are optional metadata elements. Feel free to remove any of them.
status: accepted
date: "2026-12-18"
decision-makers: Aurélie Bariller, Lucie Rolland
---

# Use EF Core Complex Types to Persist Domain Value Objects

## Context and Problem Statement

Our `Domain` layer defines Value Objects (`Money`, `Email`, `AuctionDuration`) that are used inside entities (`User`, `Auction`, `Transaction`). When configuring Entity Framework Core in `AuctionDbContext`, EF Core cannot map these classes by default because Value Objects do not have a primary key (`Id`).
We need a clean way to persist Value Objects in SQLite while respecting DDD principles and keeping `Domain` decoupled from `Infrastructure`.

## Considered Options

* Adding an `Id` property to Value Objects and mapping them as regular entity tables
* Mapping Value Objects with `OwnsOne` (Owned Entity Types) in `AuctionDbContext`
* Mapping Value Objects with `ComplexProperty` (EF Core Complex Types) in `AuctionDbContext.OnModelCreating`

## Decision Outcome

Chosen option: "Mapping Value Objects with `ComplexProperty` in `AuctionDbContext.OnModelCreating`", because it matches DDD Value Object semantics without giving them an artificial database identity (`Id`).
Using `ComplexProperty` in `OnModelCreating` also avoids putting EF Core attributes inside `Domain`, keeps the columns inline in the parent tables, and fits well with modern EF Core in .NET 11 without the entity-tracking overhead of `OwnsOne`.

### Consequences

* Good, because Value Objects (`Money`, `Email`, `AuctionDuration`) keep pure DDD semantics with no primary key.
* Good, because all persistence configuration stays in `Infrastructure` (`AuctionDbContext.OnModelCreating`), preserving hexagonal separation.
* Good, because Value Object fields are stored directly in the `Users`, `Auctions`, and `Transactions` tables without extra tables or joins.
* Bad, because Value Objects and entities need `private` parameterless constructors and `private set` properties so EF Core can instantiate them when reading from SQLite.
