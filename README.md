# Movement Unlimited (MU-1)

## Overview

Movement Unlimited is a management application designed to help staff and administrators organize client information, schedule sessions, and generate reports. The system includes role-based authentication to ensure users only access features based on their permissions.

This project was developed as a functional prototype to demonstrate full-stack web development skills, including backend development, database integration, and user authentication.

---

## Features

- PIN-based login system
- Role-based authentication and authorization
- Client information management
- Session scheduling
- Report generation

---

## Technology Stack

- C#
- ASP.NET Core MVC (.NET 9)
- Entity Framework Core
- JavaScript
- SQLite

---

## Requirements

- .NET 9 SDK
- Visual Studio 2022

---

## Setup Instructions

1. Download and unzip the project folder
2. Open the `.sln` file in Visual Studio
3. Restore dependencies (this should happen automatically, or run `dotnet restore`)
4. Run the application using F5 or the HTTPS run button
5. The database will be created automatically on first run (SQLite)

---

## Default Login (Testing Only)

- Username: admin
- Password: 123456

**Important:** Change the default password after first login.

---

## Known Issues / Limitations

- Input validation can be improved
- UI responsiveness needs refinement
- Security hardening is not production-ready
- Error handling is still under development
- Pagination needs work. When switching pages on the sessions table on the client profile, the rows display incorrectly.
- Missing confirmation modals when cancelling and archiving a session.
- Concurrency control has not been implemented, due to unresolved concurrency-related bugs.

---

## Project Status

This is a functional prototype built for learning and demonstration purposes. Future improvements may include enhanced validation, performance optimization, and production-level security features.

---

## Team

MU-1 Development Team  
William Anwar  
Morysh Laganas  
Victoria Ramoso  
Keith Pale  
Shane Milton

---

## Screenshots

### Login Page

![Login](screenshots/login.png)

### Dashboard

![Dashboard](screenshots/dashboard.png)

### Report Page

![Report](screenshots/report.png)

### Help Page

![Help](screenshots/help.png)
