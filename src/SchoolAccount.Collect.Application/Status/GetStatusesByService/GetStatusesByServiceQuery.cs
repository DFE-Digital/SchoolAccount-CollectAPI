using SchoolAccount.Collect.Application.Abstractions.Messaging;

namespace SchoolAccount.Collect.Application.Status.GetStatusesByService;

public sealed record GetStatusesByServiceQuery(GetStatusesByServiceRequestModel Request)
    : IQuery<StatusResponse>;
