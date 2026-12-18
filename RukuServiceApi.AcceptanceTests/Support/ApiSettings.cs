namespace RukuServiceApi.AcceptanceTests.Support;

/// <summary>
/// Where the API is and who the owner is. The checks create and delete data, so they only run
/// against a local API. Set OWNER_EMAIL / OWNER_PASSWORD (see local.runsettings.example).
/// </summary>
public static class ApiSettings
{
    public static string ApiUrl { get; } = Environment.GetEnvironmentVariable("API_URL") ?? "http://localhost:5002/api/";
    public static string OwnerEmail => Required("OWNER_EMAIL");
    public static string OwnerPassword => Required("OWNER_PASSWORD");

    public static void RequireLocal()
    {
        var host = new Uri(ApiUrl).Host;
        if (host is not ("localhost" or "127.0.0.1"))
            throw new InvalidOperationException($"API_URL must be a local API, not {ApiUrl}: the checks create and delete data.");
    }

    private static string Required(string name) =>
        Environment.GetEnvironmentVariable(name) is { Length: > 0 } value
            ? value
            : throw new InvalidOperationException($"Set {name} (copy local.runsettings.example to local.runsettings and fill it in).");
}
