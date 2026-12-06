# Community Event Scheduler

A community event planning application for the Congolese (DRC) community in Washington State.

Built by **Francis Sengele** with **ASP.NET Core MVC, C#, Entity Framework Core, and SQL Server**.

## Why I Built This Project

Community members often attend the same weddings, conferences, celebrations, and religious events. When organizers schedule events on the same day in the same area, people may have to choose between them.

I built Community Event Scheduler to give organizers one place to check upcoming events before choosing a date.

The application supports event discovery, date coordination, and community announcements. The long-term goal is to let organizers reserve available dates, pay a reservation fee, and publish their event invitations.

## Current Features

The current implementation includes the following features. Testing and improvements are ongoing.

- Account registration and login with ASP.NET Core Identity.
- Create, view, edit, and delete events.
- Manage event locations and categories.
- Search events by city, date, and category.
- Check for scheduling conflicts when creating an event.
- Display a validation message when a date is already booked in the selected city and state.
- Require login to create events.
- Check event ownership before editing or deleting an event, with administrator access when the Admin role is configured.
- Display event pages with Bootstrap.

## Scheduling Conflict Detection

When an organizer submits a new event, the application checks existing events for a matching calendar date, city, and state.

If a matching event exists, the form displays a message asking the organizer to choose another date or location. The new event is saved only when validation succeeds.

| Existing event | New event request | Result of the conflict check |
|---|---|---|
| Tacoma, WA — December 12 | Tacoma, WA — December 12 | Conflict detected |
| Tacoma, WA — December 12 | Tacoma, WA — December 13 | No matching conflict |
| Tacoma, WA — December 12 | Bellevue, WA — December 12 | No matching conflict |

The current check compares calendar dates, so events at different times on the same day can still conflict.

### Planned Distance-Based Check

A future version will check the distance between event locations. The proposed starting distance is 30 miles, subject to testing and community feedback.

This would help identify conflicts between nearby cities, such as Seattle and Bellevue.

## Application Structure

The project follows the Model-View-Controller pattern.

| Component | Responsibility |
|---|---|
| Models | Represent event information, locations, and categories. |
| Views | Display event lists, forms, and validation messages. |
| EventsController | Handle event requests and coordinate validation and database operations. |
| ApplicationDbContext | Provide access to stored data through Entity Framework Core. |
| SQL Server | Store application data. |
| Identity pages | Provide account registration and login. |

### How Event Creation Works

1. The organizer fills out the event form.
2. ASP.NET Core binds the submitted values to an `Event` object.
3. The controller validates the data and selected location.
4. `HasBookingConflict` queries existing events through `ApplicationDbContext`.
5. If a conflict exists, the controller adds a validation error and returns the form.
6. If validation succeeds, Entity Framework Core saves the event.

## Technical Decisions

### Separate Event, Location, and Category Models

Multiple events can share a location or category. Keeping these records separate allows events to reference existing data and reduces repeated information.

### Server-Side Conflict Validation

The controller checks for conflicts before saving a new event. The result is connected to the event date field so the organizer can see what needs to change.

### Entity Framework Core Migrations

Migrations track database structure changes and help another developer create or update the database when setting up the project.

### ASP.NET Core Identity

Identity provides the account system used for registration and login. Event management also uses the signed-in user's identity to check ownership.

## My Contribution and Learning

I worked on the event models, event management pages, account setup, filtering, and scheduling conflict checks.

Through this project, I practiced:

- Connecting forms, controllers, models, and database operations.
- Using related records for event locations and categories.
- Writing queries to filter events and detect conflicts.
- Returning validation messages to the correct form field.
- Troubleshooting registration errors.
- Using GitHub issues to organize work and Git to track changes.

One problem I investigated was an HTTP 400 error when submitting the registration form. This helped me understand how Razor configuration, Tag Helpers, and form submission work together.

## Technologies

| Technology | Use in the project |
|---|---|
| C# and ASP.NET Core MVC | Application logic and request handling |
| Entity Framework Core | Database queries and migrations |
| SQL Server | Data storage |
| ASP.NET Core Identity | Account registration and login |
| Razor, HTML, and CSS | Forms and page content |
| Bootstrap 5 | Responsive layout and styling |
| JavaScript | Browser interactions |
| Git and GitHub | Version control and issue tracking |

## Getting Started

### Requirements

- Visual Studio with the ASP.NET and web development workload.
- A .NET SDK compatible with the `TargetFramework` in the application’s `.csproj` file.
- SQL Server or SQL Server LocalDB.
- Entity Framework Core tools.

### 1. Clone the Repository

```bash
git clone https://github.com/fsengele/CommunityEventScheduler.git
```

### 2. Open the Solution

Open `CommunityEventScheduler.slnx` in a compatible version of Visual Studio.

Restore the project's NuGet packages and select the web application as the startup project.

### 3. Configure the Database

Check the connection string used by the application and update it for your SQL Server instance.

Use local configuration or User Secrets for private credentials.

### 4. Apply Migrations

In Visual Studio, open **Tools → NuGet Package Manager → Package Manager Console**.

Select the project containing `ApplicationDbContext` and its migrations as the default project, then run:

```powershell
Update-Database
```

### 5. Run the Application

Start the application using its HTTPS profile.

Open the Home, Events, Register, and Login pages to check the local setup.

## Demonstration and Manual Checks

Use the following walkthrough to demonstrate the main feature.

1. Register an account and sign in.
2. Create an event in Tacoma on an available date.
3. Confirm that the event appears in the event list.
4. Try to create a second event in Tacoma on the same date.
5. Check that the form displays a conflict message and keeps the second event from being saved.
6. Change the second event to an available date and submit again.
7. Use the city and date filters to find the saved events.

Also check that required fields display validation messages and that edit and delete permissions behave as expected.

These are manual verification steps. Results should be confirmed against the version being demonstrated.

## Next Steps

- Extend conflict validation to event edits.
- Review how booking status should affect date availability.
- Handle simultaneous reservation requests consistently.
- Add distance-based conflict detection.
- Complete and test the reservation and payment workflow.
- Send reservation confirmation emails.
- Support event invitation and flyer uploads.
- Display event advertisements.
- Continue improving accessibility and test coverage.

## Project Activity

- [Issues](https://github.com/fsengele/CommunityEventScheduler/issues)
- [Pull requests](https://github.com/fsengele/CommunityEventScheduler/pulls)
- [Commit history](https://github.com/fsengele/CommunityEventScheduler/commits/main)

## Author

**Francis Sengele**

Computer Programming student at Clover Park Technical College.

[GitHub Profile](https://github.com/fsengele)
