using System.Globalization;
using SchoolAccount.Collect.Application.Abstractions.Data;
using SchoolAccount.Collect.Application.Actions.GetAction;
using Shouldly;

namespace SchoolAccount.Collect.Application.UnitTests.Actions.GetAction;

public static class GetActionMapperTests
{
    private const string _actionId = "test-action-id";

    private static readonly Uri _guidanceUrl = new(
        "https://example.test/guidance/test-action-id.json"
    );

    private static readonly DateTimeOffset _now = Parse("2026-06-10T12:00:00+00:00");

    public class ToTimeline
    {
        [Fact]
        public void Contains_open_due_and_closed_phases_in_order()
        {
            // Arrange
            var collectionDates = CreateCollectionDates();

            // Act
            var response = GetActionMapper.ToTimeline(collectionDates);

            // Assert
            response.Select(phase => phase.Key).ShouldBe(["Open", "Due", "Closed"]);
        }

        [Fact]
        public void Phases_have_the_correct_states()
        {
            // Arrange
            var collectionDates = CreateCollectionDates();

            // Act
            var response = GetActionMapper.ToTimeline(collectionDates);

            // Assert
            response
                .Select(phase => phase.State)
                .ShouldBe([PhaseState.Open, PhaseState.Open, PhaseState.Closed]);
        }

        [Fact]
        public void Phase_dates_keep_their_london_offset()
        {
            // Arrange
            var collectionDates = CreateCollectionDates();

            // Act
            var response = GetActionMapper.ToTimeline(collectionDates);

            // Assert
            // DateTimeOffset equality ignores the offset, so compare the ISO 8601 text.
            response
                .Select(phase => Format(phase.DateFrom))
                .ShouldBe([
                    "2026-01-05T09:00:00+00:00",
                    "2026-02-10T17:00:00+00:00",
                    "2026-06-20T23:59:00+01:00",
                ]);
        }

        [Theory]
        [InlineData("2026-06-01T08:00:00+00:00", "2026-06-01T09:00:00+01:00")]
        [InlineData("2026-12-01T17:00:00+00:00", "2026-12-01T17:00:00+00:00")]
        [InlineData("2026-06-01T12:30:00+05:30", "2026-06-01T08:00:00+01:00")]
        [InlineData("2026-03-29T00:59:00+00:00", "2026-03-29T00:59:00+00:00")]
        [InlineData("2026-03-29T01:00:00+00:00", "2026-03-29T02:00:00+01:00")]
        [InlineData("2026-10-25T00:30:00+00:00", "2026-10-25T01:30:00+01:00")]
        [InlineData("2026-10-25T01:30:00+00:00", "2026-10-25T01:30:00+00:00")]
        public void Phase_dates_are_anchored_to_london_time(string storedDate, string expectedDate)
        {
            // Arrange
            var collectionDates = new CollectionDates
            {
                OpenDate = Parse(storedDate),
                DueDate = Parse("2027-01-01T00:00:00+00:00"),
                CloseDate = Parse("2027-01-02T00:00:00+00:00"),
            };

            // Act
            var response = GetActionMapper.ToTimeline(collectionDates);

            // Assert
            Format(response[0].DateFrom).ShouldBe(expectedDate);
        }
    }

    public class MapToGetActionResponse
    {
        [Fact]
        public void Uses_the_action_id_as_the_action_name()
        {
            // Act
            var response = GetActionMapper.MapToGetActionResponse(
                _actionId,
                CreateCollectionDates(),
                _guidanceUrl,
                _now
            );

            // Assert
            response.ActionName.ShouldBe(_actionId);
        }

        [Fact]
        public void Contains_the_timeline_built_from_collection_dates()
        {
            // Arrange
            var collectionDates = CreateCollectionDates();

            // Act
            var response = GetActionMapper.MapToGetActionResponse(
                _actionId,
                collectionDates,
                _guidanceUrl,
                _now
            );

            // Assert
            response
                .Timeline.Select(phase => (phase.Key, phase.State, Format(phase.DateFrom)))
                .ShouldBe(
                    GetActionMapper
                        .ToTimeline(collectionDates)
                        .Select(phase => (phase.Key, phase.State, Format(phase.DateFrom)))
                );
        }

