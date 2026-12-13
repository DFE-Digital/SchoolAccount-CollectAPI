using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;
using NSubstitute;
using SchoolAccount.Collect.Application.Abstractions.Data;
using SchoolAccount.Collect.Application.Actions.GetAction;
using SchoolAccount.Collect.Application.Configuration;
using SchoolAccount.Collect.Application.Shared;
using SchoolAccount.Collect.SharedKernel;
using Shouldly;

namespace SchoolAccount.Collect.Application.UnitTests.Actions.GetAction;

public class GetActionHandlerTests
{
    private const string _actionId = "test-action-id";
    private const string _guidanceBaseUrl = "https://example.test/guidance";
    private const string _expectedGuidanceUrl = "https://example.test/guidance/test-action-id.json";

    private static readonly DateTimeOffset _now = new(2026, 3, 1, 12, 0, 0, TimeSpan.Zero);

    // Dependencies, in the handler's constructor order
    private readonly IActionDatesReader _actionDatesReader = Substitute.For<IActionDatesReader>();
    private readonly IOptionsSnapshot<GuidanceSettings> _guidanceSettings = Substitute.For<
        IOptionsSnapshot<GuidanceSettings>
    >();
    private readonly FakeTimeProvider _timeProvider = new(_now);

    private readonly GetActionHandler _handler;

    public GetActionHandlerTests()
    {
        _guidanceSettings.Value.Returns(new GuidanceSettings());
        _handler = new GetActionHandler(_actionDatesReader, _guidanceSettings, _timeProvider);
    }

