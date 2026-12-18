// Generated from booking-api.feature (step 5), then wired to the API client (step 6).
// 18 of 24 bodies call the API; the rest were written by a person, each marked with why.
// ApiActors (a signed-in API client per person) and ApiText (the doc's wording → the API's formats)
// are support code written once per app.
using Reqnroll;
using RukuServiceApi.AcceptanceTests.Support;
using static RukuServiceApi.AcceptanceTests.Support.ApiText;

namespace RukuServiceApi.AcceptanceTests.Steps;

[Binding]
public sealed class BookingApiSteps(ApiActors actors)
{
    // UC1: the owner has launched Website Audit and opened 10–20 Jan with 9 AM and 10 AM, and the customer has registered
    [Given(@"^the (owner|customer|guest) has launched Website Audit and opened 10–(\d{1,2} (?:Jan|Feb|Mar|Apr|May|Jun|Jul|Aug|Sep|Oct|Nov|Dec)) with (\d{1,2}(?::\d{2})? [AP]M) and (\d{1,2}(?::\d{2})? [AP]M), and the customer has registered$")]
    public async Task GivenActorHasLaunchedWebsiteAuditAndOpened10DateWithTimeAndTimeAndTheCustomerHasRegis(string actor, string date, string time, string time2)
    {
        // Written by a person. Step 6 left it pending: set-up that spans several people and calls.
        var to = Date(date);
        await actors.LaunchService();
        await actors.OpenWindow(DayOf(to, 10), to, time, time2);
        await actors.As("customer");
    }

    // UC1: the guest lists the bookings
    [When(@"^the (owner|customer|guest) lists the bookings$")]
    public async Task WhenActorListsTheBookings(string actor)
    {
        await actors.As(actor);
        actors.Last = await actors.Api.GetSchedules();
    }

    // UC1: the response is 401
    [Then(@"^the response is 401$")]
    public Task ThenTheResponseIs401()
    {
        Assert.AreEqual(401, actors.Last.Status, actors.Last.Body);
        return Task.CompletedTask;
    }

    // UC1: the customer books Website Audit on 15 Jan at 9 AM
    [When(@"^the (owner|customer|guest) books Website Audit on (\d{1,2} (?:Jan|Feb|Mar|Apr|May|Jun|Jul|Aug|Sep|Oct|Nov|Dec)) at (\d{1,2}(?::\d{2})? [AP]M)$")]
    public async Task WhenActorBooksWebsiteAuditOnDateAtTime(string actor, string date, string time)
    {
        await actors.As(actor);
        actors.Last = await actors.Api.PostSchedules(new { contactName = actors.DisplayName(actors.Current), selectedDate = ApiDate(Date(date)), services = new[] { "Website Audit" }, timeslots = new[] { Slot(time) }, note = actors.Note(actor) });
    }

    // UC1: the response is 201
    [Then(@"^the response is 201$")]
    public Task ThenTheResponseIs201()
    {
        Assert.AreEqual(201, actors.Last.Status, actors.Last.Body);
        return Task.CompletedTask;
    }

    // UC2, UC3: the customer has a 9 AM booking on 15 Jan for Website Audit
    [Given(@"^the (owner|customer|guest) has a (\d{1,2}(?::\d{2})? [AP]M) booking on (\d{1,2} (?:Jan|Feb|Mar|Apr|May|Jun|Jul|Aug|Sep|Oct|Nov|Dec)) for Website Audit$")]
    public async Task GivenActorHasATimeBookingOnDateForWebsiteAudit(string actor, string time, string date)
    {
        // Written by a person. Step 6 left it pending: set-up that spans several people and calls.
        var day = Date(date);
        await actors.LaunchService();
        await actors.OpenWindow(day, day.AddDays(1), "9 AM", "10 AM");
        await actors.Book(actor, day, time);
    }

