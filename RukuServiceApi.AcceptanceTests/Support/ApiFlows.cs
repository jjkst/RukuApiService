namespace RukuServiceApi.AcceptanceTests.Support;

/// <summary>Written by a person: shared set-up for the steps step 6 left pending.</summary>
public static class ApiFlows
{
    public const string Service = "Website Audit";

    public static async Task LaunchService(this ApiActors actors)
    {
        await actors.As("owner");
        Expect2xx(await actors.Api.PostServicesCreate(new
        {
            title = Service,
            description = $"{Service} offered for booking.",
            features = Array.Empty<string>(),
            pricingPlans = Array.Empty<object>()
        }), "launch the service");
    }

    public static async Task OpenWindow(this ApiActors actors, DateTime from, DateTime to, params string[] times)
    {
        await actors.As("owner");
        Expect2xx(await actors.Api.PostAvailabilities(new
        {
            startDate = ApiText.ApiDate(from),
            endDate = ApiText.ApiDate(to),
            services = new[] { Service },
            timeslots = times.Select(ApiText.Slot).ToArray()
        }), "open the window");
    }

    public static async Task Book(this ApiActors actors, string actor, DateTime day, string time)
    {
        await actors.As(actor);
        Expect2xx(await actors.Api.PostSchedules(new
        {
            contactName = actors.DisplayName(actor),
            selectedDate = ApiText.ApiDate(day),
            services = new[] { Service },
            timeslots = new[] { ApiText.Slot(time) },
            note = actors.Note(actor)
        }), "book");
    }

    private static void Expect2xx(ApiResponse response, string what)
    {
        if (response.Status is < 200 or > 299)
            throw new InvalidOperationException($"Set-up failed to {what}: {response.Status} {response.Body}");
    }
}
