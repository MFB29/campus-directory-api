# Campus Directory API

An ASP.NET Core Web API targeting .NET 10 LTS. Entity Framework Core creates the SQLite schema from the C# models. The SQLite database file is created on the first run and persists across restarts. The four tables are independent.

## Run locally

Install the [.NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0), then run these commands from the repository root.

```sh
dotnet restore
dotnet run
```

Open [NSwag Swagger UI](http://localhost:5096/swagger). The OpenAPI document is at [/swagger/v1/swagger.json](http://localhost:5096/swagger/v1/swagger.json). Both are enabled with the default Development launch profile.

The app creates `campus-directory.db` and adds six fictional rows to each table on first run. Each GET returns a maximum of five rows when the ID is omitted or zero. To run with a separate database, override the `ConnectionStrings__CampusDirectory` environment variable with `Data Source=/path/to/demo.db`. The schema is created by EF Core `EnsureCreatedAsync`, so a model change requires a new demo database.

## Tables and routes

| Controller | Base route | Columns |
| --- | --- | --- |
| Team Members | `/api/team-members` | Id, FullName, Birthdate (C# DateTime), CollegeProgram, YearInProgram |
| Hobbies | `/api/hobbies` | Id, Name, Category, HoursPerWeek, IsIndoor |
| Breakfast Foods | `/api/breakfast-foods` | Id, Name, Category, PrepMinutes, IsVegetarian |
| Campus Clubs | `/api/campus-clubs` | Id, Name, Category, MeetingLocation, IsAcceptingMembers |

Each `Id` is a generated integer primary key.

| Request | Result |
| --- | --- |
| `GET {base}` or `GET {base}?id=0` | `200` with up to five rows in ascending primary-key order |
| `GET {base}?id=6` | `200` with one record, or `404` if the ID is missing from the table |
| `POST {base}` | `201` with the created record and a `Location` header |
| `PUT {base}/{id}` | `204` for a successful full update, or `404` if the record is absent |
| `DELETE {base}/{id}` | `204` for a successful deletion, or `404` if the record is absent |

Invalid inputs return `400`. Omit the `id` property from write payloads. For team members, valid values for `yearInProgram` are `Freshman`, `Sophomore`, `Junior`, `Senior`, and `Graduate`. Send `birthdate` as an ISO 8601 date-time, such as `2005-09-14T00:00:00`.

## Verify and present

With the API running against a fresh database, run `python3 scripts/smoke_test.py` from the repository root. It reads the sample rows and creates, updates, and deletes a temporary row in each table. It checks the NSwag UI and OpenAPI operations, and can take a different base URL as its first argument.

[Open the solo recording outline](DEMO.md).
