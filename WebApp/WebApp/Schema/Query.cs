using HotChocolate;
using Microsoft.EntityFrameworkCore;
using WebApp.Data;
using WebApp.Dtos;

namespace WebApp.GraphQL;

/// <summary>
/// Root GraphQL query type.
/// </summary>
public class Query
{
    /// <summary>
    /// Returns the user with the given name or null when no such user exists.
    /// </summary>
    public async Task<UserDto?> GetUser(
        string name,
        [Service] WalletDbContext db,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new GraphQLException(
                ErrorBuilder.New()
                    .SetMessage("Name must not be empty.")
                    .SetCode("INVALID_INPUT")
                    .Build());
        }

        return await db.Users
            .AsNoTracking()
            .Where(u => u.Name == name)
            .Select(u => new UserDto(u.Id, u.Name))
            .FirstOrDefaultAsync(ct);
    }
}
