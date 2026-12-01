using System.Text.Json;
using AutomationTestStore.Tests.Models;

namespace AutomationTestStore.Tests.Core;

/// <summary>Reads TestData/testdata.json once; scenarios refer to its entries by key.</summary>
public static class TestDataProvider
{
    private static readonly Lazy<TestDataFile> Data = new(Load);

    public static LoginNameRules LoginName => Data.Value.LoginName;

    public static UserData NewUser(string key)
    {
        if (!Data.Value.Users.TryGetValue(key, out var template))
        {
            throw new KeyNotFoundException($"User '{key}' is not defined in testdata.json.");
        }

        var unique = RandomAlphanumeric(10);
        return template with { LoginName = $"user{unique}", Email = $"user{unique}@example.com" };
    }

    public static string RandomAlphanumeric(int length)
    {
        const string chars = "abcdefghijklmnopqrstuvwxyz0123456789";
        return new string(Enumerable.Range(0, length).Select(_ => chars[Random.Shared.Next(chars.Length)]).ToArray());
    }

    private static TestDataFile Load()
    {
        var json = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "TestData", "testdata.json"));
        return JsonSerializer.Deserialize<TestDataFile>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
            ?? throw new InvalidOperationException("testdata.json is empty.");
    }

    private sealed record TestDataFile(Dictionary<string, UserData> Users, LoginNameRules LoginName);
}
