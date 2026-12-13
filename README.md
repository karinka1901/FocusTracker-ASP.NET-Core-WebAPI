# FocusTracker

**A personal learning project exploring backend development through a gamified productivity application.**

![C# Backend](https://img.shields.io/badge/C%23-Backend-512BD4?style=for-the-badge&logo=csharp&logoColor=white)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-Web_API-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL_Server-Database-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)
![Status](https://img.shields.io/badge/Status-In_Development-orange?style=for-the-badge)

## Overview

FocusTracker is a gamified productivity application that combines task management and focus sessions with a cozy virtual environment.

Users earn **Focus Minutes** during each completed focus session, which can be spent purchasing blueprints for furniture and decorations. A small companion works on constructing these items while the user completes focus sessions, gradually turning an empty room into a personalised space.

> **Project status:** Backend development in progress. React + TypeScript frontend planned.

## Features

### Authentication and User Management

- User registration and login.
- JWT-based authentication.
- Role-based authorisation.
- Individual user data and progress tracking.

### Task Management

- Create, view, update and delete tasks.
- Track task status and completion.
- Associate tasks with focus sessions.

### Focus Sessions

- Start and end focus sessions.
- Track planned and actual focus duration.
- Associate sessions with tasks.
- Prevent multiple active sessions for the same user.
- Track session completion status.

### Progress and Rewards

- Focus Minutes currency system.
- Track current spendable balance.
- Track lifetime earned Focus Minutes.
- Reward system for completed focus sessions (planned).

### Blueprint and Construction System (In Development)

- Browse available blueprints.
- Purchase blueprints using Focus Minutes.
- Maintain an inventory of owned blueprints.
- Assign a blueprint to an active construction project.
- Track construction progress across focus sessions.
- Allow one active construction project per user.
- Introduce damaged construction when sessions are abandoned.
- Place completed items in the virtual room.

### Virtual Room (Planned)

- Customisable room environment.
- Place and arrange completed furniture and decorations.
- Animal companion with interactive animations.
- Visual construction progress and environmental changes.

## Technology Stack

### Backend

![C#](https://img.shields.io/badge/C%23-512BD4?style=flat-square&logo=csharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![Entity Framework Core](https://img.shields.io/badge/Entity_Framework_Core-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?style=flat-square&logo=microsoftsqlserver&logoColor=white)
![AutoMapper](https://img.shields.io/badge/AutoMapper-BE4BDB?style=flat-square)
![JWT](https://img.shields.io/badge/JWT-000000?style=flat-square&logo=jsonwebtokens&logoColor=white)

### Frontend (Planned)

![React](https://img.shields.io/badge/React-61DAFB?style=flat-square&logo=react&logoColor=black)
![TypeScript](https://img.shields.io/badge/TypeScript-3178C6?style=flat-square&logo=typescript&logoColor=white)

## Architecture

The backend follows a layered architecture, separating API endpoints, application logic, domain models and shared components.

| Project | Responsibility |
|---|---|
| `FocusTracker.Api` | Controllers, HTTP endpoints and application configuration |
| `FocusTracker.Application` | Services, interfaces, DTOs and application logic |
| `FocusTracker.Domain` | Entities, database context and domain models |
| `FocusTracker.Common` | Shared results, errors and constants |
