using System.ComponentModel.DataAnnotations;
using SchoolAccount.Collect.Api.Endpoints.Actions.GetAction;
using SchoolAccount.Collect.Api.Endpoints.Shared;
using SchoolAccount.Collect.Api.Endpoints.Status.GetStatuses;
using SchoolAccount.Collect.Application.Actions.GetAction;
using Shouldly;

namespace SchoolAccount.Collect.Api.UnitTests.Endpoints.Actions.GetAction;

public class GetActionRequestTests
{
    [Fact]
    public void Query_is_created_correctly_with_valid_request()
    {
        // Arrange
        var request = new GetActionRequest { ActionId = "test-action-id", User = ValidUser() };

        // Act
        var query = request.ToQuery();

        // Assert
        query.ActionId.ShouldBe(request.ActionId);
        query.UserDetails.Id.ShouldBe(request.User.Id);
        query.UserDetails.Email.ShouldBe(request.User.Email);
        query.UserDetails.OrgDetails.ShouldHaveSingleItem().Id.ShouldBe("test-organisation-id");
    }

    [Fact]
    public void Request_is_valid_when_action_id_is_provided()
    {
        // Arrange
        var request = new GetActionRequest { ActionId = "test-action-id", User = ValidUser() };

        // Act
        var isValid = TryValidate(request, out var results);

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
        var request = new GetActionRequest { ActionId = actionId!, User = ValidUser() };

        // Act
        var isValid = TryValidate(request, out var results);

        // Assert
        isValid.ShouldBeFalse();
        results.ShouldHaveSingleItem().MemberNames.ShouldContain(nameof(GetActionRequest.ActionId));
    }

    private static User ValidUser()
    {
        return new User
        {
            Id = "test-user-id",
            Email = "test.user@email.com",
            Organisations =
            [
                new Organisation
                {
                    Id = "test-organisation-id",
                    Name = "test-organisation-name",
                    Category = new Category
                    {
                        Id = "test-category-id",
                        Name = "test-category-name",
                    },
                    Ukprn = "test-ukprn",
                },
            ],
        };
    }

    private static bool TryValidate(object model, out List<ValidationResult> results)
    {
        results = [];
        var context = new ValidationContext(model);

        return Validator.TryValidateObject(model, context, results, true);
    }
}
