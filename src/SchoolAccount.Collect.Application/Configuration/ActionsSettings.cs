using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Options;

namespace SchoolAccount.Collect.Application.Configuration;

public class ActionsSettings
{
    public const string SectionName = "Actions";

    [MinLength(1)]
    [ValidateEnumeratedItems]
    public IReadOnlyList<ActionDefinition> Definitions { get; init; } = [];
}

public class ActionDefinition
{
    [Required]
    public string Id { get; init; }

    [Required]
    public string DisplayName { get; init; }

    public string GuidanceUrl { get; init; }
}
