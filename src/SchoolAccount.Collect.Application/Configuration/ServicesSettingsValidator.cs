using Microsoft.Extensions.Options;

namespace SchoolAccount.Collect.Application.Configuration;

public class ServicesSettingsValidator : IValidateOptions<ServicesSettings>
{
    public ValidateOptionsResult Validate(string? name, ServicesSettings options)
    {
        if (
            options.Services.Any(service =>
                service.UseDatabase && string.IsNullOrWhiteSpace(service.ConnectionString)
            )
        )
        {
            return ValidateOptionsResult.Fail(
                "The connection string must be provided when using the database."
            );
        }

        return ValidateOptionsResult.Success;
    }
}
