using SchoolAccount.Collect.Api.Endpoints.Status.GetStatusesByCollection;
using SchoolAccount.Collect.Application.Status.GetStatusesByCollection;
using Shouldly;

namespace SchoolAccount.Collect.Api.UnitTests.Endpoints.Status.GetStatusesByCollection;

public class GetStatusesByCollectionRequestTests
{
    [Fact]
    public void Query_is_created_correctly_with_valid_trust_school_request()
    {
        // Arrange
        var request = new GetStatusesByCollectionRequest
        {
            Body = new GetStatusesByCollectionRequestBody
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
            },
            CollectionId = "test-collection-id",
        };

        // Act
        GetStatusesByCollectionQuery query = request.ToQuery();

        // Assert
        query.Request.OrgDetails[0].Id.ShouldBe(request.Body.Organisations[0].Id);
        query.Request.OrgDetails[0].Name.ShouldBe(request.Body.Organisations[0].Name);
        query.Request.OrgDetails[0].CategoryId.ShouldBe(request.Body.Organisations[0].Category.Id);
        query.Request.OrgDetails[0].Ukprn.ShouldBe(request.Body.Organisations[0].Ukprn);
        query.Request.OrgDetails[0].LocalAuthorityCode.ShouldBeNull();
        query.Request.OrgDetails[0].EstablishmentNumber.ShouldBeNull();
        query.Request.CollectionId.ShouldBe(request.CollectionId);
    }

    [Fact]
    public void Query_is_created_correctly_with_valid_single_school_request()
    {
        // Arrange
        var request = new GetStatusesByCollectionRequest
        {
            Body = new GetStatusesByCollectionRequestBody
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
            },
            CollectionId = "test-collection-id",
        };

        // Act
        GetStatusesByCollectionQuery query = request.ToQuery();

        // Assert
        query.Request.OrgDetails[0].Id.ShouldBe(request.Body.Organisations[0].Id);
        query.Request.OrgDetails[0].Name.ShouldBe(request.Body.Organisations[0].Name);
        query.Request.OrgDetails[0].CategoryId.ShouldBe(request.Body.Organisations[0].Category.Id);
        query.Request.OrgDetails[0].Ukprn.ShouldBe(request.Body.Organisations[0].Ukprn);
        query
            .Request.OrgDetails[0]
            .LocalAuthorityCode.ShouldBe(request.Body.Organisations[0].LocalAuthority?.Code);
        query
            .Request.OrgDetails[0]
            .EstablishmentNumber.ShouldBe(request.Body.Organisations[0].EstablishmentNumber);
        query.Request.CollectionId.ShouldBe(request.CollectionId);
    }
}
