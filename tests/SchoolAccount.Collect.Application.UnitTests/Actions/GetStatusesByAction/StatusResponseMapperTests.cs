using SchoolAccount.Collect.Application.Abstractions.Data;
using SchoolAccount.Collect.Application.Actions.GetStatusesByAction;
using SchoolAccount.Collect.Application.Shared;
using Shouldly;
using Action = SchoolAccount.Collect.Application.Actions.GetStatusesByAction.Action;

namespace SchoolAccount.Collect.Application.UnitTests.Actions.GetStatusesByAction;

public class StatusResponseMapperTests
{
    private static readonly Uri _guidanceUrl = new(
        "https://example.test/guidance/test-action.json"
    );

    private static readonly DateTime _updatedAt = new(2026, 10, 1, 9, 0, 0, DateTimeKind.Utc);

    private static readonly OrgDetails _school = new()
    {
        Id = "2E774B32-E4DB-445B-B915-736C777FF5A4",
        Name = "Test Organisation",
        CategoryId = "001",
        Ukprn = "111223333",
        LocalAuthorityCode = "123",
        EstablishmentNumber = "4567",
    };

    private static readonly StatusRow _approvedRow = new()
    {
        LAEStab = "1234567",
        ReturnStatusCode = 7,
        Errors = 1,
        Queries = 2,
        UpdatedAt = _updatedAt,
    };

    [Fact]
    public void Maps_the_organisation_details_for_a_school()
    {
        // Act
        StatusResponse response = StatusResponseMapper.Map(
            [_school],
            CensusReturnWith(_approvedRow),
            _guidanceUrl
        );

        // Assert
        OrganisationStatus organisation = response.Details.Single();
        organisation.Id.ShouldBe(_school.Id);
        organisation.Name.ShouldBe(_school.Name);
        organisation.CategoryId.ShouldBe(_school.CategoryId);
        organisation.Ukprn.ShouldBe(_school.Ukprn);
        organisation.Laestab.ShouldBe("1234567");
        organisation.Interesting.ShouldBeTrue();
    }

    [Fact]
    public void Gives_a_school_one_action_for_the_census_return()
    {
        // Act
        Action action = MapSchoolAction(CensusReturnWith(_approvedRow));

        // Assert
        action.Id.ShouldBe("test-action-id");
        action.Name.ShouldBe("Test Collection");
    }

    [Fact]
    public void Takes_the_action_status_from_the_schools_status_row()
    {
        // Act
        Action action = MapSchoolAction(CensusReturnWith(_approvedRow));

        // Assert
        action.Status.Name.ShouldBe("Approved");
        action.Errors.ShouldBe(1);
        action.Queries.ShouldBe(2);
        action.UpdatedAt.ShouldBe(_updatedAt);
    }

    [Fact]
    public void Adds_the_guidance_url_to_the_action()
    {
        // Act
        Action action = MapSchoolAction(CensusReturnWith(_approvedRow));

        // Assert
        action.GuidanceUrl.ShouldBe(_guidanceUrl);
    }

    [Fact]
    public void Action_is_unavailable_for_a_school_with_no_status_row()
    {
        // Act
        Action action = MapSchoolAction(CensusReturnWith());

        // Assert
        action.Status.Name.ShouldBe("Unavailable");
        action.Errors.ShouldBeNull();
        action.Queries.ShouldBeNull();
        action.UpdatedAt.ShouldBeNull();
    }

    [Fact]
    public void Actions_is_empty_and_interesting_is_false_for_trust_org_with_no_laestab()
    {
        // Arrange
        var censusReturn = new CensusReturn
        {
            CollectionId = "test-action-id",
            CollectionName = "Test Collection",
            StatusRows = [],
        };
        // Act
        OrgDetails testTrustDetails = new()
        {
            Id = "2E774B32-E4DB-445B-B915-736C777FF5A4",
            Name = "Test Trust",
            CategoryId = "010",
            Ukprn = "222334444",
            LocalAuthorityCode = "",
            EstablishmentNumber = "",
        };
        StatusResponse response = StatusResponseMapper.Map(
            [testTrustDetails],
            censusReturn,
            _guidanceUrl
        );

        // Assert
        response.Details.Count.ShouldBe(1);
        OrganisationStatus responseDetail = response.Details[0];
        responseDetail.Laestab.ShouldBe(string.Empty);
        responseDetail.Id.ShouldBe(testTrustDetails.Id);
        responseDetail.Name.ShouldBe(testTrustDetails.Name);
        responseDetail.CategoryId.ShouldBe(testTrustDetails.CategoryId);
        responseDetail.Ukprn.ShouldBe(testTrustDetails.Ukprn);
        responseDetail.Interesting.ShouldBeFalse();
        responseDetail.Actions.Count.ShouldBe(0);
    }

