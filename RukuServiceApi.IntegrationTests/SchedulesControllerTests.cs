using System.Text.Json;

namespace RukuServiceApi.IntegrationTests;

[TestClass]
public sealed class SchedulesControllerTests
{
    private static readonly HttpClient Client = TestHelpers.GetClient();
    private static string? _adminToken;

    [ClassInitialize]
    public static async Task ClassInitialize(TestContext context)
    {
        _adminToken = await TestHelpers.GetAdminTokenAsync();
    }

    [TestMethod]
    public async Task GetAllSchedules_WithAuth_ShouldReturnList()
    {
        var request = TestHelpers.CreateAuthenticatedRequest(HttpMethod.Get, "/api/schedules", _adminToken);
        var response = await Client.SendAsync(request);

        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();
        var schedules = JsonDocument.Parse(content);

        Assert.IsNotNull(schedules);
    }

    [TestMethod]
    public async Task GetAllSchedules_WithoutAuth_ShouldReturnUnauthorized()
    {
        var response = await Client.GetAsync("/api/schedules");

        Assert.AreEqual(System.Net.HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [TestMethod]
    public async Task CreateSchedule_WithValidData_ShouldReturnCreated()
    {
        var schedule = new
        {
            contactName = "Test User",
            selectedDate = DateTime.Now.AddDays(5),
            services = new[] { "Web Development" },
            timeslots = new[] { "10:00" },
            note = "Test schedule",
            uid = "test-uid-123",
        };

        var request = TestHelpers.CreateAuthenticatedRequest(HttpMethod.Post, "/api/schedules", _adminToken);
        request.Content = TestHelpers.CreateJsonContent(schedule);
        var response = await Client.SendAsync(request);

        Assert.AreEqual(System.Net.HttpStatusCode.Created, response.StatusCode);
        var responseContent = await response.Content.ReadAsStringAsync();
        var createdSchedule = JsonDocument.Parse(responseContent);

        Assert.IsTrue(createdSchedule.RootElement.TryGetProperty("id", out _));
    }

    [TestMethod]
    public async Task Subscriber_CreateSchedule_StampsUidFromJwt()
    {
        var (subscriberToken, subscriberUid) = await TestHelpers.GetSubscriberAsync();
        Assert.IsNotNull(subscriberToken);
        Assert.IsNotNull(subscriberUid);

        var schedule = new
        {
            contactName = "Subscriber User",
            selectedDate = DateTime.Now.AddDays(6),
            services = new[] { "Mobile App Development" },
            timeslots = new[] { "11:00" },
            note = "Subscriber schedule",
            uid = "malicious-uid"
        };

        var request = TestHelpers.CreateAuthenticatedRequest(HttpMethod.Post, "/api/schedules", subscriberToken);
        request.Content = TestHelpers.CreateJsonContent(schedule);
        var response = await Client.SendAsync(request);

        Assert.AreEqual(System.Net.HttpStatusCode.Created, response.StatusCode);
        var createdSchedule = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.AreEqual(subscriberUid, createdSchedule.RootElement.GetProperty("uid").GetString());
    }

    [TestMethod]
    public async Task Subscriber_GetById_OtherUsersSchedule_ReturnsNotFound()
    {
        var adminRequest = TestHelpers.CreateAuthenticatedRequest(HttpMethod.Post, "/api/schedules", _adminToken);
        adminRequest.Content = TestHelpers.CreateJsonContent(new
        {
            contactName = "Admin Owned",
            selectedDate = DateTime.Now.AddDays(7),
            services = new[] { "Web Development" },
            timeslots = new[] { "12:00" },
            note = "Admin schedule",
        });
        var adminResponse = await Client.SendAsync(adminRequest);
        adminResponse.EnsureSuccessStatusCode();
        var adminSchedule = JsonDocument.Parse(await adminResponse.Content.ReadAsStringAsync());
        var scheduleId = adminSchedule.RootElement.GetProperty("id").GetInt32();

        var (subscriberToken, _) = await TestHelpers.GetSubscriberAsync();
        var getRequest = TestHelpers.CreateAuthenticatedRequest(HttpMethod.Get, $"/api/schedules/{scheduleId}", subscriberToken);
        var getResponse = await Client.SendAsync(getRequest);

        Assert.AreEqual(System.Net.HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    [TestMethod]
    public async Task GetScheduleById_WithValidId_ShouldReturnSchedule()
    {
        var schedule = new
        {
            contactName = "Get Test User",
            selectedDate = DateTime.Now.AddDays(6),
            services = new[] { "Mobile App Development" },
            timeslots = new[] { "13:00" },
        };

        var request = TestHelpers.CreateAuthenticatedRequest(HttpMethod.Post, "/api/schedules", _adminToken);
        request.Content = TestHelpers.CreateJsonContent(schedule);
        var createResponse = await Client.SendAsync(request);
        createResponse.EnsureSuccessStatusCode();

        var createdSchedule = JsonDocument.Parse(await createResponse.Content.ReadAsStringAsync());
        var scheduleId = createdSchedule.RootElement.GetProperty("id").GetInt32();

        var getRequest = TestHelpers.CreateAuthenticatedRequest(HttpMethod.Get, $"/api/schedules/{scheduleId}", _adminToken);
        var getResponse = await Client.SendAsync(getRequest);
        getResponse.EnsureSuccessStatusCode();

        var getContent = await getResponse.Content.ReadAsStringAsync();
        var fetchedSchedule = JsonDocument.Parse(getContent);

        Assert.AreEqual(scheduleId, fetchedSchedule.RootElement.GetProperty("id").GetInt32());
    }

    [TestMethod]
    public async Task UpdateSchedule_WithValidData_ShouldReturnOk()
    {
        var schedule = new
        {
            contactName = "Update Test User",
            selectedDate = DateTime.Now.AddDays(7),
            services = new[] { "Web Development" },
            timeslots = new[] { "14:00" },
        };

        var createRequest = TestHelpers.CreateAuthenticatedRequest(HttpMethod.Post, "/api/schedules", _adminToken);
        createRequest.Content = TestHelpers.CreateJsonContent(schedule);
        var createResponse = await Client.SendAsync(createRequest);
        createResponse.EnsureSuccessStatusCode();

        var createdSchedule = JsonDocument.Parse(await createResponse.Content.ReadAsStringAsync());
        var scheduleId = createdSchedule.RootElement.GetProperty("id").GetInt32();

        var updateSchedule = new
        {
            id = scheduleId,
            contactName = "Updated Test User",
            selectedDate = DateTime.Now.AddDays(8),
            services = new[] { "Mobile App Development" },
            timeslots = new[] { "15:00" },
            note = "Updated note",
        };

        var updateRequest = TestHelpers.CreateAuthenticatedRequest(HttpMethod.Put, $"/api/schedules/{scheduleId}", _adminToken);
        updateRequest.Content = TestHelpers.CreateJsonContent(updateSchedule);
        var updateResponse = await Client.SendAsync(updateRequest);

        updateResponse.EnsureSuccessStatusCode();
    }

    /// <summary>The booking form sends no id in the body; the route alone says which booking to move.</summary>
    [TestMethod]
    public async Task UpdateSchedule_WithoutIdInBody_UpdatesTheScheduleInTheRoute()
    {
        var day = DateTime.Today.AddDays(12);
        var created = await Send(HttpMethod.Post, "/api/schedules", _adminToken, new
        {
            contactName = "Reschedule Test User",
            selectedDate = day,
            services = new[] { "Web Development" },
            timeslots = new[] { "09:00" },
        });
        Assert.AreEqual(System.Net.HttpStatusCode.Created, created.StatusCode);
        var scheduleId = await IdOf(created);

        try
        {
            var updated = await Send(HttpMethod.Put, $"/api/schedules/{scheduleId}", _adminToken, new
            {
                contactName = "Reschedule Test User",
                selectedDate = day,
                services = new[] { "Web Development" },
                timeslots = new[] { "10:00" },
            });
            Assert.AreEqual(System.Net.HttpStatusCode.OK, updated.StatusCode);
            Assert.AreEqual(scheduleId, await IdOf(updated));

            var fetched = await Send(HttpMethod.Get, $"/api/schedules/{scheduleId}", _adminToken);
            fetched.EnsureSuccessStatusCode();
            var body = JsonDocument.Parse(await fetched.Content.ReadAsStringAsync());
            Assert.AreEqual("10:00", body.RootElement.GetProperty("timeslots")[0].GetString());
        }
        finally
        {
            await Send(HttpMethod.Delete, $"/api/schedules/{scheduleId}", _adminToken);
        }
    }

    [TestMethod]
    public async Task DeleteSchedule_WithValidId_ShouldReturnNoContent()
    {
        var schedule = new
        {
            contactName = "Delete Test User",
            selectedDate = DateTime.Now.AddDays(9),
            services = new[] { "Web Development" },
            timeslots = new[] { "16:00" },
        };

        var createRequest = TestHelpers.CreateAuthenticatedRequest(HttpMethod.Post, "/api/schedules", _adminToken);
        createRequest.Content = TestHelpers.CreateJsonContent(schedule);
        var createResponse = await Client.SendAsync(createRequest);
        createResponse.EnsureSuccessStatusCode();

        var createdSchedule = JsonDocument.Parse(await createResponse.Content.ReadAsStringAsync());
        var scheduleId = createdSchedule.RootElement.GetProperty("id").GetInt32();

        var deleteRequest = TestHelpers.CreateAuthenticatedRequest(HttpMethod.Delete, $"/api/schedules/{scheduleId}", _adminToken);
        var deleteResponse = await Client.SendAsync(deleteRequest);

        Assert.AreEqual(System.Net.HttpStatusCode.NoContent, deleteResponse.StatusCode);
    }

    // ── One booking per slot ──────────────────────────────────────────

    [TestMethod]
    public async Task CreateSchedule_SlotAlreadyBooked_ReturnsConflict()
    {
        var booking = new
        {
            contactName = "First Booker",
            selectedDate = DateTime.Today.AddDays(11),
            services = new[] { "Web Development" },
            timeslots = new[] { "09:00" },
        };
        var first = await Send(HttpMethod.Post, "/api/schedules", _adminToken, booking);
        Assert.AreEqual(System.Net.HttpStatusCode.Created, first.StatusCode);
        var firstId = await IdOf(first);

        try
        {
            var (subscriberToken, _) = await TestHelpers.GetSubscriberAsync();
            var second = await Send(HttpMethod.Post, "/api/schedules", subscriberToken, booking with { });

            Assert.AreEqual(System.Net.HttpStatusCode.Conflict, second.StatusCode);
            var body = JsonDocument.Parse(await second.Content.ReadAsStringAsync());
            Assert.AreEqual("SLOT_TAKEN", body.RootElement.GetProperty("code").GetString());
        }
        finally
        {
            await Send(HttpMethod.Delete, $"/api/schedules/{firstId}", _adminToken);
        }
    }

    [TestMethod]
    public async Task GetTimeSlots_HidesSlotsOthersBooked_ButShowsTheBookerTheirOwn()
    {
        var day = DateTime.Today.AddDays(400);
        var service = $"Slot Test {Guid.NewGuid():N}";
        int? availabilityId = null;
        int? scheduleId = null;

        try
        {
            var window = await Send(HttpMethod.Post, "/api/availabilities", _adminToken, new
            {
                startDate = day,
                endDate = day.AddDays(1),
                services = new[] { service },
                timeslots = new[] { "09:00", "10:00" },
            });
            Assert.AreEqual(System.Net.HttpStatusCode.Created, window.StatusCode);
            availabilityId = await IdOf(window);

            var booking = await Send(HttpMethod.Post, "/api/schedules", _adminToken, new
            {
                contactName = "Slot Holder",
                selectedDate = day,
                services = new[] { service },
                timeslots = new[] { "09:00" },
            });
            Assert.AreEqual(System.Net.HttpStatusCode.Created, booking.StatusCode);
            scheduleId = await IdOf(booking);

            var request = new { date = day, services = new[] { service } };
            var (subscriberToken, _) = await TestHelpers.GetSubscriberAsync();

            CollectionAssert.AreEqual(new[] { "10:00" }, await Slots(subscriberToken, request), "another customer must not be offered the booked slot");
            CollectionAssert.AreEqual(new[] { "09:00", "10:00" }, await Slots(_adminToken, request), "the booker still sees their own slot");
        }
        finally
        {
            if (scheduleId != null) await Send(HttpMethod.Delete, $"/api/schedules/{scheduleId}", _adminToken);
            if (availabilityId != null) await Send(HttpMethod.Delete, $"/api/availabilities/{availabilityId}", _adminToken);
        }
    }

    private static async Task<HttpResponseMessage> Send(HttpMethod method, string url, string? token, object? body = null)
    {
        var request = TestHelpers.CreateAuthenticatedRequest(method, url, token);
        if (body != null) request.Content = TestHelpers.CreateJsonContent(body);
        return await Client.SendAsync(request);
    }

    private static async Task<int> IdOf(HttpResponseMessage response) =>
        JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement.GetProperty("id").GetInt32();

    private static async Task<string[]> Slots(string? token, object request)
    {
        var response = await Send(HttpMethod.Post, "/api/availabilities/timeslots", token, request);
        response.EnsureSuccessStatusCode();
        return JsonSerializer.Deserialize<string[]>(await response.Content.ReadAsStringAsync()) ?? [];
    }
}