    [Fact]
    public async Task Handler_returns_action_name_from_request()
    {
        // Arrange
        var query = CreateQuery();

        _actionDatesReader
            .GetActionDates(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(CreateActionDates());

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.ActionName.ShouldBe(_actionId);
    }

    [Fact]
    public async Task Handler_returns_response_mapped_from_action_dates()
    {
        // Arrange
        var query = CreateQuery();
        var actionDates = CreateActionDates();

        _actionDatesReader
            .GetActionDates(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(actionDates);
        _guidanceSettings.Value.Returns(new GuidanceSettings { BaseUrl = _guidanceBaseUrl });

        // The timeline rules and the mapping have their own tests; here we only check the
        // handler hands their output back.
        var expected = GetActionMapper.MapToGetActionResponse(
            _actionId,
            ActionTimelineCalculator.Calculate(actionDates, _now),
            new Uri(_expectedGuidanceUrl),
            interested: true
        );

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.ActionName.ShouldBe(expected.ActionName);
        result.Value.GuidanceUrl.ShouldBe(expected.GuidanceUrl);
        result.Value.CurrentState.ShouldBe(expected.CurrentState);
        result.Value.Interested.ShouldBe(expected.Interested);
        result
            .Value.Timeline.Select(phase => (phase.Key, phase.State, phase.DateFrom.ToString("O")))
            .ShouldBe(
                expected.Timeline.Select(phase =>
                    (phase.Key, phase.State, phase.DateFrom.ToString("O"))
                )
            );
    }

    [Theory]
    [InlineData("2026-01-05T08:59:59+00:00", PhaseState.Upcoming)]
    [InlineData("2026-01-05T09:00:00+00:00", PhaseState.Open)]
    [InlineData("2026-06-20T22:59:00+00:00", PhaseState.Closed)]
    public async Task Handler_works_out_the_current_state_from_the_time_provider(
        string now,
        PhaseState expectedState
    )
    {
        // Arrange
        var timeProvider = new FakeTimeProvider(
            DateTimeOffset.Parse(now, System.Globalization.CultureInfo.InvariantCulture)
        );
        var handler = new GetActionHandler(_actionDatesReader, _guidanceSettings, timeProvider);
        _actionDatesReader
            .GetActionDates(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(CreateActionDates());

        // Act
        var result = await handler.Handle(CreateQuery(), CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.CurrentState.ShouldBe(expectedState);
    }

    [Fact]
    public async Task Handler_reads_dates_for_the_requested_action()
    {
        // Arrange
        var query = CreateQuery();
        using var cancellationTokenSource = new CancellationTokenSource();

        _actionDatesReader
            .GetActionDates(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(CreateActionDates());

        // Act
        await _handler.Handle(query, cancellationTokenSource.Token);

        // Assert
        await _actionDatesReader
            .Received(1)
            .GetActionDates(_actionId, cancellationTokenSource.Token);
    }

    [Fact]
    public async Task Handler_returns_not_found_when_the_action_has_no_dates()
    {
        // Arrange
        _actionDatesReader
            .GetActionDates(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(null as ActionDates);

        // Act
        var result = await _handler.Handle(CreateQuery(), CancellationToken.None);

        // Assert
        result.IsFailure.ShouldBeTrue();
        result.Error.Type.ShouldBe(ErrorType.NotFound);
        result.Error.Code.ShouldBe("Actions.NotFound");
        result.Error.Description.ShouldBe($"The action '{_actionId}' was not found.");
    }

    [Fact]
    public async Task Handler_returns_interested_when_an_organisation_is_an_establishment()
    {
        // Arrange
        var query = new GetActionQuery(
            _actionId,
            CreateUserDetails(
                CreateOrganisation(localAuthorityCode: null, establishmentNumber: null),
                CreateOrganisation(localAuthorityCode: "394", establishmentNumber: "2091")
            )
        );

        _actionDatesReader
            .GetActionDates(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(CreateActionDates());

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.Interested.ShouldBeTrue();
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData("394", null)]
    [InlineData(null, "2091")]
    [InlineData("", "")]
    public async Task Handler_returns_not_interested_with_the_timeline_when_no_organisation_is_an_establishment(
        string? localAuthorityCode,
        string? establishmentNumber
    )
    {
        // Arrange
        var query = new GetActionQuery(
            _actionId,
            CreateUserDetails(CreateOrganisation(localAuthorityCode, establishmentNumber))
        );

        _actionDatesReader
            .GetActionDates(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(CreateActionDates());

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.Interested.ShouldBeFalse();
        result.Value.Timeline.Count.ShouldBe(3);
    }

    [Fact]
    public async Task Handler_returns_not_interested_when_the_user_has_no_organisations()
    {
        // Arrange
        var query = new GetActionQuery(_actionId, CreateUserDetails());

        _actionDatesReader
            .GetActionDates(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(CreateActionDates());

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.Interested.ShouldBeFalse();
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
        var query = CreateQuery();

        _actionDatesReader
            .GetActionDates(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(CreateActionDates());
        _guidanceSettings.Value.Returns(new GuidanceSettings { BaseUrl = configuredBase });

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.GuidanceUrl?.ToString().ShouldBe(expectedGuidance);
    }

    [Fact]
    public async Task Handler_escapes_the_action_id_in_the_guidance_url()
    {
        // Arrange
        var query = new GetActionQuery("action id/with spaces", CreateUserDetails());

        _actionDatesReader
            .GetActionDates(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(CreateActionDates());
        _guidanceSettings.Value.Returns(new GuidanceSettings { BaseUrl = _guidanceBaseUrl });

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.GuidanceUrl.ShouldNotBeNull();
        result.Value.GuidanceUrl.AbsoluteUri.ShouldBe(
            "https://example.test/guidance/action%20id%2Fwith%20spaces.json"
        );
    }

    private static GetActionQuery CreateQuery()
    {
        return new GetActionQuery(
            _actionId,
            CreateUserDetails(
                CreateOrganisation(localAuthorityCode: "394", establishmentNumber: "2091")
            )
        );
    }

    private static UserDetails CreateUserDetails(params List<OrgDetails> organisations)
    {
        return new UserDetails
        {
            Id = "test-user-id",
            Email = "test.user@email.com",
            OrgDetails = organisations,
        };
    }

    private static OrgDetails CreateOrganisation(
        string? localAuthorityCode,
        string? establishmentNumber
    )
    {
        return new OrgDetails
        {
            Id = "test-organisation-id",
            Name = "test-organisation-name",
            CategoryId = "001",
            Ukprn = "test-ukprn",
            LocalAuthorityCode = localAuthorityCode,
            EstablishmentNumber = establishmentNumber,
        };
    }

    private static ActionDates CreateActionDates()
    {
        return new ActionDates
        {
            OpenDate = new DateTimeOffset(2026, 1, 5, 9, 0, 0, TimeSpan.Zero),
            DueDate = new DateTimeOffset(2026, 2, 10, 17, 0, 0, TimeSpan.Zero),
            CloseDate = new DateTimeOffset(2026, 6, 20, 23, 59, 0, TimeSpan.FromHours(1)),
        };
    }
}