    [Fact]
    public void Gracefully_handles_null_establishment_number_and_laestab()
    {
        // Arrange
        var censusReturn = new CensusReturn
        {
            CollectionId = "test-action-id",
            CollectionName = "Test Collection",
            StatusRows = [],
        };
        // Act
        OrgDetails testTrustDetails = new()
        {
            Id = "2E774B32-E4DB-445B-B915-736C777FF5A4",
            Name = "Test Trust",
            CategoryId = "010",
            Ukprn = "222334444",
            LocalAuthorityCode = null,
            EstablishmentNumber = null,
        };

        StatusResponse response = StatusResponseMapper.Map(
            [testTrustDetails],
            censusReturn,
            _guidanceUrl
        );

        // Assert
        response.Details.Count.ShouldBe(1);
        OrganisationStatus responseDetail = response.Details[0];
        responseDetail.Laestab.ShouldBe(string.Empty);
    }

    [Fact]
    public void Matches_each_organisation_to_its_own_status_row_in_request_order()
    {
        // Arrange
        var censusReturn = new CensusReturn
        {
            CollectionId = "test-action-id",
            CollectionName = "Test Collection",
            StatusRows =
            [
                new StatusRow { LAEStab = "2222222", ReturnStatusCode = 5 },
                new StatusRow { LAEStab = "1111111", ReturnStatusCode = 7 },
            ],
        };

        OrgDetails firstSchool = CreateSchool("first-school", "111", "1111");
        OrgDetails trust = new()
        {
            Id = "trust",
            Name = "Test Trust",
            CategoryId = "010",
            Ukprn = "222334444",
        };
        OrgDetails secondSchool = CreateSchool("second-school", "222", "2222");

        // Act
        StatusResponse response = StatusResponseMapper.Map(
            [firstSchool, trust, secondSchool],
            censusReturn,
            _guidanceUrl
        );

        // Assert
        response.Details.Select(d => d.Id).ShouldBe(["first-school", "trust", "second-school"]);
        response.Details[0].Actions.Single().Status.Name.ShouldBe("Approved");
        response.Details[1].Actions.ShouldBeEmpty();
        response.Details[2].Actions.Single().Status.Name.ShouldBe("Rejected");
    }

    [Theory]
    [InlineData("123", null)]
    [InlineData("123", "")]
    [InlineData(null, "4567")]
    [InlineData("", "4567")]
    public void Organisation_with_a_partial_laestab_is_not_interesting(
        string? localAuthorityCode,
        string? establishmentNumber
    )
    {
        // Arrange
        var censusReturn = new CensusReturn
        {
            CollectionId = "test-action-id",
            CollectionName = "Test Collection",
            StatusRows = [new StatusRow { LAEStab = "1234567", ReturnStatusCode = 7 }],
        };

        OrgDetails organisation = new()
        {
            Id = "test-organisation-id",
            Name = "Test Organisation",
            CategoryId = "001",
            Ukprn = "111223333",
            LocalAuthorityCode = localAuthorityCode,
            EstablishmentNumber = establishmentNumber,
        };

        // Act
        StatusResponse response = StatusResponseMapper.Map(
            [organisation],
            censusReturn,
            _guidanceUrl
        );

        // Assert
        OrganisationStatus responseDetail = response.Details.Single();
        responseDetail.Laestab.ShouldBe(string.Empty);
        responseDetail.Interesting.ShouldBeFalse();
        responseDetail.Actions.ShouldBeEmpty();
    }

    private static OrgDetails CreateSchool(
        string id,
        string localAuthorityCode,
        string establishmentNumber
    )
    {
        return new OrgDetails
        {
            Id = id,
            Name = $"{id} name",
            CategoryId = "001",
            Ukprn = $"{id}-ukprn",
            LocalAuthorityCode = localAuthorityCode,
            EstablishmentNumber = establishmentNumber,
        };
    }

    private static CensusReturn CensusReturnWith(params StatusRow[] statusRows)
    {
        return new CensusReturn
        {
            CollectionId = "test-action-id",
            CollectionName = "Test Collection",
            StatusRows = [.. statusRows],
        };
    }

    private static Action MapSchoolAction(CensusReturn censusReturn)
    {
        return StatusResponseMapper
            .Map([_school], censusReturn, _guidanceUrl)
            .Details.Single()
            .Actions.Single();
    }
}
