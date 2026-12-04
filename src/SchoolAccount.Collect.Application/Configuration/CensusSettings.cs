using System.ComponentModel.DataAnnotations;

namespace SchoolAccount.Collect.Application.Configuration;

public class CensusSettings
{
    public const string SectionName = "Census";

    [Required]
    public string? ConnectionString { get; init; }
    public string CurrentOpenCensus { get; init; }
    public string CurrentOpenCensusDisplayName { get; init; }
}
