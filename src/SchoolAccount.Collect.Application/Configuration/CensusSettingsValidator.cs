using Microsoft.Extensions.Options;

namespace SchoolAccount.Collect.Application.Configuration;

public class CensusSettingsValidator : IValidateOptions<CensusSettings>
{
    public ValidateOptionsResult Validate(string? name, CensusSettings options)
    {
        if (string.IsNullOrWhiteSpace(options.ConnectionString))
        {
            return ValidateOptionsResult.Fail("The connection string must be provided.");
        }

        return ValidateOptionsResult.Success;
    }
}
