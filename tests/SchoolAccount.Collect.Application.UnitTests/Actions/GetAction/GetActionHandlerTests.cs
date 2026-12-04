using NSubstitute;
using SchoolAccount.Collect.Application.Actions.GetAction;
using SchoolAccount.Collect.Application.Actions.GetAction.Timeline;
using SchoolAccount.Collect.Application.Helpers;
using SchoolAccount.Collect.SharedKernel;
using Shouldly;

namespace SchoolAccount.Collect.Application.UnitTests.Actions.GetAction;

public class GetActionHandlerTests
{
    private const string _actionId = "test-action-id";

    private readonly ICollectionDatesReader _collectionDatesReader =
        Substitute.For<ICollectionDatesReader>();

    private readonly GetActionHandler _handler;

    public GetActionHandlerTests()
    {
        _handler = new GetActionHandler(_collectionDatesReader, new TimelineResponseBuilder());
    }

    [Fact]
    public async Task Handler_returns_action_name_from_request()
    {
        // Arrange
        GetActionQuery query = CreateQuery();

        _collectionDatesReader
            .GetCollectionDates(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(CreateCollectionDates());

        // Act
        Result<GetActionResponse> result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.ActionName.ShouldBe(_actionId);
    }

    [Fact]
    public async Task Handler_returns_timeline_built_from_collection_dates()
    {
        // Arrange
        GetActionQuery query = CreateQuery();
        CollectionDates collectionDates = CreateCollectionDates();

        _collectionDatesReader
            .GetCollectionDates(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(collectionDates);

        // Act
        Result<GetActionResponse> result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result
            .Value.Timeline.Phases.Select(phase => phase.DateFrom)
            .ShouldBe([
                collectionDates.OpenDate.ToLondonTime(),
                collectionDates.DueDate.ToLondonTime(),
                collectionDates.CloseDate.ToLondonTime(),
            ]);
    }

    [Fact]
    public async Task Handler_reads_collection_dates_for_the_requested_action()
    {
        // Arrange
        GetActionQuery query = CreateQuery();
        using var cancellationTokenSource = new CancellationTokenSource();

        _collectionDatesReader
            .GetCollectionDates(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(CreateCollectionDates());

        // Act
        await _handler.Handle(query, cancellationTokenSource.Token);

        // Assert
        await _collectionDatesReader
            .Received(1)
            .GetCollectionDates(_actionId, cancellationTokenSource.Token);
    }

    [Fact]
    public async Task Handler_returns_not_found_when_collection_dates_cannot_be_found()
    {
        // Arrange
        GetActionQuery query = CreateQuery();

        _collectionDatesReader
            .GetCollectionDates(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(null as CollectionDates);

        // Act
        Result<GetActionResponse> result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsFailure.ShouldBeTrue();
        result.Error.Type.ShouldBe(ErrorType.NotFound);
        result.Error.Code.ShouldBe("GetAction");
        result.Error.Description.ShouldContain(_actionId);
    }

    private static GetActionQuery CreateQuery()
    {
        var requestModel = new GetActionRequestModel { ActionId = _actionId };

        return new GetActionQuery(requestModel);
    }

    private static CollectionDates CreateCollectionDates()
    {
        return new CollectionDates
        {
            OpenDate = new DateTime(2026, 1, 5, 9, 0, 0, DateTimeKind.Utc),
            DueDate = new DateTime(2026, 2, 10, 17, 0, 0, DateTimeKind.Utc),
            CloseDate = new DateTime(2026, 3, 20, 23, 59, 0, DateTimeKind.Utc),
        };
    }
}
