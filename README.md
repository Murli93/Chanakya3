# Chanakya One — Enterprise Integrated Copy

This is a writable copy of the supplied Chanakya3 solution, with the existing Blazor pages, SQL Server integration, OTP sign-in flow, attendance, leave, asset, visitor and approval modules retained.

## UI changes

- Shared navy enterprise sidebar and responsive mobile navigation
- Shared top bar with user context and notifications affordance
- Consistent cards, forms, tables, status badges and primary actions throughout authenticated modules
- Redesigned employee and client OTP sign-in surfaces
- Client Operations workspace for attendance, approvals, reimbursements, bill approval, tasks, reports, notifications and tracking

## Run

1. Open `Chanakya3.sln` in Visual Studio 2022 or newer.
2. Set the database connection string in `Chanakya3/appsettings.json` if the supplied environment differs.
3. Restore NuGet packages and run the `Chanakya3` project.

The UI update is layout- and CSS-based, so existing page routes and backend/database calls remain unchanged.
