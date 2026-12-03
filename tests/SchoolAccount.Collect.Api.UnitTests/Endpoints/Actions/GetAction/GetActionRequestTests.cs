using System.ComponentModel.DataAnnotations;
using SchoolAccount.Collect.Api.Endpoints.Actions.GetAction;
using SchoolAccount.Collect.Application.Actions.GetAction;
using Shouldly;

namespace SchoolAccount.Collect.Api.UnitTests.Endpoints.Actions.GetAction;

public class GetActionRequestTests
{
    [Fact]
    public void Query_is_created_correctly_with_valid_request()
    {
        // Arrange
        var request = new GetActionRequest { ActionId = "test-action-id" };

        // Act
        GetActionQuery query = request.ToQuery();

        // Assert
        query.ShouldNotBeNull();
        query.Request.ShouldNotBeNull();
        query.Request.ActionId.ShouldBe(request.ActionId);
    }

    [Fact]
    public void Request_is_valid_when_action_id_is_provided()
    {
        // Arrange
        var request = new GetActionRequest { ActionId = "test-action-id" };

        // Act
        bool isValid = TryValidate(request, out List<ValidationResult> results);

        // Assert
        isValid.ShouldBeTrue();
        results.ShouldBeEmpty();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Request_is_invalid_when_action_id_is_missing(string? actionId)
    {
        // Arrange
        var request = new GetActionRequest { ActionId = actionId! };

        // Act
        bool isValid = TryValidate(request, out List<ValidationResult> results);

        // Assert
        isValid.ShouldBeFalse();
        results.ShouldHaveSingleItem().MemberNames.ShouldContain(nameof(GetActionRequest.ActionId));
    }

    private static bool TryValidate(object model, out List<ValidationResult> results)
    {
        results = [];
        var context = new ValidationContext(model);

        return Validator.TryValidateObject(model, context, results, validateAllProperties: true);
    }
}
