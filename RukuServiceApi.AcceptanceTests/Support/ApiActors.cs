using System.Text.Json;

namespace RukuServiceApi.AcceptanceTests.Support;

/// <summary>
/// Each person in a scenario gets their own API client: the owner signs in, a guest stays anonymous,
/// anyone else registers. <see cref="Last"/> is what the API answered to the latest call.
/// </summary>
public sealed class ApiActors : IDisposable
{
    private readonly HttpClient _http = new() { BaseAddress = new Uri(ApiSettings.ApiUrl) };
    private readonly Dictionary<string, RukuApi> _clients = new(StringComparer.OrdinalIgnoreCase);

    public string RunId { get; } = Guid.NewGuid().ToString("N")[..8];
    public string Current { get; private set; } = "";
    public RukuApi Api => _clients[Current];
    public ApiResponse Last { get; set; } = new(0, "");

    public async Task As(string actor)
    {
        actor = actor.ToLowerInvariant();
        Current = actor;
        if (_clients.ContainsKey(actor)) return;

        if (actor == "guest")
        {
            _clients[actor] = new RukuApi(_http);
            return;
        }

        var anonymous = new RukuApi(_http);
        var login = actor == "owner"
            ? await anonymous.PostAuthLogin(new { email = ApiSettings.OwnerEmail, uid = ApiSettings.OwnerPassword })
            : await anonymous.PostAuthRegister(new { email = Email(actor), uid = $"pw-{actor}-{RunId}", displayName = DisplayName(actor), emailVerified = true, provider = 5 });
        if (login.Status != 200)
            throw new InvalidOperationException($"Could not sign in as {actor}: {login.Status} {login.Body}");

        var token = JsonDocument.Parse(login.Body).RootElement.GetProperty("token").GetString();
        _clients[actor] = new RukuApi(_http, token);
    }

    public string DisplayName(string actor) => $"{char.ToUpperInvariant(actor[0])}{actor[1..]} {RunId}";

    public string Email(string actor) => $"{actor.ToLowerInvariant()}.{RunId}@example.test";

    /// <summary>The note a person puts on their booking, which identifies it in any list.</summary>
    public string Note(string actor) => $"{actor.ToLowerInvariant()} booking {RunId}";

    /// <summary>The id of the first record a list returns that contains <paramref name="text"/>.</summary>
    public async Task<int> IdOf(Func<Task<ApiResponse>> list, string text)
    {
        var response = await list();
        foreach (var item in response.Items())
        {
            if (item.GetRawText().Contains(text)) return item.GetProperty("id").GetInt32();
        }
        throw new InvalidOperationException($"No record containing \"{text}\" in: {response.Body}");
    }

    public void Dispose() => _http.Dispose();
}
