# TailorTrackV

A web-based tailoring shop management system built using **ASP.NET Core MVC**, **Entity Framework Core**, and **SQL Server**.

TailorTrackV is a prototype project designed to help manage tailoring shop operations, including client accounts, appointments, measurement records, and tailoring orders.

## Features

- User registration and login
- Two user roles: Tailor and Client
- Appointment management
- Client profiles
- Measurement records
- Tailoring order management
- Notifications
- Appointment cancellation with reasons

## Technologies Used

- C#
- ASP.NET Core MVC (.NET 8)
- Entity Framework Core
- ASP.NET Core Identity
- Microsoft SQL Server
- HTML, CSS, and JavaScript

## Requirements

Before running the project, make sure you have:

- Visual Studio 2022 or later
- .NET 8 SDK
- SQL Server Express LocalDB
- Git

## Getting Started

### 1. Clone the Repository

Open a terminal and run:

```bash
git clone https://github.com/ash-13-ley/TailorTrackV.git
```

### 2. Open the Project

1. Navigate to the cloned repository.
2. Open `TailorTrackV.sln` in Visual Studio.
3. Wait for NuGet packages to restore.

### 3. Set Up the Database

The project uses SQL Server LocalDB.

The default connection string is configured in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=TailorTrackDB;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=False"
  }
}
```

To create the database:

1. Open **Tools → NuGet Package Manager → Package Manager Console** in Visual Studio.
2. Set `TailorTrackV` as the Default Project.
3. Run:

```powershell
Update-Database
```

This applies the existing Entity Framework Core migrations and creates the database tables.

### 4. Run the Application

1. Set `TailorTrackV` as the startup project.
2. Press **F5** or click the Run button.
3. The application should open in your browser.

## Notes for Testers

- This is a prototype application intended for testing and feedback.
- Each tester will have their own local database.
- Register an account to explore the application.
- The registration page currently provides Tailor and Client account options.
- Please report bugs, unexpected behavior, and suggestions for improvement.

## Project Status

**Prototype / Under Development**

Features and interfaces may change as development continues.
