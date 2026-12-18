# RukuServiceApi.AcceptanceTests

The **API checks** from the Ruku Bookings use-case flow, run as Reqnroll scenarios in C#: each one calls the API the way a person would (the owner signed in, a customer registered, a guest anonymous) and checks what it answers. The UI journeys for the same use cases are in `../../ruku-bookings-e2e` (TypeScript).

| Path | Where it comes from |
|---|---|
| `Features/booking-api.feature` | Generated from the use case's **API checks** (QA pipeline step 4) |
| `Support/RukuApi.cs` | Generated API client: one method per endpoint the use cases use, each citing its controller line (step 6, from the API map) |
| `Steps/BookingApiSteps.cs` | Generated (step 5) and wired to the client (step 6): 18 bodies generated, 6 written by a person, each marked with why |
| `Support/ApiActors.cs`, `ApiText.cs`, `ApiFlows.cs`, `ApiData.cs`, `ApiSettings.cs` | Written once per app: a client per person, the doc's wording → API formats, shared set-up, cleanup, settings |

## Run

These checks create and delete data, so they only run against a **local** API (`API_URL` must be localhost).

```bash
docker compose -f docker-compose.local.yml up -d         # from RukuApiService/
cp RukuServiceApi.AcceptanceTests/local.runsettings.example RukuServiceApi.AcceptanceTests/local.runsettings
# fill in OWNER_EMAIL / OWNER_PASSWORD: the owner login your local API seeds (ADMIN_EMAIL / ADMIN_UID)
dotnet test RukuServiceApi.AcceptanceTests --settings RukuServiceApi.AcceptanceTests/local.runsettings
```

They aren't part of CI yet: CI runs the unit and integration test projects by name.

## Current result

8 of 10 pass. The two failures are known and left open on purpose:

- **UC2 API 1** (a customer moves their booking → 200) gets **500**: the reschedule bug, reproduced without the UI.
- **UC5 API 2** (a customer adds a window → 403) gets **201**: the use-case flow's documented conflict. The access matrix says only owners manage availability, but any signed-in user can. It passes or gets rewritten once that's decided.
