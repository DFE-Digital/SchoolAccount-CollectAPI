using SchoolAccount.Collect.Application.Abstractions.Messaging;

namespace SchoolAccount.Collect.Application.Status.GetStatusesByCollection;

public sealed record GetStatusesByCollectionQuery(GetStatusesByCollectionRequestModel Request)
    : IQuery<StatusResponse>;
