// Generated from ruku-api.map.json, extracted from the RukuServiceApi controllers.
// Each method cites the endpoint it calls; regenerate rather than edit by hand.
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace RukuServiceApi.AcceptanceTests.Support;

/// <summary>The endpoints the use cases talk about, called as one signed-in person (or anonymously).</summary>
public sealed class RukuApi(HttpClient http, string? token = null)
{
    // Controllers/AuthController.cs:28 · POST api/auth/login · anonymous · body LoginRequest
    public Task<ApiResponse> PostAuthLogin(object body) => Send(HttpMethod.Post, "auth/login", body);

    // Controllers/AuthController.cs:85 · POST api/auth/register · anonymous · body CreateUserRequest
    public Task<ApiResponse> PostAuthRegister(object body) => Send(HttpMethod.Post, "auth/register", body);

    // Controllers/AuthController.cs:140 · POST api/auth/google · anonymous · body GoogleLoginRequest
    public Task<ApiResponse> PostAuthGoogle(object body) => Send(HttpMethod.Post, "auth/google", body);

    // Controllers/AuthController.cs:194 · POST api/auth/github · anonymous · body GitHubLoginRequest
    public Task<ApiResponse> PostAuthGithub(object body) => Send(HttpMethod.Post, "auth/github", body);

    // Controllers/AvailabilitiesController.cs:25 · GET api/availabilities/dates · AuthenticatedUser
    public Task<ApiResponse> GetAvailabilitiesDates() => Send(HttpMethod.Get, "availabilities/dates");

    // Controllers/AvailabilitiesController.cs:62 · GET api/availabilities/services · AuthenticatedUser
    public Task<ApiResponse> GetAvailabilitiesServices() => Send(HttpMethod.Get, "availabilities/services");

    // Controllers/AvailabilitiesController.cs:94 · POST api/availabilities/timeslots · AuthenticatedUser · body TimeslotRequest
    public Task<ApiResponse> PostAvailabilitiesTimeslots(object body) => Send(HttpMethod.Post, "availabilities/timeslots", body);

    // Controllers/AvailabilitiesController.cs:165 · POST api/availabilities · AuthenticatedUser · body Availability
    public Task<ApiResponse> PostAvailabilities(object body) => Send(HttpMethod.Post, "availabilities", body);

    // Controllers/AvailabilitiesController.cs:176 · PUT api/availabilities/{id} · AuthenticatedUser · body Availability
    public Task<ApiResponse> PutAvailabilities(int id, object body) => Send(HttpMethod.Put, $"availabilities/{id}", body);

    // Controllers/BaseController.cs:20 · GET api/availabilities · AuthenticatedUser
    public Task<ApiResponse> GetAvailabilities() => Send(HttpMethod.Get, "availabilities");

    // Controllers/BaseController.cs:51 · GET api/availabilities/{id} · AuthenticatedUser
    public Task<ApiResponse> GetAvailabilitiesById(int id) => Send(HttpMethod.Get, $"availabilities/{id}");

    // Controllers/BaseController.cs:134 · DELETE api/availabilities/{id} · AuthenticatedUser
    public Task<ApiResponse> DeleteAvailabilities(int id) => Send(HttpMethod.Delete, $"availabilities/{id}");

    // Controllers/SchedulesController.cs:23 · GET api/schedules · AuthenticatedUser
    public Task<ApiResponse> GetSchedules() => Send(HttpMethod.Get, "schedules");

    // Controllers/SchedulesController.cs:47 · GET api/schedules/{id} · AuthenticatedUser
    public Task<ApiResponse> GetSchedulesById(int id) => Send(HttpMethod.Get, $"schedules/{id}");

    // Controllers/SchedulesController.cs:59 · POST api/schedules · AuthenticatedUser · body Schedule
    public Task<ApiResponse> PostSchedules(object body) => Send(HttpMethod.Post, "schedules", body);

    // Controllers/SchedulesController.cs:73 · PUT api/schedules/{id} · AuthenticatedUser · body Schedule
    public Task<ApiResponse> PutSchedules(int id, object body) => Send(HttpMethod.Put, $"schedules/{id}", body);

