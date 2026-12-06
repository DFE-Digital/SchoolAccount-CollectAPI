using SchoolAccount.Collect.Api.Endpoints.Actions.GetStatusesByAction;
using SchoolAccount.Collect.Application.Actions.GetStatusesByAction;
using Shouldly;

namespace SchoolAccount.Collect.Api.UnitTests.Endpoints.Actions.GetStatusesByAction;

public class GetStatusesByActionRequestTests
{
    [Fact]
    public void Query_is_created_correctly_with_valid_trust_school_request()
    {
        // Arrange
        var request = new GetStatusesByActionRequest
        {
            Id = "test-id",
            Email = "test.user@email.com",
            Organisations = new List<Organisation>
            {
                new()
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
            },
        };

        // Act
        GetStatusesByActionQuery query = request.ToQuery("test-action-id");

        // Assert
        query.OrgDetails[0].Id.ShouldBe(request.Organisations[0].Id);
        query.OrgDetails[0].Name.ShouldBe(request.Organisations[0].Name);
        query.OrgDetails[0].CategoryId.ShouldBe(request.Organisations[0].Category.Id);
        query.OrgDetails[0].Ukprn.ShouldBe(request.Organisations[0].Ukprn);
        query.OrgDetails[0].LocalAuthorityCode.ShouldBeNull();
        query.OrgDetails[0].EstablishmentNumber.ShouldBeNull();
        query.ActionId.ShouldBe("test-action-id");
    }

    [Fact]
    public void Query_is_created_correctly_with_valid_single_school_request()
    {
        // Arrange
        var request = new GetStatusesByActionRequest
        {
            Id = "test-id",
            Email = "test.user@email.com",
            Organisations = new List<Organisation>
            {
                new()
                {
                    Id = "test-organisation-id",
                    Name = "test-organisation-name",
                    Category = new Category
                    {
                        Id = "test-category-id",
                        Name = "test-category-name",
                    },
                    Ukprn = "test-ukprn",
                    LocalAuthority = new LocalAuthority
                    {
                        Id = "test-la-id",
                        Name = "test-la-name",
                        Code = "123",
                    },
                    EstablishmentNumber = "4567",
                },
            },
        };

        // Act
        GetStatusesByActionQuery query = request.ToQuery("test-action-id");

        // Assert
        query.OrgDetails[0].Id.ShouldBe(request.Organisations[0].Id);
        query.OrgDetails[0].Name.ShouldBe(request.Organisations[0].Name);
        query.OrgDetails[0].CategoryId.ShouldBe(request.Organisations[0].Category.Id);
        query.OrgDetails[0].Ukprn.ShouldBe(request.Organisations[0].Ukprn);
        query
            .OrgDetails[0]
            .LocalAuthorityCode.ShouldBe(request.Organisations[0].LocalAuthority?.Code);
        query
            .OrgDetails[0]
            .EstablishmentNumber.ShouldBe(request.Organisations[0].EstablishmentNumber);
        query.ActionId.ShouldBe("test-action-id");
    }
}