    // UC2: the customer moves their booking to 10 AM
    [When(@"^the (owner|customer|guest) moves their booking to (\d{1,2}(?::\d{2})? [AP]M)$")]
    public async Task WhenActorMovesTheirBookingToTime(string actor, string time)
    {
        // Written by a person. Step 6 left it pending: no API call matches "moves their booking to {time}".
        // Moves the booking the way the Angular form does: it sends the booking without its id.
        var id = await actors.IdOf(actors.Api.GetSchedules, actors.Note(actor));
        var booking = System.Text.Json.JsonDocument.Parse((await actors.Api.GetSchedulesById(id)).Body).RootElement;
        actors.Last = await actors.Api.PutSchedules(id, new
        {
            contactName = booking.GetProperty("contactName").GetString(),
            selectedDate = booking.GetProperty("selectedDate").GetString(),
            services = booking.GetProperty("services").EnumerateArray().Select(s => s.GetString()).ToArray(),
            timeslots = new[] { Slot(time) },
            note = booking.GetProperty("note").GetString()
        });
    }

    // UC2: the response is 200
    [Then(@"^the response is 200$")]
    public Task ThenTheResponseIs200()
    {
        Assert.AreEqual(200, actors.Last.Status, actors.Last.Body);
        return Task.CompletedTask;
    }

    // UC3: the customer cancels their booking
    [When(@"^the (owner|customer|guest) cancels their booking$")]
    public async Task WhenActorCancelsTheirBooking(string actor)
    {
        await actors.As(actor);
        var id = await actors.IdOf(actors.Api.GetSchedules, actors.Note(actor));
        actors.Last = await actors.Api.DeleteSchedules(id);
    }

    // UC3: the response is 204
    [Then(@"^the response is 204$")]
    public Task ThenTheResponseIs204()
    {
        Assert.AreEqual(204, actors.Last.Status, actors.Last.Body);
        return Task.CompletedTask;
    }

    // UC3: the customer cancels their booking, then asks for the Website Audit slots on 15 Jan
    [When(@"^the (owner|customer|guest) cancels their booking, then asks for the Website Audit slots on (\d{1,2} (?:Jan|Feb|Mar|Apr|May|Jun|Jul|Aug|Sep|Oct|Nov|Dec))$")]
    public async Task WhenActorCancelsTheirBookingThenAsksForTheWebsiteAuditSlotsOnDate(string actor, string date)
    {
        await actors.As(actor);
        var id = await actors.IdOf(actors.Api.GetSchedules, actors.Note(actor));
        actors.Last = await actors.Api.DeleteSchedules(id);
        actors.Last = await actors.Api.PostAvailabilitiesTimeslots(new { date = ApiDate(Date(date)), services = new[] { "Website Audit" } });
    }

    // UC3: 9 AM is offered again
    [Then(@"^(\d{1,2}(?::\d{2})? [AP]M) is offered again$")]
    public Task ThenTimeIsOfferedAgain(string time)
    {
        CollectionAssert.Contains(actors.Last.Strings(), Slot(time), actors.Last.Body);
        return Task.CompletedTask;
    }

    // UC4: Alice and Bob have registered, and the owner has opened 15 Jan for Website Audit with 9 AM and 10 AM
    [Given(@"^Alice and Bob have registered, and the owner has opened (\d{1,2} (?:Jan|Feb|Mar|Apr|May|Jun|Jul|Aug|Sep|Oct|Nov|Dec)) for Website Audit with (\d{1,2}(?::\d{2})? [AP]M) and (\d{1,2}(?::\d{2})? [AP]M)$")]
    public async Task GivenAliceAndBobHaveRegisteredAndTheOwnerHasOpenedDateForWebsiteAuditWithTimeAndTime(string date, string time, string time2)
    {
        // Written by a person. Step 6 left it pending: set-up that spans several people and calls.
        var day = Date(date);
        await actors.LaunchService();
        await actors.OpenWindow(day, day.AddDays(1), time, time2);
        await actors.As("alice");
        await actors.As("bob");
    }

