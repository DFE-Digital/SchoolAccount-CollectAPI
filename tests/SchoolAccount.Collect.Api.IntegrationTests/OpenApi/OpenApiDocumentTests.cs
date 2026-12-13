using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Shouldly;

namespace SchoolAccount.Collect.Api.IntegrationTests.OpenApi;

public class OpenApiDocumentTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task Each_endpoint_has_its_own_response_schema()
    {
        // Arrange
        var document = await GetDocument();

        // Act
        var actionStatusesSchema = ResponseSchemaReference(
            document,
            "/actions/{actionId}/statuses"
        );
        var statusSchema = ResponseSchemaReference(document, "/status");

        // Assert
        actionStatusesSchema.ShouldBe("#/components/schemas/GetStatusesByActionStatusResponse");
        statusSchema.ShouldBe("#/components/schemas/GetStatusesStatusResponse");
    }

    [Fact]
    public async Task Status_schemas_are_named_per_slice()
    {
        // Arrange
        var document = await GetDocument();
        var schemas = document.GetProperty("components").GetProperty("schemas");

        // Act
        var actionStatuses = schemas
            .GetProperty("GetStatusesByActionStatusResponse")
            .GetProperty("properties");
        var organisationStatus = schemas
            .GetProperty("GetStatusesByActionOrganisationStatus")
            .GetProperty("properties");

        // Assert
        actionStatuses.TryGetProperty("actionId", out _).ShouldBeTrue();
        actionStatuses.TryGetProperty("statuses", out _).ShouldBeTrue();
        organisationStatus.TryGetProperty("organisationId", out _).ShouldBeTrue();
        organisationStatus.TryGetProperty("status", out _).ShouldBeTrue();
        schemas.TryGetProperty("GetStatusesAction", out _).ShouldBeTrue();
        schemas.TryGetProperty("Action", out _).ShouldBeFalse();
        schemas.TryGetProperty("OrganisationStatus", out _).ShouldBeFalse();
    }

    [Fact]
    public async Task Get_action_response_includes_the_guidance_url()
    {
        // Arrange
        var document = await GetDocument();
        var schemas = document.GetProperty("components").GetProperty("schemas");

        // Act
        var getActionResponse = schemas.GetProperty("GetActionResponse").GetProperty("properties");

        // Assert
        getActionResponse.TryGetProperty("guidanceUrl", out _).ShouldBeTrue();
    }

    [Theory]
    [InlineData("GetActionPhase", "key", new[] { "Open", "Due", "Closed" })]
    [InlineData(
        "GetActionResponse",
        "currentState",
        new[] { "Upcoming", "Familiarisation", "Open", "Closed" }
    )]
    public async Task Get_action_enums_are_listed_as_strings(
        string schemaName,
        string propertyName,
        string[] expectedValues
    )
    {
        // Arrange
        var document = await GetDocument();
        var schemas = document.GetProperty("components").GetProperty("schemas");

        // Act
        var property = schemas
            .GetProperty(schemaName)
            .GetProperty("properties")
            .GetProperty(propertyName);
        var enumSchema = Resolve(schemas, property);

        // Assert
        enumSchema
            .GetProperty("enum")
            .EnumerateArray()
            .Select(value => value.GetString())
            .ShouldBe(expectedValues);
    }

    [Fact]
    public async Task Get_action_phase_has_no_state()
    {
        // Arrange
        var document = await GetDocument();
        var schemas = document.GetProperty("components").GetProperty("schemas");

        // Act
        var phase = schemas.GetProperty("GetActionPhase").GetProperty("properties");

        // Assert
        phase.TryGetProperty("state", out _).ShouldBeFalse();
    }

    [Fact]
    public async Task Get_action_phase_date_is_described_as_europe_london_time()
    {
        // Arrange
        var document = await GetDocument();
        var schemas = document.GetProperty("components").GetProperty("schemas");

        // Act
        var description = schemas
            .GetProperty("GetActionPhase")
            .GetProperty("properties")
            .GetProperty("dateFrom")
            .GetProperty("description")
            .GetString();

        // Assert
        description.ShouldNotBeNull();
        description.ShouldContain("Europe/London");
    }

    [Fact]
    public async Task Shared_types_keep_their_own_name()
    {
        // Arrange
        var document = await GetDocument();
        var schemas = document.GetProperty("components").GetProperty("schemas");

        // Act & Assert
        schemas.TryGetProperty("User", out _).ShouldBeTrue();
        schemas.TryGetProperty("ProblemDetails", out _).ShouldBeTrue();
    }

    private static JsonElement Resolve(JsonElement schemas, JsonElement schema)
    {
        if (!schema.TryGetProperty("$ref", out var reference))
        {
            return schema;
        }

        var name = reference.GetString()!.Split('/')[^1];
        return schemas.GetProperty(name);
    }

    private async Task<JsonElement> GetDocument()
    {
        var client = factory.CreateClient();
        var json = await client.GetStringAsync(
            new Uri("/openapi/v1.json", UriKind.Relative),
            TestContext.Current.CancellationToken
        );
        return JsonElement.Parse(json);
    }

    private static string ResponseSchemaReference(JsonElement document, string path)
    {
        return document
            .GetProperty("paths")
            .GetProperty(path)
            .GetProperty("post")
            .GetProperty("responses")
            .GetProperty("200")
            .GetProperty("content")
            .GetProperty("application/json")
            .GetProperty("schema")
            .GetProperty("$ref")
            .GetString()!;
    }
}
