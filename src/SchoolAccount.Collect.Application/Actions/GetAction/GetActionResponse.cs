using SchoolAccount.Collect.Application.Actions.GetAction.Timeline;

namespace SchoolAccount.Collect.Application.Actions.GetAction;

public sealed class GetActionResponse
{
    public required string ActionName { get; init; }
    public required List<PhaseResponse> Timeline { get; init; }
}
