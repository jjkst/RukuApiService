using Reqnroll;

namespace RukuServiceApi.AcceptanceTests.Support;

/// <summary>
/// The checks act only through the API as each person; cleanup runs as the owner and removes only
/// what they create: the Website Audit service with its windows and bookings, and example.test accounts.
/// </summary>
[Binding]
public sealed class ApiData
{
    [BeforeTestRun]
    public static void LocalOnly() => ApiSettings.RequireLocal();

    [BeforeScenario("api")]
    [AfterScenario("api")]
    public static async Task RemoveTestData()
    {
        using var actors = new ApiActors();
        await actors.As("owner");
        await DeleteWhere(actors, actors.Api.GetSchedules, i => Has(i, "services", ApiFlows.Service), actors.Api.DeleteSchedules);
        await DeleteWhere(actors, actors.Api.GetAvailabilities, i => Has(i, "services", ApiFlows.Service), actors.Api.DeleteAvailabilities);
        await DeleteWhere(actors, actors.Api.GetServices, i => i.TryGetProperty("title", out var t) && t.GetString() == ApiFlows.Service, actors.Api.DeleteServices);
        await DeleteWhere(actors, actors.Api.GetUsers, i => i.TryGetProperty("email", out var e) && (e.GetString() ?? "").EndsWith("@example.test"), actors.Api.DeleteUsers);
    }

    private static async Task DeleteWhere(ApiActors actors, Func<Task<ApiResponse>> list, Func<System.Text.Json.JsonElement, bool> matches, Func<int, Task<ApiResponse>> delete)
    {
        foreach (var item in (await list()).Items().Where(matches))
        {
            var response = await delete(item.GetProperty("id").GetInt32());
            if (response.Status is < 200 or > 299)
                throw new InvalidOperationException($"Cleanup delete failed: {response.Status} {response.Body}");
        }
    }

    private static bool Has(System.Text.Json.JsonElement item, string array, string value) =>
        item.TryGetProperty(array, out var list) && list.ValueKind == System.Text.Json.JsonValueKind.Array &&
        list.EnumerateArray().Any(x => x.GetString() == value);
}
