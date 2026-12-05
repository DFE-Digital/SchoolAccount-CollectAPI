using Microsoft.Extensions.Options;
using SchoolAccount.Collect.Application.Configuration;
using Shouldly;

namespace SchoolAccount.Collect.Application.UnitTests.Configuration;

public class ActionsSettingsValidationTests
{
    private readonly DataAnnotationValidateOptions<ActionsSettings> _sut = new(Options.DefaultName);

    [Fact]
    public void Validate_succeeds_for_a_complete_action()
    {
        // Act
        ValidateOptionsResult result = Validate(CreateAction("test-action-id", "Test Action"));

        // Assert
        result.Succeeded.ShouldBeTrue();
    }

    [Fact]
    public void Validate_succeeds_without_a_guidance_url()
    {
        // Arrange
        var action = new ActionDefinition { Id = "test-action-id", DisplayName = "Test Action" };

        // Act
        ValidateOptionsResult result = Validate(action);

        // Assert
        result.Succeeded.ShouldBeTrue();
    }

    [Fact]
    public void Validate_fails_when_there_are_no_actions()
    {
        // Act
        ValidateOptionsResult result = Validate();

        // Assert
        result.Failed.ShouldBeTrue();
        result.FailureMessage.ShouldContain("Definitions");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Validate_fails_when_an_action_has_no_id(string? id)
    {
        // Act
        ValidateOptionsResult result = Validate(CreateAction(id, "Test Action"));

        // Assert
        result.Failed.ShouldBeTrue();
        result.FailureMessage.ShouldContain("Id");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Validate_fails_when_an_action_has_no_display_name(string? displayName)
    {
        // Act
        ValidateOptionsResult result = Validate(CreateAction("test-action-id", displayName));

        // Assert
        result.Failed.ShouldBeTrue();
        result.FailureMessage.ShouldContain("DisplayName");
    }

    private ValidateOptionsResult Validate(params ActionDefinition[] actions)
    {
        return _sut.Validate(Options.DefaultName, new ActionsSettings { Definitions = actions });
    }

    private static ActionDefinition CreateAction(string? id, string? displayName)
    {
        return new ActionDefinition
        {
            Id = id!,
            DisplayName = displayName!,
            GuidanceUrl = "https://example.test/guidance.json",
        };
    }
}
