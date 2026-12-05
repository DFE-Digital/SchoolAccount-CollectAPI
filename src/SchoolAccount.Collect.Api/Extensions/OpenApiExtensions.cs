using System.Text.Json.Serialization.Metadata;
using Microsoft.AspNetCore.OpenApi;

namespace SchoolAccount.Collect.Api.Extensions;

public static class OpenApiExtensions
{
    private const string _rootNamespace = "SchoolAccount.Collect.";
    private const string _sharedNamespaceSegment = "Shared";

    /// <summary>
    /// Registers OpenAPI with each schema named after the slice that owns its type, so slices can
    /// reuse short type names (such as <c>Action</c> or <c>Organisation</c>) without their
    /// schemas colliding.
    /// </summary>
    public static IServiceCollection AddConfiguredOpenApi(this IServiceCollection services)
    {
        return services.AddOpenApi(options =>
            options.CreateSchemaReferenceId = CreateSliceSchemaReferenceId
        );
    }

    /// <summary>
    /// Prefixes the default schema name with the last segment of the type's namespace (its slice),
    /// unless the name already starts with it or the type lives in a <c>Shared</c> namespace.
    /// Types outside this solution keep their default names.
    /// </summary>
    public static string? CreateSliceSchemaReferenceId(JsonTypeInfo typeInfo)
    {
        string? defaultId = OpenApiOptions.CreateDefaultSchemaReferenceId(typeInfo);
        string? typeNamespace = typeInfo.Type.Namespace;

        if (
            defaultId is null
            || typeNamespace is null
            || !typeNamespace.StartsWith(_rootNamespace, StringComparison.Ordinal)
        )
        {
            return defaultId;
        }

        string slice = typeNamespace[(typeNamespace.LastIndexOf('.') + 1)..];

        if (
            slice == _sharedNamespaceSegment
            || defaultId.StartsWith(slice, StringComparison.Ordinal)
        )
        {
            return defaultId;
        }

        return slice + defaultId;
    }
}
