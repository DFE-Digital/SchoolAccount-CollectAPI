using SchoolAccount.Collect.Application.Abstractions.Messaging;

namespace SchoolAccount.Collect.Application.Timeline.GetTimeline;

public sealed record GetTimelineQuery(GeTimelineRequestModel Request) : IQuery<TimelineResponse>;
