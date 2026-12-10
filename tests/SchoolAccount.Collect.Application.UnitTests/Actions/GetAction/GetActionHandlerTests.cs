using Microsoft.Extensions.Options;
using NSubstitute;
using SchoolAccount.Collect.Application.Actions.GetAction;
using SchoolAccount.Collect.Application.Configuration;
using SchoolAccount.Collect.SharedKernel;
using Shouldly;

namespace SchoolAccount.Collect.Application.UnitTests.Actions.GetAction;

public class GetActionHandlerTests
{
    private const string _actionId = "test-action-id";

    private const string _guidanceBaseUrl = "https://example.test/guidance";

    private const string _expectedGuidanceUrl = "https://example.test/guidance/test-action-id.json";

    private readonly ICollectionDatesReader _collectionDatesReader =
        Substitute.For<ICollectionDatesReader>();

    private readonly IOptionsSnapshot<GuidanceSettings> _guidanceSettings = Substitute.For<
        IOptionsSnapshot<GuidanceSettings>
    >();

    private readonly GetActionHandler _handler;

    public GetActionHandlerTests()
    {
        _guidanceSettings.Value.Returns(new GuidanceSettings());
        _handler = new GetActionHandler(_collectionDatesReader, _guidanceSettings);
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
    public async Task Handler_returns_response_mapped_from_collection_dates()
    {
        // Arrange
        GetActionQuery query = CreateQuery();
        CollectionDates collectionDates = CreateCollectionDates();

        _collectionDatesReader
            .GetCollectionDates(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(collectionDates);
        _guidanceSettings.Value.Returns(new GuidanceSettings { BaseUrl = _guidanceBaseUrl });

        // The mapping rules (phases, dates, current state) belong to GetActionMapper and
        // are covered by its own tests; here we only check the handler hands its output back.
        GetActionResponse expected = GetActionMapper.MapToGetActionResponse(
            _actionId,
            collectionDates,
            new Uri(_expectedGuidanceUrl)
        );

        // Act
        Result<GetActionResponse> result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.ActionName.ShouldBe(expected.ActionName);
        result.Value.GuidanceUrl.ShouldBe(expected.GuidanceUrl);
        result.Value.CurrentState.ShouldBe(expected.CurrentState);
        result.Value.Timeline.ShouldBe(expected.Timeline);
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
        result.Error.Description.ShouldBe(
            $"No collection dates were found for action: {_actionId}"
        );
    }

    [Theory]
    [InlineData(_guidanceBaseUrl, _expectedGuidanceUrl)]
    [InlineData(_guidanceBaseUrl + "/", _expectedGuidanceUrl)]
    [InlineData("", null)]
    [InlineData("not-a-url", null)]
    [InlineData(null, null)]
    public async Task Handler_returns_the_guidance_url_named_after_the_action(
        string? configuredBase,
        string? expectedGuidance
    )
    {
        // Arrange
        GetActionQuery query = CreateQuery();

        _collectionDatesReader
            .GetCollectionDates(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(CreateCollectionDates());
        _guidanceSettings.Value.Returns(new GuidanceSettings { BaseUrl = configuredBase });

        // Act
        Result<GetActionResponse> result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.GuidanceUrl?.ToString().ShouldBe(expectedGuidance);
    }

    [Fact]
    public async Task Handler_escapes_the_action_id_in_the_guidance_url()
    {
        // Arrange
        GetActionQuery query = new("action id/with spaces");

        _collectionDatesReader
            .GetCollectionDates(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(CreateCollectionDates());
        _guidanceSettings.Value.Returns(new GuidanceSettings { BaseUrl = _guidanceBaseUrl });

        // Act
        Result<GetActionResponse> result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.GuidanceUrl.ShouldNotBeNull();
        result.Value.GuidanceUrl.AbsoluteUri.ShouldBe(
            "https://example.test/guidance/action%20id%2Fwith%20spaces.json"
        );
    }

    private static GetActionQuery CreateQuery()
    {
        return new GetActionQuery(_actionId);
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
