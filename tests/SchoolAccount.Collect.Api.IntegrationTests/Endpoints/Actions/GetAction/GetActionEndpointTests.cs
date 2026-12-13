using System.Globalization;
using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using NSubstitute;
using SchoolAccount.Collect.Api.Endpoints.Shared;
using SchoolAccount.Collect.Api.Endpoints.Status.GetStatuses;
using SchoolAccount.Collect.Application.Abstractions.Messaging;
using SchoolAccount.Collect.Application.Actions.GetAction;
using SchoolAccount.Collect.SharedKernel;
using Shouldly;
using static SchoolAccount.Collect.Application.Actions.GetAction.PhaseState;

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
        var stubbedActionResponse = CreateActionResponse(
            Open,
            CreatePhase("Upcoming", Upcoming, "2025-12-01T09:00:00+00:00"),
            CreatePhase("Familiarisation", Familiarisation, "2026-01-05T09:00:00+00:00"),
            CreatePhase("Open", Open, "2026-02-10T17:00:00+00:00"),
            CreatePhase("Closed", Closed, "2026-06-20T23:59:00+01:00")
        );

        HandlerReturns(Result.Success(stubbedActionResponse));

        // Act
        var response = await PostAction(_actionId);

        // Assert
        var result = await ReadActionResponse(response);

        result.ActionName.ShouldBe(stubbedActionResponse.ActionName);
        result.GuidanceUrl.ShouldBe(stubbedActionResponse.GuidanceUrl);
        result.CurrentState.ShouldBe(stubbedActionResponse.CurrentState);

        // DateTimeOffset equality ignores the offset, so compare the ISO 8601 text.
        result.Timeline.Select(Describe).ShouldBe(stubbedActionResponse.Timeline.Select(Describe));
    }

    [Theory]
    [InlineData(Upcoming)]
    [InlineData(Familiarisation)]
    [InlineData(Open)]
    [InlineData(Closed)]
    public async Task Action_endpoint_should_return_current_state_from_handler(
        PhaseState currentState
    )
    {
        // Arrange
        HandlerReturns(Result.Success(CreateActionResponse(currentState)));

        // Act
        var response = await PostAction(_actionId);

        // Assert
        var result = await ReadActionResponse(response);

        result.CurrentState.ShouldBe(currentState);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Action_endpoint_should_return_interested_from_handler(bool interested)
    {
        // Arrange
        var stubbedActionResponse = new GetActionResponse
        {
            ActionName = _actionId,
            Timeline = [],
            CurrentState = PhaseState.Open,
            Interested = interested,
        };
        HandlerReturns(Result.Success(stubbedActionResponse));

        // Act
        var response = await PostAction(_actionId);

        // Assert
        var result = await ReadActionResponse(response);

        result.Interested.ShouldBe(interested);
    }

    [Fact]
    public async Task Action_endpoint_should_pass_action_id_and_user_to_handler()
    {
        // Arrange
        HandlerReturns(Result.Success(CreateActionResponse(Open)));

        // Act
        var response = await PostAction(_actionId);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.OK);

        await _handler
            .Received(1)
            .Handle(
                Arg.Is<GetActionQuery>(query =>
                    query.ActionId == _actionId
                    && query.UserDetails.Id == "test-user-id"
                    && query.UserDetails.OrgDetails.Count == 1
                ),
                Arg.Any<CancellationToken>()
            );
    }

    [Fact]
    public async Task Action_endpoint_should_return_not_found_problem_when_the_action_does_not_exist()
    {
        // Arrange
        HandlerReturns(
            Result.Failure<GetActionResponse>(
                Error.NotFound("Actions.NotFound", $"The action '{_actionId}' was not found.")
            )
        );

        // Act
        var response = await PostAction(_actionId);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        response.Content.Headers.ContentType?.MediaType.ShouldBe("application/problem+json");

        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>(_cancellationToken);

        problem.ShouldNotBeNull();
        problem.Status.ShouldBe(StatusCodes.Status404NotFound);
        problem.Title.ShouldBe("Actions.NotFound");
        problem.Detail.ShouldBe($"The action '{_actionId}' was not found.");
    }

    [Theory]
    [InlineData("%20")]
    [InlineData("%20%20%20")]
    [InlineData("%09")]
    public async Task Action_endpoint_should_return_validation_problem_for_blank_action_id(
        string blankActionId
    )
    {
        // Act
        var response = await PostAction(blankActionId);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        response.Content.Headers.ContentType?.MediaType.ShouldBe("application/problem+json");

        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>(
            _cancellationToken
        );

        problem.ShouldNotBeNull();
        problem.Status.ShouldBe(StatusCodes.Status400BadRequest);
        problem.Title.ShouldBe("One or more validation errors occurred.");

        var error = problem.Errors.ShouldHaveSingleItem();
        error.Key.ShouldBe("ActionId");
        error.Value.ShouldBe(["The ActionId field is required."]);

        await _handler
            .DidNotReceive()
            .Handle(Arg.Any<GetActionQuery>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Action_endpoint_should_return_validation_problem_without_a_user()
    {
        // Act
        var response = await _client.PostAsJsonAsync(
            $"/actions/{_actionId}",
            new { },
            _cancellationToken
        );

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);

        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>(
            _cancellationToken
        );

        problem.ShouldNotBeNull();
        problem.Errors.Keys.ShouldContain("User.Email");

        await _handler
            .DidNotReceive()
            .Handle(Arg.Any<GetActionQuery>(), Arg.Any<CancellationToken>());
    }

    private void HandlerReturns(Result<GetActionResponse> result)
    {
        _handler.Handle(Arg.Any<GetActionQuery>(), Arg.Any<CancellationToken>()).Returns(result);
    }

    private Task<HttpResponseMessage> PostAction(string actionId)
    {
        return _client.PostAsJsonAsync($"/actions/{actionId}", ValidUser(), _cancellationToken);
    }

    private async Task<GetActionResponse> ReadActionResponse(HttpResponseMessage response)
    {
        response.StatusCode.ShouldBe(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<GetActionResponse>(
            _jsonOptions,
            _cancellationToken
        );

        result.ShouldNotBeNull();
        return result;
    }

    private static User ValidUser()
    {
        return new User
        {
            Id = "test-user-id",
            Email = "test.user@email.com",
            Organisations =
            [
                new Organisation
                {
                    Id = "test-organisation-id",
                    Name = "test-organisation-name",
                    Category = new Category
                    {
                        Id = "test-category-id",
                        Name = "test-category-name",
                    },
                    Ukprn = "test-ukprn",
                },
            ],
        };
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

    private static Phase CreatePhase(string key, PhaseState state, string dateFrom)
    {
        return new Phase
        {
            Key = key,
            State = state,
            DateFrom = DateTimeOffset.Parse(dateFrom, CultureInfo.InvariantCulture),
        };
    }

    private static (string Key, PhaseState State, string DateFrom) Describe(Phase phase)
    {
        return (phase.Key, phase.State, phase.DateFrom.ToString("O", CultureInfo.InvariantCulture));
    }
}
