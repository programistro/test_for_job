using HotChocolate;

namespace WebApp.Dtos;

/// <summary>
/// GraphQL representation of the users table. Kept separate from the EF entity
/// so the persistence model can evolve without breaking the public API.
/// </summary>
[GraphQLName("User")]
public sealed record UserDto(int Id, string Name);
