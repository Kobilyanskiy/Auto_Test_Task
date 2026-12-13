using TestApplication.Api.Models;

namespace TestApplication.Api.Contracts;

public record UserResponse(
    int Id, string FirstName, string LastName,
    string Email, string Role, bool IsActive)
{
    public static UserResponse From(User u) =>
        new(u.Id, u.FirstName, u.LastName, u.Email, u.Role, u.IsActive);
}
