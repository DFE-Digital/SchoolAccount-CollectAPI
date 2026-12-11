# Testing Standards

This guide covers the conventions and practices for writing tests in this solution. The goals are tests that are easy
to read, easy to maintain, and trustworthy.

Tests use [xUnit](https://xunit.net/), [NSubstitute](https://nsubstitute.github.io/), and
[Shouldly](https://docs.shouldly.org/).

---

## What makes a good unit test

A good unit test is:

- **Fast** - it runs in milliseconds with no I/O or network calls
- **Isolated** - it has no dependencies on external state, files, databases, or other tests
- **Repeatable** - it produces the same result every time it runs
- **Self-checking** - it passes or fails without human interpretation
- **Focused** - it tests one behaviour

---

## Naming

Test method names should read as a plain statement of what the system does under a given condition:

```csharp
public void Organisation_is_closed_at_exact_closing_time_on_a_weekday()
public void Organisation_takes_into_account_daylight_savings_for_open_on_a_weekday()
```

Avoid names that describe the test mechanics (`Test_GetOpenStatus_1`) or that are so generic they provide no signal
when they fail (`Returns_correct_result`).

A good name answers: *what does the system do, and when?*

---

## One nested class per method under test

When a class has more than one method under test, group the tests for each method in a nested class named after that
method. The outer class is named after the class under test:

```csharp
public static class GetActionMapperTests
{
    private static readonly DateTimeOffset _now = new(2026, 6, 10, 12, 0, 0, TimeSpan.Zero);

    public class ToTimeline
    {
        [Fact]
        public void Contains_open_due_and_closed_phases_in_order()
        {
            // ...
        }
    }

    public class MapToGetActionResponse
    {
        [Fact]
        public void Uses_the_action_id_as_the_action_name()
        {
            // ...
        }
    }
}
```

Test Explorer and test results then read as class, method, then behaviour
(`GetActionMapperTests+ToTimeline.Contains_open_due_and_closed_phases_in_order`), so a failure shows straight away which
method broke.

- Name the nested class exactly after the method. Put all overloads of a method in the same nested class.
- Don't repeat the method name in the test names; the nested class already provides it.
- Make nested classes `public`, or xUnit will not discover them.
- Keep constants and helpers shared across methods on the outer class as `private static` members, which the nested
  classes can use. Make the outer class `static` when that is all it holds. Dependencies such as substitutes belong in
  the nested class that uses them.

When the class under test has a single method under test, such as a handler's `Handle`, leave the tests at the top
level of the test class. A nested class would add nothing the outer class name doesn't already say.

---

## Structure: Arrange, Act, Assert

Follow the AAA pattern. Use comments to mark each section:

```csharp
[Fact]
public void Laestab_is_separated_into_localAuthorityCode_and_establishmentNumber()
{
    // Arrange
    const string laestab = "3214567";

    // Act
    var laestabValue = new LaestabValue(laestab);

    // Assert
    laestabValue.LocalAuthorityCode.ShouldBe("321");
    laestabValue.EstablishmentNo.ShouldBe("4567");
}
```

Use and ampersand when joining two stages together i.e when the Act is a single expression, Act and Assert can be combined on one line:

```csharp
[Fact]
public void Organisation_is_closed_at_exact_closing_time_on_a_weekday()
{
    // Arrange
    var exactClosingTime = new DateTime(2026, 2, 11, 15, 30, 0, DateTimeKind.Utc);

    // Act & Assert
    GetStatusAt(exactClosingTime).ShouldBe(OrgStatus.Closed);
}
```

---

## One behaviour per test

Each test should verify a single behaviour. If a test fails, it should be immediately clear what broke.

Avoid multiple Act tasks in one test. If you find yourself asserting several different outcomes, split into separate
tests or use a parameterised `[Theory]` when testing the same behaviour for similar inputs.

---

## Keep assertions purposeful

Each assertion should use the most specific method for the value being checked i.e. use ShouldBe for primitives, strings and records, use ShouldBeEquivalentTo for classes that don’t override equality.

```csharp
// Good
headingElement.ShouldBe($"Hello {FakeGivenName} {FakeFamilyName}");

// Avoid
headingElement.ShouldBeEquivalentTo($"Hello {FakeGivenName} {FakeFamilyName}");
```

Assertions should never be skipped by null-conditional calls such as `?.ShouldBe`, which would let a test pass silently on null.

```csharp
// Good
context.Organisation.EstablishmentNumber!.ShouldBe("2091");

// Avoid
context.Organisation.EstablishmentNumber?.ShouldBe("2091");
```

Avoid redundant assertions that restate something already guaranteed or already covered by a stricter check (such as `ShouldNotBeNull` on a value that can’t be null).

```csharp
// Good
response.StatusCode.ShouldBe(HttpStatusCode.OK);

// Avoid
response.StatusCode.ShouldNotBe(HttpStatusCode.Redirect);
response.StatusCode.ShouldBe(HttpStatusCode.OK);
```

Where several assertions genuinely target the same object, group them with `ShouldSatisfyAllConditions` so every failure is reported together and the test stays readable. When using `ShouldSatisfyAllConditions` move success checks above to not hide the root cause.
Additionally, do not use null suppression `!` and instead move the check outside the condition, you can split into multiple `ShouldSatisfyAllConditions` if needed.

```csharp
// Good
var organisation = context.Organisation.ShouldNotBeNull();
var localAuthority = organisation.LocalAuthority.ShouldNotBeNull();

context.ShouldSatisfyAllConditions(
    user => user.IsAuthenticated.ShouldBeTrue(),
    user => user.GivenName.ShouldBe(givenName),
);

organisation.ShouldSatisfyAllConditions(
    org => org.Id.ShouldBe("2E774B32-E4DB-445B-B915-736C777FF5A4"),
    org => org.Name.ShouldBe("East Herrington Primary Academy"),
);

localAuthority.ShouldSatisfyAllConditions(
    la => la.Id.ShouldBe("502EF2E9-2CA6-4905-9BF7-E80695BD5717"),
    la => la.Code.ShouldBe("394")
);

// Avoid
context.ShouldSatisfyAllConditions(
            user => user.IsAuthenticated.ShouldBeTrue(),
            user => user.GivenName.ShouldBe(givenName),
            user => user.Organisation.ShouldNotBeNull(),
            user => user.Organisation!.Id.ShouldBe("2E774B32-E4DB-445B-B915-736C777FF5A4"),
            user => user.Organisation!.Name.ShouldBe("East Herrington Primary Academy"),
            user => user.Organisation!.LocalAuthority.ShouldNotBeNull(),
            user =>
                user.Organisation!.LocalAuthority!.Id.ShouldBe(
                    "502EF2E9-2CA6-4905-9BF7-E80695BD5717"
                ),
            user => user.Organisation!.LocalAuthority!.Code.ShouldBe("394")
        );
```

---

## Descriptive variable names

Variable names should reflect the actual value and its significance in the scenario, not a generic label:

```csharp
// Good
var exactClosingTime = new DateTime(2026, 2, 11, 15, 30, 0, DateTimeKind.Utc);
var eightThirtyAmBST = new DateTime(2026, 7, 15, 7, 30, 0, DateTimeKind.Utc);

// Avoid
var time = new DateTime(2026, 2, 11, 15, 30, 0, DateTimeKind.Utc);
var dt = new DateTime(2026, 7, 15, 7, 30, 0, DateTimeKind.Utc);
```

A misleading name is worse than a generic one, it actively misdirects the reader.

---

## Reduce repetition with helper methods

When multiple tests share the same setup steps, extract a private helper method rather than repeating the setup in
every test. This keeps each test focused on what makes it distinct:

```csharp
private OrgStatus GetStatusAt(DateTime utc)
{
    var timeProvider = new FakeTimeProvider(utc);
    return new StatusCalculator(timeProvider).GetOpenStatus();
}

[Fact]
public void Organisation_is_open_during_school_hours_on_a_weekday()
{
    // Arrange
    var nineAm = new DateTime(2026, 2, 11, 9, 0, 0, DateTimeKind.Utc);

    // Act & Assert
    GetStatusAt(nineAm).ShouldBe(OrgStatus.Open);
}
```

Prefer helper methods over constructor-based setup. Constructor setup runs for every test regardless of need, can
obscure what each test depends on, and xUnit creates a new class instance per test anyway so the benefit is minimal.

---

## Avoid null suppression

When a value is nullable, use the return value of Shouldly’s `ShouldNotBeNull()` instead of the null-forgiving operator `!`. It asserts the value isn’t null and returns it as the non-nullable type.

```csharp
// Good
var organisation = context.Organisation.ShouldNotBeNull();
organisation.ShouldSatisfyAllConditions(
            org => org.Id.ShouldBe("2E774B32-E4DB-445B-B915-736C777FF5A4"),
            org => org.Name.ShouldBe("East Herrington Primary Academy"),
        );

// Avoid
context.ShouldSatisfyAllConditions(
            user => user.Organisation.ShouldNotBeNull(),
            user => user.Organisation!.Id.ShouldBe("2E774B32-E4DB-445B-B915-736C777FF5A4"),
            user => user.Organisation!.Name.ShouldBe("East Herrington Primary Academy"),
        );
```

From the above example the not null assertion happens on a variable which allows us to remove the `!` null suppression from within the `ShouldSatisfyAllConditions` block.

---

## Parameterised tests

When multiple test cases share the same logic and differ only in their inputs, use `[Theory]` with `[InlineData]`
rather than duplicating the test body:

```csharp
[Theory]
[InlineData("", 0)]
[InlineData(",", 0)]
[InlineData("1,2", 3)]
public void Add_returns_expected_sum(string input, int expected)
{
    var calculator = new StringCalculator();

    var actual = calculator.Add(input);

    actual.ShouldBe(expected);
}
```

Use `[Fact]` when a test stands on its own with a clear, distinct name. Use `[Theory]` when you are verifying the
same behaviour across a range of inputs.

---

## Avoid logic in tests

Do not include `if`, `for`, `foreach`, `switch`, or string concatenation in test bodies. Logic in tests creates
the risk of bugs in the tests themselves, which undermines their value.

If you need to cover multiple cases, use `[Theory]` instead.

---

## Avoid infrastructure dependencies

Unit tests must not touch the file system, database, network, or clock. Use interfaces to abstract anything
that would otherwise be a fixed external dependency.

No test should depend on the date or time it runs. Inject .NET's `TimeProvider` into any class that needs the
current time, rather than calling `DateTime.Now` or `DateTime.UtcNow`. In tests, use `FakeTimeProvider` from
`Microsoft.Extensions.TimeProvider.Testing`, which also controls timers and delays:

```csharp
var timeProvider = new FakeTimeProvider(new DateTime(2026, 2, 11, 9, 0, 0, DateTimeKind.Utc));
```

In integration tests, register it as `TimeProvider` so it replaces the real clock:

```csharp
services.AddSingleton<TimeProvider>(_timeProvider);
```

The same applies to test data: builders should default to fixed dates, not today's.

---

## Test public behaviour, not private methods

Private methods are implementation details. Test the public method that exercises them. If a private method seems
worth testing directly, consider whether it should be extracted to its own class with a public interface.

---

## Further reading

- [Best practices for writing unit tests (.NET)](https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-best-practices) - Microsoft Learn
- [You are naming your tests wrong](https://enterprisecraftsmanship.com/posts/you-naming-tests-wrong/) - Enterpise Craftmanship
- [xUnit documentation](https://xunit.net/docs/getting-started/net/cmdline)
- [NSubstitute documentation](https://nsubstitute.github.io/help/getting-started/)
- [Shouldly documentation](https://docs.shouldly.org/)
