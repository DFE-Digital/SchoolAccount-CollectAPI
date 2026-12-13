using SchoolAccount.Collect.Api.Endpoints.Shared;
using SchoolAccount.Collect.Api.Endpoints.Status.GetStatuses;

namespace SchoolAccount.Collect.Api.IntegrationTests.TestData;

internal static class TestUsers
{
    public static User ValidUser()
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
}
