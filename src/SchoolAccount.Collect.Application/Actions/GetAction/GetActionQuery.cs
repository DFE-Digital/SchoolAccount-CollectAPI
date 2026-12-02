using SchoolAccount.Collect.Application.Abstractions.Messaging;
using SchoolAccount.Collect.Application.Census.GetCensusActions;

namespace SchoolAccount.Collect.Application.Actions.GetAction;

public sealed record GetActionQuery(GetActionRequestModel Request) : IQuery<GetActionResponse>;
