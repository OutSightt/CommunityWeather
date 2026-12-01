# Core feature: Hazard Incident Reporting

The system exists to keep a community informed during weather events and disasters. Advisories flow from administrators to residents. This feature adds the other direction: residents report hazards they see (a flooded street, a fallen tree, a landslide), and administrators review them. Verified reports then become visible to every signed-in user.

## Flow (works end to end through the UI)
1. A resident logs in and opens **Report incident** (or the button on the Resident dashboard).
2. The resident fills in title, hazard type, severity, location, description and, optionally, coordinates (the **Use my current location** button fills them from the device).
3. The report is saved as **Pending** and linked to the resident's account.
4. The resident can view, edit or delete the report while it is Pending.
5. An administrator opens **Incident reports**, filters by status, opens a report and sets it to **Verified**, **Resolved**, **Rejected** (note required) or back to **Pending**.
6. Verified reports appear on **Verified incidents** for all signed-in users. The reporter sees the status and the administrator's note on their own report.

## Layers
| Layer | Files |
|---|---|
| Database | `Models/IncidentReport.cs`, `Data/AppDbContext.cs` (foreign key `UserId` to `Users`, indexes), `Data/IncidentSchema.cs`, `database/community_weather_pd1.sql` |
| Backend | `Controllers/IncidentsController.cs`, `Controllers/ResidentController.cs`, `Controllers/AdminController.cs`, `Models/ViewModels.cs` (`IncidentFormViewModel`) |
| Frontend | `Views/Incidents/*.cshtml`, `Views/Resident/Index.cshtml`, `Views/Admin/Index.cshtml`, `Views/Shared/_Layout.cshtml` |

## CRUD
| Operation | Action | Who |
|---|---|---|
| Create | `Incidents/Create` | Resident |
| Read | `Incidents/Index`, `Details`, `Community` | Resident (own reports), Administrator (all), any signed-in user (verified only) |
| Update | `Incidents/Edit` (content, while Pending); `Incidents/Review` (status and note) | Resident (own, Pending only); Administrator (review any) |
| Delete | `Incidents/Delete` | Resident (own, Pending only); Administrator (any) |

## Validation and business rules
- Title 5 to 150 characters, location required (max 200), description 15 to 2000 characters.
- Hazard type and severity must come from the lists (checked on the server, not only in the form).
- Latitude must be -90 to 90 and longitude -180 to 180. Enter both or neither.
- A resident may have at most 5 Pending reports at a time.
- Residents can edit or delete only their own reports, and only while Pending. Opening someone else's report returns Access Denied.
- Rejecting a report requires a note. Notes are limited to 500 characters.
- Every form is protected by an anti-forgery token. Only signed-in users reach the controller (`[Authorize]`); creating and editing are Resident only; reviewing is Administrator only.

## Existing database note
`EnsureCreated` does not add tables to a database that already exists. On start, `IncidentSchema.EnsureTable` runs `CREATE TABLE IF NOT EXISTS IncidentReports`, so your current `community_weather_pd1` database gets the new table without being dropped. Your users and content stay as they are.

## Manual test table
| # | Test | Expected | Result |
|---|---|---|---|
| 1 | Visitor opens `/Incidents` | Redirected to Login | |
| 2 | Resident submits a report with a 3-character title | Error: title must be 5 to 150 characters | |
| 3 | Resident submits a valid report | Saved as Pending, shown in My incident reports | |
| 4 | Resident enters latitude only | Error: enter both or neither | |
| 5 | Resident edits the Pending report | Changes saved, success message | |
| 6 | Second resident opens the first resident's report URL | Access Denied | |
| 7 | Resident files a 6th Pending report | Error: 5 reports already waiting | |
| 8 | Administrator rejects a report with no note | Warning, status unchanged | |
| 9 | Administrator verifies the report | Status Verified, appears on Verified incidents | |
| 10 | Resident tries to edit the Verified report | Warning: only Pending can be edited | |
| 11 | Resident dashboard | Shows report counts and latest reports | |
| 12 | Administrator dashboard | Shows pending count linking to the filtered list | |
| 13 | Administrator deletes a report | Report removed | |
| 14 | Administrator opens `/Incidents/Create` | Access Denied | |
