using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using NSubstitute;
using SchoolAccount.Collect.Application.Abstractions.Messaging;
using SchoolAccount.Collect.Application.Actions.GetAction;
using SchoolAccount.Collect.SharedKernel;
using Shouldly;

namespace SchoolAccount.Collect.Api.IntegrationTests.Endpoints.Actions.GetAction;

public class GetActionEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private const string _actionId = "test-action-id";

    private static readonly JsonSerializerOptions _jsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() },
    };

    private readonly CancellationToken _cancellationToken = TestContext.Current.CancellationToken;
    private readonly HttpClient _client;

    private readonly IQueryHandler<GetActionQuery, GetActionResponse> _handler = Substitute.For<
        IQueryHandler<GetActionQuery, GetActionResponse>
    >();

    public GetActionEndpointTests(WebApplicationFactory<Program> factory)
    {
        _client = factory
            .WithWebHostBuilder(builder =>
                builder.ConfigureTestServices(services =>
                    services.AddScoped<IQueryHandler<GetActionQuery, GetActionResponse>>(_ =>
                        _handler
                    )
                )
            )
            .CreateClient();
    }

    [Fact]
    public async Task Action_endpoint_should_return_action_response_for_valid_action_id()
    {
        // Arrange
        GetActionResponse stubbedActionResponse = CreateActionResponse(
            PhaseState.Open,
            new Phase
            {
                Key = "Upcoming",
                State = PhaseState.Upcoming,
                DateFrom = new DateTimeOffset(2025, 12, 1, 9, 0, 0, TimeSpan.Zero),
            },
            new Phase
            {
                Key = "Familiarisation",
                State = PhaseState.Familiarisation,
                DateFrom = new DateTimeOffset(2026, 1, 5, 9, 0, 0, TimeSpan.Zero),
            },
            new Phase
            {
                Key = "Open",
                State = PhaseState.Open,
                DateFrom = new DateTimeOffset(2026, 2, 10, 17, 0, 0, TimeSpan.Zero),
            },
            new Phase
            {
                Key = "Closed",
                State = PhaseState.Close,
                DateFrom = new DateTimeOffset(2026, 3, 20, 23, 59, 0, TimeSpan.Zero),
            }
        );

        _handler
            .Handle(Arg.Any<GetActionQuery>(), Arg.Any<CancellationToken>())
            .Returns(Result.Success(stubbedActionResponse));

        // Act
        HttpResponseMessage response = await _client.PostAsync(
            $"/actions/{_actionId}",
            content: null,
            _cancellationToken
        );

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.OK);

        GetActionResponse? result = await response.Content.ReadFromJsonAsync<GetActionResponse>(
            _jsonOptions,
            _cancellationToken
        );

        result.ShouldNotBeNull();
        result.ActionName.ShouldBe(stubbedActionResponse.ActionName);
        result.GuidanceUrl.ShouldBe(stubbedActionResponse.GuidanceUrl);
        result.CurrentState.ShouldBe(stubbedActionResponse.CurrentState);

        // Phase is a record, so the timeline can be compared element-by-element by value.
        result.Timeline.ShouldBe(stubbedActionResponse.Timeline);
    }

    [Theory]
    [InlineData(PhaseState.Upcoming)]
    [InlineData(PhaseState.Familiarisation)]
    [InlineData(PhaseState.Open)]
    [InlineData(PhaseState.Close)]
    public async Task Action_endpoint_should_return_current_state_from_handler(
        PhaseState currentState
    )
    {
        // Arrange
        _handler
            .Handle(Arg.Any<GetActionQuery>(), Arg.Any<CancellationToken>())
            .Returns(Result.Success(CreateActionResponse(currentState)));

        // Act
        HttpResponseMessage response = await _client.PostAsync(
            $"/actions/{_actionId}",
            content: null,
            _cancellationToken
        );

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.OK);

        GetActionResponse? result = await response.Content.ReadFromJsonAsync<GetActionResponse>(
            _jsonOptions,
            _cancellationToken
        );

        result.ShouldNotBeNull();
        result.CurrentState.ShouldBe(currentState);
    }

    [Fact]
    public async Task Action_endpoint_should_pass_action_id_from_route_to_handler()
    {
        // Arrange
        _handler
            .Handle(Arg.Any<GetActionQuery>(), Arg.Any<CancellationToken>())
            .Returns(Result.Success(CreateActionResponse(PhaseState.Open)));

        // Act
        HttpResponseMessage response = await _client.PostAsync(
            $"/actions/{_actionId}",
            content: null,
            _cancellationToken
        );

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.OK);

        await _handler
            .Received(1)
            .Handle(
                Arg.Is<GetActionQuery>(query => query.ActionId == _actionId),
                Arg.Any<CancellationToken>()
            );
    }

    [Fact]
    public async Task Action_endpoint_should_return_not_found_when_handler_cannot_find_action()
    {
        // Arrange
        _handler
            .Handle(Arg.Any<GetActionQuery>(), Arg.Any<CancellationToken>())
            .Returns(
                Result.Failure<GetActionResponse>(
                    Error.NotFound(
                        "GetAction",
                        $"No collection dates were found for action: {_actionId}"
                    )
                )
            );

        // Act
        HttpResponseMessage response = await _client.PostAsync(
            $"/actions/{_actionId}",
            content: null,
            _cancellationToken
        );

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Action_endpoint_should_return_error_message_for_blank_action_id()
    {
        // Act
        HttpResponseMessage response = await _client.PostAsync(
            "/actions/%20",
            content: null,
            _cancellationToken
        );

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);

        ValidationProblemDetails? validationProblemDetails =
            await response.Content.ReadFromJsonAsync<ValidationProblemDetails>(_cancellationToken);
        validationProblemDetails.ShouldNotBeNull();
        validationProblemDetails.Title.ShouldBe("One or more validation errors occurred.");

        validationProblemDetails.Errors.Count.ShouldBe(1);
        validationProblemDetails.Errors.ShouldContainKey("ActionId");
        validationProblemDetails
            .Errors["ActionId"]
            .ShouldContain("The ActionId field is required.");

        await _handler
            .DidNotReceive()
            .Handle(Arg.Any<GetActionQuery>(), Arg.Any<CancellationToken>());
    }

    private static GetActionResponse CreateActionResponse(
        PhaseState currentState,
        params List<Phase> phases
    )
    {
        return new GetActionResponse
        {
            ActionName = _actionId,
            Timeline = phases,
            GuidanceUrl = new Uri("https://example.test/guidance/test-action-id.json"),
            CurrentState = currentState,
        };
    }
}
