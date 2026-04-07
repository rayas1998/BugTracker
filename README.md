# BugTracker - Full Stack Assessment

This project is a web-based Bug Management Dashboard built with **Angular** and **.NET Core API**.

## Features
- **Full CRUD operations** for Bug tracking.
- **Support for statuses**: Open, Closed, Work In Progress, Hold, Rejected.
- **Premium UI design** with filtering and statistical overview.
- **Global Error Handling** and **Structured Logging**.
- **DB Connection Pooling** using EF Core.

## Project Structure
- `BugTrackerAPI/`: .NET Core 8 Web API project.
- `BugTrackerUI/`: Angular 17+ Frontend project.

## How to Run

### 1. Database Setup
Ensure you have a SQL Server instance (e.g., `SQLEXPRESS`) running.
The connection string in `BugTrackerAPI/appsettings.json` points to:
`Server=.\\SQLEXPRESS;Database=BugTrackerDb;...`
You can create the database manually or use EF Core migrations:
```bash
# In BugTrackerAPI directory
dotnet ef database update
```
Or run the SQL script found in `BugTrackerAPI/Data/AppDbContext.cs` comments.

### 2. Run Backend
Go to `BugTrackerAPI` folder and run:
```bash
dotnet run
```
The API will be available at `http://localhost:5007`.

### 3. Run Frontend
Go to `BugTrackerUI` folder and run:
```bash
# Install dependencies first if not already done
npm install

# Start the dev server
npm start
```
The UI will be available at `http://localhost:4200`.

## Design Decisions
- **Angular Modules**: Used standard modules for consistency with common enterprise patterns.
- **Custom Pipes**: Implemented `CountByStatusPipe` for dynamic dashboard statistics.
- **Premium Aesthetics**: Used Google's Inter font, Material Icons, and a custom CSS design system with subtle gradients and glassmorphism-inspired effects.