    // Controllers/SchedulesController.cs:100 · DELETE api/schedules/{id} · AuthenticatedUser
    public Task<ApiResponse> DeleteSchedules(int id) => Send(HttpMethod.Delete, $"schedules/{id}");

    // Controllers/ServicesController.cs:17 · POST api/services/create · AuthenticatedUser · body CreateServiceRequest
    public Task<ApiResponse> PostServicesCreate(object body) => Send(HttpMethod.Post, "services/create", body);

    // Controllers/ServicesController.cs:69 · PUT api/services/update/{id} · AuthenticatedUser · body UpdateServiceRequest
    public Task<ApiResponse> PutServicesUpdate(int id, object body) => Send(HttpMethod.Put, $"services/update/{id}", body);

    // Controllers/BaseController.cs:20 · GET api/services · AuthenticatedUser
    public Task<ApiResponse> GetServices() => Send(HttpMethod.Get, "services");

    // Controllers/BaseController.cs:51 · GET api/services/{id} · AuthenticatedUser
    public Task<ApiResponse> GetServicesById(int id) => Send(HttpMethod.Get, $"services/{id}");

    // Controllers/BaseController.cs:77 · POST api/services · AuthenticatedUser · body Service
    public Task<ApiResponse> PostServices(object body) => Send(HttpMethod.Post, "services", body);

    // Controllers/BaseController.cs:101 · PUT api/services/{id} · AuthenticatedUser · body Service
    public Task<ApiResponse> PutServices(int id, object body) => Send(HttpMethod.Put, $"services/{id}", body);

    // Controllers/BaseController.cs:134 · DELETE api/services/{id} · AuthenticatedUser
    public Task<ApiResponse> DeleteServices(int id) => Send(HttpMethod.Delete, $"services/{id}");

    // Controllers/UsersController.cs:16 · PUT api/users/{id}/role · AdminOnly · body string
    public Task<ApiResponse> PutUsersRole(int id, object body) => Send(HttpMethod.Put, $"users/{id}/role", body);

    // Controllers/BaseController.cs:20 · GET api/users · Authenticated
    public Task<ApiResponse> GetUsers() => Send(HttpMethod.Get, "users");

    // Controllers/BaseController.cs:51 · GET api/users/{id} · Authenticated
    public Task<ApiResponse> GetUsersById(int id) => Send(HttpMethod.Get, $"users/{id}");

    // Controllers/BaseController.cs:77 · POST api/users · Authenticated · body User
    public Task<ApiResponse> PostUsers(object body) => Send(HttpMethod.Post, "users", body);

    // Controllers/BaseController.cs:101 · PUT api/users/{id} · Authenticated · body User
    public Task<ApiResponse> PutUsers(int id, object body) => Send(HttpMethod.Put, $"users/{id}", body);

    // Controllers/BaseController.cs:134 · DELETE api/users/{id} · Authenticated
    public Task<ApiResponse> DeleteUsers(int id) => Send(HttpMethod.Delete, $"users/{id}");

    private async Task<ApiResponse> Send(HttpMethod method, string path, object? body = null)
    {
        using var request = new HttpRequestMessage(method, path);
        if (token != null) request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        if (body != null) request.Content = JsonContent.Create(body);
        using var response = await http.SendAsync(request);
        return new ApiResponse((int)response.StatusCode, await response.Content.ReadAsStringAsync());
    }
}

/// <summary>What the API answered: the status, the raw body, and the 409 code if there is one.</summary>
public sealed record ApiResponse(int Status, string Body)
{
    public string? Code => TryJson(out var json) && json.ValueKind == JsonValueKind.Object && json.TryGetProperty("code", out var code) ? code.GetString() : null;

    public string[] Strings() => TryJson(out var json) && json.ValueKind == JsonValueKind.Array ? [.. json.EnumerateArray().Select(x => x.ToString())] : [];

    public JsonElement[] Items() => TryJson(out var json) && json.ValueKind == JsonValueKind.Array ? [.. json.EnumerateArray()] : [];

    private bool TryJson(out JsonElement json)
    {
        try { json = JsonDocument.Parse(Body).RootElement.Clone(); return true; }
        catch (JsonException) { json = default; return false; }
    }
}
