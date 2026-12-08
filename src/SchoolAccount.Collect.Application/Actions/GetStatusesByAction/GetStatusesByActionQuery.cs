using SchoolAccount.Collect.Application.Abstractions.Messaging;
using SchoolAccount.Collect.Application.Shared;

namespace SchoolAccount.Collect.Application.Actions.GetStatusesByAction;

public sealed record GetStatusesByActionQuery(string ActionId, IReadOnlyList<OrgDetails> OrgDetails)
    : IQuery<IReadOnlyList<StatusResponse>>;
