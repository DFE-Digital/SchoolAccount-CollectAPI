using SchoolAccount.Collect.Application.Actions.GetAction;

namespace SchoolAccount.Collect.Application.Abstractions.Data;

public interface IActionDatesReader
{
    Task<ActionDates?> GetActionDates(string actionId, CancellationToken cancellationToken);
}
