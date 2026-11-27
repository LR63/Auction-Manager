---
# These are optional metadata elements. Feel free to remove any of them.
status: accepted
date: "2026-11-27"
decision-makers: Aurélie Bariller, Lucie Rolland
---

# Use dotnet format, .editorconfig, and SonarAnalyzer for Code Quality and CI Enforcement

## Context and Problem Statement

We need a consistent way to enforce coding conventions, maintain uniform formatting between developers, and detect bugs or code smells early. These checks must be automated both locally and inside our GitLab CI pipeline.

## Considered Options

- `StyleCop.Analyzers` (focuses strictly on syntactic layout and XML documentation rules)
- Native .NET SDK tooling (`dotnet format`, `.editorconfig`) with `SonarAnalyzer.CSharp`, centralized via `Directory.Build.props`

## Decision Outcome

Chosen option: Native .NET SDK tooling with `SonarAnalyzer.CSharp`, because it requires no external server infrastructure and so we have a single, standardized configuration in .editorconfig and Directory.Build.props. Moreover, StyleCop is often behind the times when it comes to modern syntax so, as we use .NET 11, it's better to use Native .NET tools. 
This is also inside our GitLab pipeline so we don't push bad code and avoid technical debt.


### Consequences

* Good, because code formatting and style conventions are unified across all developers.
* Good, because Sonar and built-in Roslyn analyzers catch potential bugs, code smells, and bad practices directly at compile time.
* Good, because `Directory.Build.props` applies analyzer settings globally across all `.csproj` files without duplicating configuration.
* Good, because the GitLab CI pipeline automatically blocks any push or merge request that fails `dotnet format --verify-no-changes`.