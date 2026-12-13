namespace TestApplication.Api.Contracts;

public record CreateUserRequest(
    string? FirstName,
    string? LastName,
    string? Email,
    string? Role,
    bool IsActive);
