# Student Planner

## Overview

Student Planner is a web-based academic management application built with ASP.NET Blazor. The application helps students organize their academic activities by managing courses, assignments, tasks, events, and personal notes in a centralized platform.

The goal of the application is to improve productivity, organization, and time management for students.

---

## Features

### Course Management

* Create courses
* Edit course information
* Delete courses
* View all registered courses

### Assignment Management

* Create assignments
* Edit assignments
* Delete assignments
* Track assignment deadlines

### Task Management

* Create tasks
* Mark tasks as completed
* Edit existing tasks
* Delete tasks

### Event Management

* Schedule academic events
* Edit event details
* Delete events
* Organize upcoming activities

### Notes Management

* Create personal notes
* Edit notes
* Delete notes
* Search through notes

### User Interface

* Responsive design
* Mobile-friendly layout
* Sidebar navigation
* Dashboard overview
* Modern Bootstrap styling

---

## Technologies Used

* ASP.NET Core Blazor Server
* C#
* Entity Framework Core
* SQLite
* Bootstrap 5
* HTML5
* CSS3

---

## Project Requirements Met

* Blazor Web Application
* CRUD Functionality
* Database Integration
* Responsive Design
* User-Friendly Navigation
* Accessibility Considerations
* GitHub Source Control
* Trello Project Management
* Cloud Deployment Ready

---

## Installation

### Clone Repository

```bash
git clone https://github.com/qwes3d/studentplanner.git
```

### Navigate to Project

```bash
cd StudentPlanner
```

### Restore Packages

```bash
dotnet restore
```

### Apply Database Migrations

```bash
dotnet ef database update
```

### Run Application

```bash
dotnet run
```

Open the browser and navigate to:

```text
http://localhost:5000
```

or the URL displayed in the terminal.

---

## Database

The application uses SQLite for data storage.

Database file:

```text
studentplanner.db
```

Entity Framework Core handles database migrations and updates.

---

## Project Structure

```text
Components/
│
├── Pages/
│   ├── Courses.razor
│   ├── Assignments.razor
│   ├── Tasks.razor
│   ├── Events.razor
│   ├── Notes.razor
│   └── About.razor
│
├── Layout/
│   ├── MainLayout.razor
│   └── NavMenu.razor
│
Data/
Models/
Services/
```

---

## Future Improvements

* Full authentication and authorization
* Notifications and reminders
* Calendar integration
* File uploads
* Cloud database support
* Student collaboration features

---

## Authors

Developed as part of a software engineering project using ASP.NET Blazor and Entity Framework Core.

---

## License

This project is for educational purposes.