    // UC4: Alice books Website Audit on 15 Jan at 9 AM, then Bob asks for the Website Audit slots on 15 Jan
    [When(@"^Alice books Website Audit on (\d{1,2} (?:Jan|Feb|Mar|Apr|May|Jun|Jul|Aug|Sep|Oct|Nov|Dec)) at (\d{1,2}(?::\d{2})? [AP]M), then Bob asks for the Website Audit slots on (\d{1,2} (?:Jan|Feb|Mar|Apr|May|Jun|Jul|Aug|Sep|Oct|Nov|Dec))$")]
    public async Task WhenAliceBooksWebsiteAuditOnDateAtTimeThenBobAsksForTheWebsiteAuditSlotsOnDate(string date, string time, string date2)
    {
        await actors.As("alice");
        actors.Last = await actors.Api.PostSchedules(new { contactName = actors.DisplayName(actors.Current), selectedDate = ApiDate(Date(date)), services = new[] { "Website Audit" }, timeslots = new[] { Slot(time) }, note = actors.Note("alice") });
        await actors.As("bob");
        actors.Last = await actors.Api.PostAvailabilitiesTimeslots(new { date = ApiDate(Date(date2)), services = new[] { "Website Audit" } });
    }

    // UC4: only 10 AM is offered
    [Then(@"^only (\d{1,2}(?::\d{2})? [AP]M) is offered$")]
    public Task ThenOnlyTimeIsOffered(string time)
    {
        CollectionAssert.AreEqual(new[] { Slot(time) }, actors.Last.Strings(), actors.Last.Body);
        return Task.CompletedTask;
    }

    // UC4: Alice books Website Audit on 15 Jan at 9 AM, then Bob books Website Audit on 15 Jan at 9 AM
    [When(@"^Alice books Website Audit on (\d{1,2} (?:Jan|Feb|Mar|Apr|May|Jun|Jul|Aug|Sep|Oct|Nov|Dec)) at (\d{1,2}(?::\d{2})? [AP]M), then Bob books Website Audit on (\d{1,2} (?:Jan|Feb|Mar|Apr|May|Jun|Jul|Aug|Sep|Oct|Nov|Dec)) at (\d{1,2}(?::\d{2})? [AP]M)$")]
    public async Task WhenAliceBooksWebsiteAuditOnDateAtTimeThenBobBooksWebsiteAuditOnDateAtTime(string date, string time, string date2, string time2)
    {
        await actors.As("alice");
        actors.Last = await actors.Api.PostSchedules(new { contactName = actors.DisplayName(actors.Current), selectedDate = ApiDate(Date(date)), services = new[] { "Website Audit" }, timeslots = new[] { Slot(time) }, note = actors.Note("alice") });
        await actors.As("bob");
        actors.Last = await actors.Api.PostSchedules(new { contactName = actors.DisplayName(actors.Current), selectedDate = ApiDate(Date(date2)), services = new[] { "Website Audit" }, timeslots = new[] { Slot(time2) }, note = actors.Note("bob") });
    }

    // UC4: the response is 409 SLOT_TAKEN
    [Then(@"^the response is 409 SLOT_TAKEN$")]
    public Task ThenTheResponseIs409SLOTTAKEN()
    {
        Assert.AreEqual(409, actors.Last.Status, actors.Last.Body);
        Assert.AreEqual("SLOT_TAKEN", actors.Last.Code, actors.Last.Body);
        return Task.CompletedTask;
    }

    // UC4: Alice books Website Audit on 15 Jan at 9 AM, then Bob lists the bookings
    [When(@"^Alice books Website Audit on (\d{1,2} (?:Jan|Feb|Mar|Apr|May|Jun|Jul|Aug|Sep|Oct|Nov|Dec)) at (\d{1,2}(?::\d{2})? [AP]M), then Bob lists the bookings$")]
    public async Task WhenAliceBooksWebsiteAuditOnDateAtTimeThenBobListsTheBookings(string date, string time)
    {
        await actors.As("alice");
        actors.Last = await actors.Api.PostSchedules(new { contactName = actors.DisplayName(actors.Current), selectedDate = ApiDate(Date(date)), services = new[] { "Website Audit" }, timeslots = new[] { Slot(time) }, note = actors.Note("alice") });
        await actors.As("bob");
        actors.Last = await actors.Api.GetSchedules();
    }

