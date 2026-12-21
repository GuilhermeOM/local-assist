---
name: csharp-xunit
description: Create or review C# unit tests using xUnit, Moq, and FluentAssertions, including data-driven tests.
---

# C# unit tests

Create tests that demonstrate relevant behavior and are easy to read and maintain. Read `docs/testing.md` and inspect existing test projects before changing the suite.

## Structure

- Use the existing `tests/Local.Assist.UnitTest` project. Add production project references when necessary and preserve the configured test execution packages.
- Group tests by component or feature. Name classes `<ClassUnderTest>Tests` and methods `Method_Scenario_ExpectedBehavior`.
- Organize each test into Arrange, Act, and Assert, explicitly marking each section with `// Arrange`, `// Act`, and `// Assert` comments. Keep one clear scenario per test, with understandable data and expectations and only necessary assertions.
- Cover relevant success, failure, and boundary cases. Prefer observable results and effects over internal details; tests must be independent, deterministic, and runnable in any order.

## xUnit

- Use `[Fact]` for one scenario and `[Theory]` with `[InlineData]` for simple data. Use `[MemberData]` or `[ClassData]` for complex data; create a custom `DataAttribute` only when necessary. Use meaningful parameter names.
- Use the constructor and `IDisposable` for per-test setup and cleanup. Use `IClassFixture<T>` or `ICollectionFixture<T>` when sharing resources improves clarity without creating dependencies between tests.
- Use `[Trait]` for categorization when useful and `ITestOutputHelper` for diagnostics. If a test must be skipped, document the reason and report that it was not validated.

## Moq and FluentAssertions

- When a dependency mock is used across tests in a class, prefer a private readonly `Mock<T>` field initialized in the test class constructor. Name it `_<dependencyName>Mock` (for example, `_nominatimHttpClientMock`). Configure scenario-specific behavior within each test; xUnit creates a new test class instance per test, keeping mocks independent.
- Use Moq to mock dependencies and isolate the unit. Configure only what the scenario needs; use `Verify` when the interaction is part of the behavior. Do not introduce another library for functionality already covered by Moq.
- Use FluentAssertions for assertions, including equality, identity, booleans, collections, regular expressions, and synchronous or asynchronous exceptions. Prefer assertions and messages that express intent. Do not add another library for functionality already covered by FluentAssertions.
- Do not depend on real networks, microphones, LLMs, or clocks in unit tests. Reserve real integrations for the integration test project.

## Validation

Run relevant tests with `dotnet test`, for example `dotnet test tests/Local.Assist.UnitTest/Local.Assist.UnitTest.csproj`. Check discovered, passed, skipped, and failed tests; report what ran and any blockers. Do not treat the absence of tests as validation.
