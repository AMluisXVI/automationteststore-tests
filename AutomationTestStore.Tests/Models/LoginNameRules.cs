namespace AutomationTestStore.Tests.Models;

public sealed record LoginNameRules(int MinLength, int MaxLength)
{
    public string ExpectedError =>
        $"Login name must be alphanumeric only and between {MinLength} and {MaxLength} characters!";

    /// <summary>Boundary values of the valid range, by the case names used in the Examples tables.</summary>
    public int LengthFor(string caseKey) => caseKey switch
    {
        "tooShort" => MinLength - 1,
        "minLength" => MinLength,
        "maxLength" => MaxLength,
        "tooLong" => MaxLength + 1,
        _ => throw new ArgumentOutOfRangeException(nameof(caseKey), caseKey, "Unknown login name case.")
    };

    public bool IsValidLength(int length) => length >= MinLength && length <= MaxLength;
}
