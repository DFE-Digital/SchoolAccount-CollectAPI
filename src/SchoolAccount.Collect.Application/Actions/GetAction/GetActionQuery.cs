using SchoolAccount.Collect.Application.Abstractions.Messaging;
using SchoolAccount.Collect.Application.Shared;

namespace SchoolAccount.Collect.Application.Actions.GetAction;

public sealed record GetActionQuery(string ActionId, UserDetails UserDetails)
    : IQuery<GetActionResponse>;
