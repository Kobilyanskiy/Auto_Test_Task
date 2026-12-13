using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TestApplication.Api.Contracts;
using TestApplication.Api.Data;
using TestApplication.Api.Models;

namespace TestApplication.Api.Controllers;

[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    private static readonly Regex EmailRegex =
        new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

    private readonly AppDbContext _db;
    public UsersController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok((await _db.Users.OrderBy(u => u.Id).ToListAsync())
            .Select(UserResponse.From));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var user = await _db.Users.FindAsync(id);
        return user is null ? NotFound() : Ok(UserResponse.From(user));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateUserRequest req)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(req.FirstName))
            errors["firstName"] = ["First name is required."];
        if (string.IsNullOrWhiteSpace(req.LastName))
            errors["lastName"] = ["Last name is required."];
        if (string.IsNullOrWhiteSpace(req.Email) || !EmailRegex.IsMatch(req.Email))
            errors["email"] = ["Email is invalid."];
        if (string.IsNullOrWhiteSpace(req.Role))
            errors["role"] = ["Role is required."];

        if (errors.Count > 0)
            return ValidationProblem(new ValidationProblemDetails(errors));

        var email = req.Email!.Trim();
        if (await _db.Users.AnyAsync(u => u.Email == email))
            return Conflict(new ProblemDetails
            {
                Title = "Duplicate email",
                Detail = $"A user with email '{email}' already exists.",
                Status = StatusCodes.Status409Conflict
            });

        var user = new User
        {
            FirstName = req.FirstName!.Trim(),
            LastName = req.LastName!.Trim(),
            Email = email,
            Role = req.Role!.Trim(),
            IsActive = req.IsActive
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = user.Id }, UserResponse.From(user));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var user = await _db.Users.FindAsync(id);
        if (user is null) return NotFound();
        _db.Users.Remove(user);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