    // UC4: Alice's booking is not listed
    [Then(@"^Alice's booking is not listed$")]
    public Task ThenAliceSBookingIsNotListed()
    {
        // Written by a person. Step 6 left it pending: no API answer matches "Alice's booking is not listed".
        Assert.AreEqual(200, actors.Last.Status, actors.Last.Body);
        Assert.IsFalse(actors.Last.Items().Any(b => b.GetRawText().Contains(actors.Note("alice"))), "Bob can see Alice's booking: " + actors.Last.Body);
        return Task.CompletedTask;
    }

    // UC5: the owner has a Website Audit window from 10 to 20 Jan
    [Given(@"^the (owner|customer|guest) has a Website Audit window from 10 to (\d{1,2} (?:Jan|Feb|Mar|Apr|May|Jun|Jul|Aug|Sep|Oct|Nov|Dec))$")]
    public async Task GivenActorHasAWebsiteAuditWindowFrom10ToDate(string actor, string date)
    {
        // Written by a person. Step 6 left it pending: set-up that spans several people and calls.
        var to = Date(date);
        await actors.LaunchService();
        await actors.OpenWindow(DayOf(to, 10), to, "9 AM");
    }

    // UC5: the owner adds a Website Audit window from 18 to 25 Jan at 9 AM
    [When(@"^the (owner|customer|guest) adds a Website Audit window from 18 to (\d{1,2} (?:Jan|Feb|Mar|Apr|May|Jun|Jul|Aug|Sep|Oct|Nov|Dec)) at (\d{1,2}(?::\d{2})? [AP]M)$")]
    public async Task WhenActorAddsAWebsiteAuditWindowFrom18ToDateAtTime(string actor, string date, string time)
    {
        await actors.As(actor);
        actors.Last = await actors.Api.PostAvailabilities(new { startDate = ApiDate(DayOf(Date(date), 18)), endDate = ApiDate(Date(date)), services = new[] { "Website Audit" }, timeslots = new[] { Slot(time) } });
    }

    // UC5: the response is 409 DUPLICATE_AVAILABILITY
    [Then(@"^the response is 409 DUPLICATE_AVAILABILITY$")]
    public Task ThenTheResponseIs409DUPLICATEAVAILABILITY()
    {
        Assert.AreEqual(409, actors.Last.Status, actors.Last.Body);
        Assert.AreEqual("DUPLICATE_AVAILABILITY", actors.Last.Code, actors.Last.Body);
        return Task.CompletedTask;
    }

    // UC5: the customer adds a Website Audit window from 21 to 22 Jan at 9 AM
    [When(@"^the (owner|customer|guest) adds a Website Audit window from 21 to (\d{1,2} (?:Jan|Feb|Mar|Apr|May|Jun|Jul|Aug|Sep|Oct|Nov|Dec)) at (\d{1,2}(?::\d{2})? [AP]M)$")]
    public async Task WhenActorAddsAWebsiteAuditWindowFrom21ToDateAtTime(string actor, string date, string time)
    {
        await actors.As(actor);
        actors.Last = await actors.Api.PostAvailabilities(new { startDate = ApiDate(DayOf(Date(date), 21)), endDate = ApiDate(Date(date)), services = new[] { "Website Audit" }, timeslots = new[] { Slot(time) } });
    }

    // UC5: the response is 403
    [Then(@"^the response is 403$")]
    public Task ThenTheResponseIs403()
    {
        Assert.AreEqual(403, actors.Last.Status, actors.Last.Body);
        return Task.CompletedTask;
    }
}
