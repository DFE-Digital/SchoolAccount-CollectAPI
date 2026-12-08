using SchoolAccount.Collect.Application.Abstractions.Data;
using SchoolAccount.Collect.Application.Actions.GetStatusesByAction;
using SchoolAccount.Collect.Application.Shared;
using Shouldly;

namespace SchoolAccount.Collect.Application.UnitTests.Actions.GetStatusesByAction;

public class StatusResponseMapperTests
{
    private const string _actionId = "test-action-id";

    private static readonly DateTime _updatedAt = new(2026, 10, 1, 9, 0, 0, DateTimeKind.Utc);

    private static readonly OrgDetails _school = CreateSchool("test-school", "123", "4567");

    private static readonly StatusRow _approvedRow = new()
    {
        LAEStab = "1234567",
        ReturnStatusCode = 7,
        Errors = 1,
        Queries = 2,
        UpdatedAt = _updatedAt,
    };

    [Fact]
    public void Returns_the_action_id_once_for_the_response()
    {
        // Act
        StatusResponse response = StatusResponseMapper.Map(
            [_school],
            CensusReturnWith(_approvedRow)
        );

        // Assert
        response.ActionId.ShouldBe(_actionId);
    }

    [Fact]
    public void Takes_a_schools_status_from_its_status_row()
    {
        // Act
        OrganisationStatus status = MapSchoolStatus(CensusReturnWith(_approvedRow));

        // Assert
        status.OrganisationId.ShouldBe(_school.Id);
        status.Status.ShouldBe("Approved");
        status.Errors.ShouldBe(1);
        status.Queries.ShouldBe(2);
        status.UpdatedAt.ShouldBe(_updatedAt);
    }

    [Fact]
    public void Status_is_unavailable_for_a_school_with_no_status_row()
    {
        // Act
        OrganisationStatus status = MapSchoolStatus(CensusReturnWith());

        // Assert
        status.OrganisationId.ShouldBe(_school.Id);
        status.Status.ShouldBe(StatusDescriptions.Unavailable);
        status.Errors.ShouldBeNull();
        status.Queries.ShouldBeNull();
        status.UpdatedAt.ShouldBeNull();
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData("", "")]
    [InlineData("123", null)]
    [InlineData("123", "")]
    [InlineData(null, "4567")]
    [InlineData("", "4567")]
    public void Status_is_not_applicable_for_an_organisation_without_a_full_laestab(
        string? localAuthorityCode,
        string? establishmentNumber
    )
    {
        // Arrange
        OrgDetails organisation = new()
        {
            Id = "test-organisation-id",
            Name = "Test Organisation",
            CategoryId = "010",
            Ukprn = "222334444",
            LocalAuthorityCode = localAuthorityCode,
            EstablishmentNumber = establishmentNumber,
        };

        // Act
        StatusResponse response = StatusResponseMapper.Map(
            [organisation],
            CensusReturnWith(new StatusRow { LAEStab = "1234567", ReturnStatusCode = 7 })
        );

        // Assert
        OrganisationStatus status = response.Statuses.Single();
        status.OrganisationId.ShouldBe("test-organisation-id");
        status.Status.ShouldBe(StatusDescriptions.NotApplicable);
        status.Errors.ShouldBeNull();
        status.Queries.ShouldBeNull();
        status.UpdatedAt.ShouldBeNull();
    }

    [Fact]
    public void Returns_one_status_per_organisation_in_request_order()
    {
        // Arrange
        CensusReturn censusReturn = CensusReturnWith(
            new StatusRow { LAEStab = "2222222", ReturnStatusCode = 5 },
            new StatusRow { LAEStab = "1111111", ReturnStatusCode = 7 }
        );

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
            censusReturn
        );

        // Assert
        response
            .Statuses.Select(s => s.OrganisationId)
            .ShouldBe(["first-school", "trust", "second-school"]);
        response
            .Statuses.Select(s => s.Status)
            .ShouldBe(["Approved", StatusDescriptions.NotApplicable, "Rejected"]);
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
        return new CensusReturn { CollectionId = _actionId, StatusRows = [.. statusRows] };
    }

    private static OrganisationStatus MapSchoolStatus(CensusReturn censusReturn)
    {
        return StatusResponseMapper.Map([_school], censusReturn).Statuses.Single();
    }
}
