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
        JsonElement document = await GetDocument();

        // Act
        string actionStatusesSchema = ResponseSchemaReference(
            document,
            "/actions/{actionId}/statuses"
        );
        string statusSchema = ResponseSchemaReference(document, "/status");

        // Assert
        actionStatusesSchema.ShouldBe("#/components/schemas/GetStatusesByActionStatusResponse");
        statusSchema.ShouldBe("#/components/schemas/GetStatusesStatusResponse");
    }

    [Fact]
    public async Task Status_schemas_are_named_per_slice()
    {
        // Arrange
        JsonElement document = await GetDocument();
        JsonElement schemas = document.GetProperty("components").GetProperty("schemas");

        // Act
        JsonElement actionStatuses = schemas
            .GetProperty("GetStatusesByActionStatusResponse")
            .GetProperty("properties");
        JsonElement organisationStatus = schemas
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
        JsonElement document = await GetDocument();
        JsonElement schemas = document.GetProperty("components").GetProperty("schemas");

        // Act
        JsonElement getActionResponse = schemas
            .GetProperty("GetActionResponse")
            .GetProperty("properties");

        // Assert
        getActionResponse.TryGetProperty("guidanceUrl", out _).ShouldBeTrue();
    }

    [Fact]
    public async Task Get_action_response_includes_the_guidance_url()
    {
        // Arrange
        JsonElement document = await GetDocument();
        JsonElement schemas = document.GetProperty("components").GetProperty("schemas");

        // Act
        JsonElement getActionResponse = schemas
            .GetProperty("GetActionResponse")
            .GetProperty("properties");

        // Assert
        getActionResponse.TryGetProperty("guidanceUrl", out _).ShouldBeTrue();
    }

    [Fact]
    public async Task Shared_types_keep_their_own_name()
    {
        // Arrange
        JsonElement document = await GetDocument();
        JsonElement schemas = document.GetProperty("components").GetProperty("schemas");

        // Act & Assert
        schemas.TryGetProperty("User", out _).ShouldBeTrue();
        schemas.TryGetProperty("ProblemDetails", out _).ShouldBeTrue();
    }

    private async Task<JsonElement> GetDocument()
    {
        HttpClient client = factory.CreateClient();
        string json = await client.GetStringAsync(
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
