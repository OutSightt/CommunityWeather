# Project Progress Report (draft content)

Paste each part into the official template. Keep every section. Save as `CommunityWeather-Singson-MarkSteven-NonBlockBSIT3-Progress.pdf` and commit it to `docs/`. Every Done or In Progress item needs a commit or pull request link.

## Student and project
Mark Steven Singson, Non-Block BSIT 3. Community Weather Monitoring and Disaster Information System. Repository: <paste link>.

## Part 1: Standard features (Account Feature)
| Feature | Status | Evidence |
|---|---|---|
| Account registration | Done | <commit or PR link: feature/user-registration> |
| Login / Logout | Done | <link: feature/login-logout> |
| Role-based user dashboard | Done | <link: feature/role-based-dashboards> |
| User profile | Done | <link> |

## Part 2: Core feature: Hazard incident reporting
| Subtask | Status | Evidence |
|---|---|---|
| Database: IncidentReports table with foreign key to Users | Done | <PR link: feature/incident-reports-data> |
| Backend: Create, Read, Update, Delete, Review, Community list | Done | <PR link: feature/incident-reports-ui> |
| Frontend: report form, my reports, details, admin review, verified list | Done | <PR link: feature/incident-reports-ui> |
| Dashboard integration (resident and administrator) | Done | <PR link: feature/incident-reports-ui> |
| Release to main | Done | <PR link: develop into main> |

Use the status Done only after you ran each item and the test table in `docs/CORE-FEATURE.md` passes. If something fails, mark it In Progress and list it under outstanding issues.

## Branches and pull requests
| Branch | Into | PR link |
|---|---|---|
| feature/incident-reports-data | develop | <link> |
| feature/incident-reports-ui | develop | <link> |
| develop | main | <link> |

## Remaining tasks
- Notify administrators by email when a High severity report arrives
- Show verified incidents as pins on the evacuation map
- Photo attachments on reports
- Automated tests for the incident rules and role access
- Email verification and password reset

## Outstanding issues
- Verified incidents are not yet shown on the map.
- Reports have no photo attachment.
- The 5-pending-reports limit is per resident and is not configurable.
- <Add any bug you find while testing.>

## Test accounts
| Role | Email | Password |
|---|---|---|
| Administrator | admin@community.local | Admin#2026Demo |
| Resident | <the resident you registered> | <its password> |
