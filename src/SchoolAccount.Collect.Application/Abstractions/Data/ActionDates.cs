namespace SchoolAccount.Collect.Application.Abstractions.Data;

/// <summary>
/// An action's open, due and close dates, each with its Europe/London offset (GMT or BST).
/// </summary>
public sealed class ActionDates
{
    public DateTimeOffset OpenDate { get; init; }

    public DateTimeOffset DueDate { get; init; }

    public DateTimeOffset CloseDate { get; init; }
}
