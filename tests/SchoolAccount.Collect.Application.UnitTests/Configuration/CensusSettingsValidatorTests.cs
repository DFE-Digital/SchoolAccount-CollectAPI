using Microsoft.Extensions.Options;
using SchoolAccount.Collect.Application.Configuration;
using Shouldly;

namespace SchoolAccount.Collect.Application.UnitTests.Configuration;

public class CensusSettingsValidatorTests
{
    private readonly CensusSettingsValidator _sut = new();

    [Fact]
    public void Validate_returns_validation_fail_with_empty_connection_string()
    {
        // Act
        ValidateOptionsResult result = _sut.Validate("name", CreateSettings(string.Empty));

        // Assert
        result.Failed.ShouldBeTrue();
        result.FailureMessage.ShouldBe("The connection string must be provided.");
    }

    [Fact]
    public void Validate_returns_validation_success_when_connection_string_is_provided()
    {
        // Act
        ValidateOptionsResult result = _sut.Validate(
            "name",
            CreateSettings("test-connection-string")
        );

        // Assert
        result.Succeeded.ShouldBeTrue();
    }

    private static CensusSettings CreateSettings(string connectionString)
    {
        return new CensusSettings { ConnectionString = connectionString };
    }
}
