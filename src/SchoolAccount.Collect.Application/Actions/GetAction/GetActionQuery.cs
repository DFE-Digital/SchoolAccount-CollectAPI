using SchoolAccount.Collect.Application.Abstractions.Messaging;

namespace SchoolAccount.Collect.Application.Actions.GetAction;

public sealed record GetActionQuery(GetActionRequestModel Request) : IQuery<GetActionResponse>;
