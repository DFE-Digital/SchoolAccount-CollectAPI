using System.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using NSubstitute;
using SchoolAccount.Collect.Api.Endpoints.Status.GetStatusesByCollection;
using SchoolAccount.Collect.Application.Abstractions.Messaging;
using SchoolAccount.Collect.Application.Status.GetStatusesByCollection;
using SchoolAccount.Collect.SharedKernel;
using Shouldly;
using Action = SchoolAccount.Collect.Application.Status.GetStatusesByCollection.Action;

namespace SchoolAccount.Collect.Api.IntegrationTests.Endpoints.Status.GetStatusesByCollection;

public class GetStatusesByCollectionEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private const string _collectionId = "test-collection-id";
    private readonly HttpClient _client;

    private readonly IQueryHandler<GetStatusesByCollectionQuery, StatusResponse> _handler =
        Substitute.For<IQueryHandler<GetStatusesByCollectionQuery, StatusResponse>>();

    public GetStatusesByCollectionEndpointTests(WebApplicationFactory<Program> factory)
    {
        _client = factory
            .WithWebHostBuilder(builder =>
                builder.ConfigureTestServices(collections =>
                    collections.AddScoped<
                        IQueryHandler<GetStatusesByCollectionQuery, StatusResponse>
                    >(_ => _handler)
                )
            )
            .CreateClient();
    }

    [Fact]
    public async Task Valid_trust_input_returns_correct_organisations_and_actions()
    {
        // Arrange
        string id = "test-user-id";
        string email = "test.user@email.com";
        var organisation = new Organisation
        {
            Id = "test-organisation-id",
            Name = "test-organisation-name",
            Category = new Category { Id = "test-category-id", Name = "test-category-name" },
            Ukprn = "test-ukprn",
        };

        var body = new GetStatusesByCollectionRequestBody
        {
            Id = id,
            Email = email,
            Organisations = new List<Organisation> { organisation },
        };

        var stubbedStatusResponse = new StatusResponse
        {
            Details = new List<OrganisationResponse>
            {
                new()
                {
                    Id = organisation.Id,
                    Name = organisation.Name,
                    CategoryId = organisation.Category.Id,
                    Ukprn = organisation.Ukprn,
                    Laestab = string.Empty,
                    Interesting = false,
                },
            },
        };

        _handler
            .Handle(Arg.Any<GetStatusesByCollectionQuery>(), Arg.Any<CancellationToken>())
            .Returns(Result.Success(stubbedStatusResponse));

        // Act
        HttpResponseMessage response = await _client.PostAsJsonAsync(
            $"/status/{_collectionId}",
            body,
            CancellationToken.None
        );

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.OK);

        StatusResponse result = await response.Content.ReadFromJsonAsync<StatusResponse>(
            CancellationToken.None
        );

        result.ShouldNotBeNull();

        OrganisationResponse organisationResult = result.Details[0];
        result.Details.Count.ShouldBe(1);
        organisationResult.Id.ShouldBe(stubbedStatusResponse.Details[0].Id);
        organisationResult.Name.ShouldBe(stubbedStatusResponse.Details[0].Name);
        organisationResult.CategoryId.ShouldBe(stubbedStatusResponse.Details[0].CategoryId);
        organisationResult.Ukprn.ShouldBe(stubbedStatusResponse.Details[0].Ukprn);
        organisationResult.Interesting.ShouldBe(false);
        organisationResult.Laestab.ShouldBeNullOrEmpty();
        organisationResult.Actions?.Count.ShouldBe(0);
    }

    [Fact]
    public async Task Valid_single_school_input_returns_correct_organisation_and_actions()
    {
        string id = "test-user-id";
        string email = "test.user@email.com";
        var organisation = new Organisation
        {
            Id = "test-organisation-id",
            Name = "test-organisation-name",
            Category = new Category { Id = "test-category-id", Name = "test-category-name" },
            Ukprn = "test-ukprn",
            LocalAuthority = new LocalAuthority
            {
                Id = "test-local-authority-id",
                Name = "test-local-authority-name",
                Code = "123",
            },
            EstablishmentNumber = "4567",
        };

        var body = new GetStatusesByCollectionRequestBody
        {
            Id = id,
            Email = email,
            Organisations = new List<Organisation> { organisation },
        };

        var stubbedStatusResponse = new StatusResponse
        {
            Details = new List<OrganisationResponse>
            {
                new()
                {
                    Id = organisation.Id,
                    Name = organisation.Name,
                    CategoryId = organisation.Category.Id,
                    Ukprn = organisation.Ukprn,
                    Laestab = organisation.LocalAuthority.Code + organisation.EstablishmentNumber,
                    Interesting = true,
                    Actions = new List<Action>
                    {
                        new()
                        {
                            Name = "Autumn School Census",
                            Status = new Application.Status.GetStatusesByCollection.Status
                            {
                                Name = "Unavailable",
                            },
                            GuidanceUrl = new Uri("https://example.test/guidance/test.json"),
                        },
                    },
                },
            },
        };

        _handler
            .Handle(Arg.Any<GetStatusesByCollectionQuery>(), Arg.Any<CancellationToken>())
            .Returns(Result.Success(stubbedStatusResponse));

        // Act
        HttpResponseMessage response = await _client.PostAsJsonAsync(
            $"/status/{_collectionId}",
            body,
            CancellationToken.None
        );

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.OK);

        StatusResponse result = await response.Content.ReadFromJsonAsync<StatusResponse>(
            CancellationToken.None
        );

        result.ShouldNotBeNull();

        OrganisationResponse organisationResult = result.Details[0];
        organisationResult.Id.ShouldBe(stubbedStatusResponse.Details[0].Id);
        organisationResult.Name.ShouldBe(stubbedStatusResponse.Details[0].Name);
        organisationResult.CategoryId.ShouldBe(stubbedStatusResponse.Details[0].CategoryId);
        organisationResult.Ukprn.ShouldBe(stubbedStatusResponse.Details[0].Ukprn);
        organisationResult.Laestab.ShouldBe(stubbedStatusResponse.Details[0].Laestab);
        organisationResult.Actions.ShouldNotBeNull();
        organisationResult
            .Actions[0]
            .GuidanceUrl.ShouldBe(new Uri("https://example.test/guidance/test.json"));
    }

    [Fact]
    public async Task Unknown_collection_returns_not_found_problem()
    {
        // Arrange
        var body = new GetStatusesByCollectionRequestBody
        {
            Id = "test-user-id",
            Email = "test.user@email.com",
            Organisations = new List<Organisation>
            {
                new()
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
            },
        };

        _handler
            .Handle(Arg.Any<GetStatusesByCollectionQuery>(), Arg.Any<CancellationToken>())
            .Returns(
                Result.Failure<StatusResponse>(
                    Error.NotFound("Collections.NotFound", "The collection was not found.")
                )
            );

        // Act
        HttpResponseMessage response = await _client.PostAsJsonAsync(
            "/status/unknown-collection-id",
            body,
            CancellationToken.None
        );

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);

        ProblemDetails? problemDetails = await response.Content.ReadFromJsonAsync<ProblemDetails>(
            CancellationToken.None
        );
        problemDetails.ShouldNotBeNull();
        problemDetails.Title.ShouldBe("Collections.NotFound");
    }

    [Fact]
    public async Task Null_organisation_returns_error_messages_for_all_missing_required_parameters()
    {
        // Arrange
        var body = new { Organisations = new[] { new { } } };

        // Act
        HttpResponseMessage response = await _client.PostAsJsonAsync(
            $"/status/{_collectionId}",
            body,
            CancellationToken.None
        );

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);

        ValidationProblemDetails? validationProblemDetails =
            await response.Content.ReadFromJsonAsync<ValidationProblemDetails>(
                CancellationToken.None
            );
        validationProblemDetails.ShouldNotBeNull();
        validationProblemDetails.Title.ShouldBe("One or more validation errors occurred.");

        validationProblemDetails.Errors.Count.ShouldBe(6);
        validationProblemDetails.Errors.ShouldContainKey("Body.Id");
        validationProblemDetails.Errors.ShouldContainKey("Body.Email");
        validationProblemDetails.Errors.ShouldContainKey("Body.Organisations[0].Id");
        validationProblemDetails.Errors.ShouldContainKey("Body.Organisations[0].Name");
        validationProblemDetails.Errors.ShouldContainKey("Body.Organisations[0].Category");
        validationProblemDetails.Errors.ShouldContainKey("Body.Organisations[0].Ukprn");
        validationProblemDetails.Errors["Body.Id"].ShouldContain("The Id field is required.");
        validationProblemDetails.Errors["Body.Email"].ShouldContain("The Email field is required.");
        validationProblemDetails
            .Errors["Body.Organisations[0].Id"]
            .ShouldContain("The Id field is required.");
        validationProblemDetails
            .Errors["Body.Organisations[0].Name"]
            .ShouldContain("The Name field is required.");
        validationProblemDetails
            .Errors["Body.Organisations[0].Category"]
            .ShouldContain("The Category field is required.");
        validationProblemDetails
            .Errors["Body.Organisations[0].Ukprn"]
            .ShouldContain("The Ukprn field is required.");
    }

    [Fact]
    public async Task Empty_trust_input_returns_error_messages_for_all_missing_required_parameters()
    {
        // Arrange
        var body = new { Organisations = new[] { new { Category = new { } } } };

        // Act
        HttpResponseMessage response = await _client.PostAsJsonAsync(
            $"/status/{_collectionId}",
            body,
            CancellationToken.None
        );

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);

        ValidationProblemDetails? validationProblemDetails =
            await response.Content.ReadFromJsonAsync<ValidationProblemDetails>(
                CancellationToken.None
            );
        validationProblemDetails.ShouldNotBeNull();
        validationProblemDetails.Title.ShouldBe("One or more validation errors occurred.");

        validationProblemDetails.Errors.Count.ShouldBe(7);
        validationProblemDetails.Errors.ShouldContainKey("Body.Id");
        validationProblemDetails.Errors.ShouldContainKey("Body.Email");
        validationProblemDetails.Errors.ShouldContainKey("Body.Organisations[0].Id");
        validationProblemDetails.Errors.ShouldContainKey("Body.Organisations[0].Name");
        validationProblemDetails.Errors.ShouldContainKey("Body.Organisations[0].Category.Id");
        validationProblemDetails.Errors.ShouldContainKey("Body.Organisations[0].Category.Name");
        validationProblemDetails.Errors.ShouldContainKey("Body.Organisations[0].Ukprn");
        validationProblemDetails.Errors["Body.Id"].ShouldContain("The Id field is required.");
        validationProblemDetails.Errors["Body.Email"].ShouldContain("The Email field is required.");
        validationProblemDetails
            .Errors["Body.Organisations[0].Id"]
            .ShouldContain("The Id field is required.");
        validationProblemDetails
            .Errors["Body.Organisations[0].Name"]
            .ShouldContain("The Name field is required.");
        validationProblemDetails
            .Errors["Body.Organisations[0].Category.Id"]
            .ShouldContain("The Id field is required.");
        validationProblemDetails
            .Errors["Body.Organisations[0].Category.Name"]
            .ShouldContain("The Name field is required.");
        validationProblemDetails
            .Errors["Body.Organisations[0].Ukprn"]
            .ShouldContain("The Ukprn field is required.");
    }

    [Fact]
    public async Task Empty_single_school_input_returns_error_messages_for_all_missing_required_parameters()
    {
        // Arrange
        var body = new
        {
            Organisations = new[] { new { Category = new { }, LocalAuthority = new { } } },
        };

        // Act
        HttpResponseMessage response = await _client.PostAsJsonAsync(
            $"/status/{_collectionId}",
            body,
            CancellationToken.None
        );

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);

        ValidationProblemDetails? validationProblemDetails =
            await response.Content.ReadFromJsonAsync<ValidationProblemDetails>(
                CancellationToken.None
            );
        validationProblemDetails.ShouldNotBeNull();
        validationProblemDetails.Title.ShouldBe("One or more validation errors occurred.");

        validationProblemDetails.Errors.Count.ShouldBe(10);
        validationProblemDetails.Errors.ShouldContainKey("Body.Id");
        validationProblemDetails.Errors.ShouldContainKey("Body.Email");
        validationProblemDetails.Errors.ShouldContainKey("Body.Organisations[0].Id");
        validationProblemDetails.Errors.ShouldContainKey("Body.Organisations[0].Name");
        validationProblemDetails.Errors.ShouldContainKey("Body.Organisations[0].Category.Id");
        validationProblemDetails.Errors.ShouldContainKey("Body.Organisations[0].Category.Name");
        validationProblemDetails.Errors.ShouldContainKey("Body.Organisations[0].Ukprn");
        validationProblemDetails.Errors.ShouldContainKey("Body.Organisations[0].LocalAuthority.Id");
        validationProblemDetails.Errors.ShouldContainKey(
            "Body.Organisations[0].LocalAuthority.Name"
        );
        validationProblemDetails.Errors.ShouldContainKey(
            "Body.Organisations[0].LocalAuthority.Code"
        );
        validationProblemDetails.Errors["Body.Id"].ShouldContain("The Id field is required.");
        validationProblemDetails.Errors["Body.Email"].ShouldContain("The Email field is required.");
        validationProblemDetails
            .Errors["Body.Organisations[0].Id"]
            .ShouldContain("The Id field is required.");
        validationProblemDetails
            .Errors["Body.Organisations[0].Name"]
            .ShouldContain("The Name field is required.");
        validationProblemDetails
            .Errors["Body.Organisations[0].Category.Id"]
            .ShouldContain("The Id field is required.");
        validationProblemDetails
            .Errors["Body.Organisations[0].Category.Name"]
            .ShouldContain("The Name field is required.");
        validationProblemDetails
            .Errors["Body.Organisations[0].Ukprn"]
            .ShouldContain("The Ukprn field is required.");
        validationProblemDetails
            .Errors["Body.Organisations[0].LocalAuthority.Id"]
            .ShouldContain("The Id field is required.");
        validationProblemDetails
            .Errors["Body.Organisations[0].LocalAuthority.Name"]
            .ShouldContain("The Name field is required.");
        validationProblemDetails
            .Errors["Body.Organisations[0].LocalAuthority.Code"]
            .ShouldContain("The Code field is required.");
    }
}
