namespace AutomationTestStore.Tests.Models;

public sealed record UserData(
    string FirstName,
    string LastName,
    string Telephone,
    string Address,
    string City,
    string Country,
    string Region,
    string PostCode,
    string Password)
{
    /// <summary>Login name and e-mail must be unique on the site, so they are generated per run.</summary>
    public string LoginName { get; init; } = string.Empty;

    public string Email { get; init; } = string.Empty;
}
