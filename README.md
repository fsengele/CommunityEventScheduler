
# Community Event Scheduler

Community Event Scheduler is a web application designed to help the Congolese (DRC) community in Washington State organize events and avoid scheduling conflicts.

The application provides a central platform where community members can explore upcoming events and organizers can reserve event dates.

## Project Overview

Community members often attend the same weddings, conferences, religious events, celebrations, and community meetings.

When different events are organized on the same date and in the same area, community members may have difficulty attending them.

Community Event Scheduler helps organizers coordinate their events by checking existing reservations before accepting a new event.

The application focuses on event planning and date reservations, not ticket sales.

## Main Features

- User registration and login.
- Create, view, edit, and delete events.
- Location and event category management.
- Search and filter events by city, date, and category.
- Automatic scheduling conflict detection when creating events.
- Event ownership and access control.
- Administrator booking management.
- Database-driven reservation payment plans.
- Booking and payment status management.
- Responsive user interface.

## Scheduling Conflict Detection

Scheduling conflict detection is the main feature of Community Event Scheduler.

Before saving a new event, the application checks the database for existing events with the same:

- Date
- City
- State

If a conflict is detected, the application displays a validation message asking the organizer to select another date or location.

If no conflict is detected and all validation succeeds, the reservation is saved in the database.

### Booking Conflict Algorithm

The following diagram shows how the application checks for scheduling conflicts before saving a reservation.

<!-- INSERT BOOKING CONFLICT ALGORITHM IMAGE HERE -->

### Conflict Detection Examples

| Existing Event | New Event | Result |
|---|---|---|
| Tacoma, WA - December 12 | Tacoma, WA - December 12 | Conflict detected |
| Tacoma, WA - December 12 | Tacoma, WA - December 13 | No matching conflict |
| Tacoma, WA - December 12 | Bellevue, WA - December 12 | No matching conflict |

The current algorithm compares Events at different times on the same date can still conflict.
<img width="934" height="1896" alt="mermaid-diagram" src="https://github.com/user-attachments/assets/a80770ef-2b13-4b2d-834d-34f5edc61679" />

## Reservation Process

Organizers can reserve an event date by following these steps:

1. Register or log in.
2. Open the event creation page.
3. Enter the event information.
4. Select a date and location.
5. Select an event category.
6. Select a reservation payment plan.
7. Submit the reservation.

The application validates the information and checks for scheduling conflicts.

New reservations are saved with a Pending booking status and an Unpaid payment status.

Online payment processing and email confirmation are still under development.

## Technologies Used

| Technology | Purpose |
|---|---|
| C# | Application logic |
| ASP.NET Core MVC | Web application development |
| Entity Framework Core | Database operations |
| SQL Server | Data storage |
| ASP.NET Core Identity | Authentication and authorization |
| Razor | Dynamic web pages |
| HTML and CSS | Page structure and styling |
| Bootstrap 5 | Responsive design |
| JavaScript | User interactions |
| Git and GitHub | Version control |

## Application Architecture

The application follows the Model-View-Controller (MVC) architecture.

| Component | Responsibility |
|---|---|
| Models | Represent application data and database entities. |
| Views | Display information and forms to users. |
| Controllers | Handle requests, validation, and application logic. |
| ApplicationDbContext | Provides access to the database through Entity Framework Core. |
| SQL Server | Stores application data. |
| ASP.NET Core Identity | Manages user accounts and access control. |

## Object-Oriented Programming

The application uses the following OOP principles:

| Principle | Implementation |
|---|---|
| Inheritance | EventsController inherits from the Controller class. |
| Encapsulation | Private fields and methods protect internal application logic. |
| Abstraction | Entity Framework Core simplifies database operations. |
| Polymorphism | ApplicationDbContext overrides the OnModelCreating method. |

## Design Patterns

### Model-View-Controller (MVC)

Separates application data, user interface, and request handling.

### Dependency Injection

Provides ApplicationDbContext to controllers through their constructors.

This allows controllers to access the database without creating their own database context.

## Database Design

The main application entities are:

| Entity | Description |
|---|---|
| Event | Stores event and reservation information. |
| Location | Stores cities and states. |
| EventCategory | Stores event categories. |
| PaymentPlan | Stores reservation plans and prices. |

The database uses primary keys, foreign keys, and relationships to connect these entities.

Entity Framework Core migrations are used to create and update the database structure.

## Authentication and Authorization

ASP.NET Core Identity provides user registration and login.

Registered users can create events and manage their own events.

Administrators have access to booking management when the Admin role is configured.

## Getting Started

### Prerequisites

Before running the application, make sure the following tools are installed:

- Visual Studio with ASP.NET and web development tools.
- A compatible .NET SDK.
- SQL Server or SQL Server LocalDB.
- Entity Framework Core tools.
- Git.

### 1. Clone the Repository

Open the GitHub repository:

https://github.com/fsengele/CommunityEventScheduler

Click the Code button and copy the repository URL.

In Visual Studio:

1. Select Clone a repository.
2. Paste the repository URL.
3. Select a local folder.
4. Click Clone.

Visual Studio Code users can also clone the repository using Git: Clone.

### 2. Open the Project

Open the following solution in Visual Studio:

`CommunityEventScheduler.slnx`

Restore the NuGet packages and select the web application as the startup project.

### 3. Configure the Database

Open `appsettings.json` and configure the connection string for your SQL Server instance.

Use local configuration or User Secrets for private database credentials.

### 4. Apply Database Migrations

In Visual Studio, open:

Tools > NuGet Package Manager > Package Manager Console

Select the project containing ApplicationDbContext and run:

```powershell
Update-Database
```

Make sure the database contains locations, event categories, and active payment plans before creating reservations.

### 5. Run the Application

Start the application in Visual Studio using the HTTPS profile.

The application will open in your web browser.

## Using the Application

### Explore Events

Visitors can browse upcoming events and filter them by city, date, and category without creating an account.

### Create a Reservation

Registered users can create events, select locations and categories, and choose reservation payment plans.

The application checks for scheduling conflicts before saving a new reservation.

### Manage Events

Event organizers can view, edit, and delete their own events.

### Booking Management

Authorized administrators can review, approve, reject, and cancel reservations according to their booking status.

## Current Limitations

- Conflict detection currently checks new reservations.
- Rejected and cancelled reservations may still block dates.
- Distance between cities is not yet included in conflict detection.
- Simultaneous reservation requests require additional handling.
- Online payment processing is not yet completed.
- Reservation confirmation emails are not yet available.

## Future Improvements

- Check date availability before submitting a reservation.
- Extend conflict detection to event editing.
- Improve booking status and date availability rules.
- Restrict location and category management to administrators.
- Prevent duplicate locations and categories.
- Add distance-based conflict detection, with an initial proposed distance of 30 miles.
- Complete online payment integration.
- Send reservation confirmation emails.
- Support event invitation and flyer uploads.
- Display community event advertisements.
- Improve automated testing and accessibility.

## Development and Project Management

The project uses Git and GitHub for version control, issue tracking, and pull requests.

Development is managed using Visual Studio and Visual Studio Code.

- [Issues](https://github.com/fsengele/CommunityEventScheduler/issues)
- [Pull Requests](https://github.com/fsengele/CommunityEventScheduler/pulls)
- [Commit History](https://github.com/fsengele/CommunityEventScheduler/commits/main)

## Author

**Francis Sengele**

Computer Programming Student  
Clover Park Technical College  
Washington State, USA

[GitHub Profile](https://github.com/fsengele)