        [Fact]
        public void Contains_the_guidance_url_when_one_is_given()
        {
            // Act
            var response = GetActionMapper.MapToGetActionResponse(
                _actionId,
                CreateCollectionDates(),
                _guidanceUrl,
                _now
            );

            // Assert
            response.GuidanceUrl.ShouldBe(_guidanceUrl);
        }

        [Fact]
        public void Has_no_guidance_url_when_none_is_given()
        {
            // Act
            var response = GetActionMapper.MapToGetActionResponse(
                _actionId,
                CreateCollectionDates(),
                guidanceUrl: null,
                _now
            );

            // Assert
            response.GuidanceUrl.ShouldBeNull();
        }

        [Theory]
        [InlineData(1, 2, 3, PhaseState.Upcoming)]
        [InlineData(-1, 2, 3, PhaseState.Open)]
        [InlineData(-2, -1, 3, PhaseState.Open)]
        [InlineData(-3, -2, -1, PhaseState.Closed)]
        public void Current_state_is_the_state_of_the_latest_phase_that_has_started(
            int openOffsetDays,
            int dueOffsetDays,
            int closeOffsetDays,
            PhaseState expectedState
        )
        {
            // Arrange
            var collectionDates = new CollectionDates
            {
                OpenDate = _now.AddDays(openOffsetDays),
                DueDate = _now.AddDays(dueOffsetDays),
                CloseDate = _now.AddDays(closeOffsetDays),
            };

            // Act
            var response = GetActionMapper.MapToGetActionResponse(
                _actionId,
                collectionDates,
                _guidanceUrl,
                _now
            );

            // Assert
            response.CurrentState.ShouldBe(expectedState);
        }

        // The collection opens at 09:00 and closes at 17:00 London time, during BST.
        [Theory]
        [InlineData("2026-06-01T07:59:59+00:00", PhaseState.Upcoming)]
        [InlineData("2026-06-01T08:00:00+00:00", PhaseState.Open)]
        [InlineData("2026-06-01T08:30:00+00:00", PhaseState.Open)]
        [InlineData("2026-06-30T15:59:59+00:00", PhaseState.Open)]
        [InlineData("2026-06-30T16:00:00+00:00", PhaseState.Closed)]
        [InlineData("2026-06-30T16:30:00+00:00", PhaseState.Closed)]
        public void Current_state_changes_at_the_london_time_of_each_phase_during_bst(
            string now,
            PhaseState expectedState
        )
        {
            // Arrange
            var collectionDates = new CollectionDates
            {
                OpenDate = Parse("2026-06-01T09:00:00+01:00"),
                DueDate = Parse("2026-06-15T17:00:00+01:00"),
                CloseDate = Parse("2026-06-30T17:00:00+01:00"),
            };

            // Act
            var response = GetActionMapper.MapToGetActionResponse(
                _actionId,
                collectionDates,
                _guidanceUrl,
                Parse(now)
            );

            // Assert
            response.CurrentState.ShouldBe(expectedState);
        }

        [Fact]
        public void Current_state_compares_dates_by_instant_regardless_of_offset()
        {
            // Arrange
            var bst = TimeSpan.FromHours(1);

            var collectionDates = new CollectionDates
            {
                OpenDate = _now.AddMinutes(-30).ToOffset(bst),
                DueDate = _now.AddDays(1).ToOffset(bst),
                CloseDate = _now.AddDays(2).ToOffset(bst),
            };

            // Act
            var response = GetActionMapper.MapToGetActionResponse(
                _actionId,
                collectionDates,
                _guidanceUrl,
                _now
            );

            // Assert
            response.CurrentState.ShouldBe(PhaseState.Open);
        }
    }

    private static CollectionDates CreateCollectionDates()
    {
        return new CollectionDates
        {
            OpenDate = Parse("2026-01-05T09:00:00+00:00"),
            DueDate = Parse("2026-02-10T17:00:00+00:00"),
            CloseDate = Parse("2026-06-20T23:59:00+01:00"),
        };
    }

    private static DateTimeOffset Parse(string value)
    {
        return DateTimeOffset.Parse(value, CultureInfo.InvariantCulture);
    }

    private static string Format(DateTimeOffset value)
    {
        return value.ToString("yyyy-MM-ddTHH:mm:sszzz", CultureInfo.InvariantCulture);
    }
}
