# Solo presentation outline

Target **5 minutes 30 seconds**. Start the API before recording and open the public GitHub repository, the README, and [Swagger UI](http://localhost:5096/swagger) in separate tabs. Use the fictional demo data.

| Time | Show | Talking points |
| --- | --- | --- |
| 0:00–0:35 | GitHub repository and commit history | “I completed this project solo. Campus Directory is a controller-based ASP.NET Core API. I built the API, its database models, and the NSwag documentation in this Git repository.” |
| 0:35–1:20 | README table, then the `Migrations` folder | “Each controller has its own SQLite table and integer primary key. Team Members stores a full name, birthdate, college program, and year in the program. The other tables store hobbies, breakfast foods, and campus clubs. On startup, EF Core applies the initial migration to create the tables and seed the fictional records.” |
| 1:20–2:20 | Team Members GET in Swagger | Execute GET with its ID blank, then with `0`. Both show the first five IDs in order. Enter `6` to show that the sixth seeded record is stored and can be read individually. |
| 2:20–4:40 | Team Members POST, PUT, GET, and DELETE | Create the demo record below and point out the `201` and generated ID. Change the year to `Junior`, send it through PUT with that ID, and read it back. Delete it and repeat GET to show `404`. |
| 4:40–5:30 | Other three controller groups | Expand Hobbies, Breakfast Foods, and Campus Clubs so their four operations are visible. Execute a GET in one of them to show that the same read behavior applies to its separate table. |

Use this request body for POST. For PUT, change `yearInProgram` to `Junior` and use the ID returned by POST in the path.

```json
{
  "fullName": "Morgan Demo",
  "birthdate": "2005-09-14T00:00:00",
  "collegeProgram": "Information Technology",
  "yearInProgram": "Sophomore"
}
```

Submit the public repository URL and the recording link. Check that the recording is at most six minutes and that the instructor can access both links.
