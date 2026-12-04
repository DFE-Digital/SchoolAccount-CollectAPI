using SchoolAccount.Collect.Application.Abstractions.Messaging;

namespace SchoolAccount.Collect.Application.Status.GetStatusesByAction;

public sealed record GetStatusesByActionQuery(GetStatusesByActionRequestModel Request)
    : IQuery<StatusResponse>;
