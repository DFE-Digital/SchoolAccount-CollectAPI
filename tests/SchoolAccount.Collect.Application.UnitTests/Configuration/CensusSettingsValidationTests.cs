using Microsoft.Extensions.Options;
using SchoolAccount.Collect.Application.Configuration;
using Shouldly;

namespace SchoolAccount.Collect.Application.UnitTests.Configuration;

public class CensusSettingsValidationTests
{
    private readonly DataAnnotationValidateOptions<CensusSettings> _sut = new(Options.DefaultName);

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Validate_fails_when_connection_string_is_missing(string? connectionString)
    {
        // Act
        ValidateOptionsResult result = _sut.Validate(
            Options.DefaultName,
            CreateSettings(connectionString)
        );

        // Assert
        result.Failed.ShouldBeTrue();
        result.FailureMessage.ShouldContain("ConnectionString");
    }

    [Fact]
    public void Validate_succeeds_when_connection_string_is_provided()
    {
        // Act
        ValidateOptionsResult result = _sut.Validate(
            Options.DefaultName,
            CreateSettings("test-connection-string")
        );

        // Assert
        result.Succeeded.ShouldBeTrue();
    }

    private static CensusSettings CreateSettings(string? connectionString)
    {
        return new CensusSettings { ConnectionString = connectionString };
    }
}
