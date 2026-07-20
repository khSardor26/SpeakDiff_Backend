# SpeakDiff API

SpeakDiff is a backend for running AI-assisted mock interviews. It lets a user:

- create and manage companies, positions, mock sessions, and session turns
- start a live interview over WebSocket
- receive AI-generated feedback insights after each turn
- authenticate with ASP.NET Identity, bearer tokens, and optional Google sign-in

This repository contains the .NET API only. The frontend lives in a separate project.

## Tech Stack

- .NET 10 / ASP.NET Core controllers
- ASP.NET Core Identity with bearer tokens
- Entity Framework Core with PostgreSQL
- OData for list endpoints
- OpenAPI + Scalar for API documentation
- Gemini for live interview streaming and post-turn analysis
- Xeption for structured application exceptions

## Architecture

The codebase follows a simple one-way flow:

```text
Controller -> Service -> Broker -> External system
```

### Layers

- `Controllers/` contain thin HTTP endpoints.
- `Services/Foundations/` contain business rules, validation, and CRUD orchestration.
- `Services/Orchestrations/` contain multi-step flows such as the live interview session.
- `Brokers/` wrap external concerns like the database, time, logging, Identity, and Gemini.
- `Middleware/` maps application exceptions to HTTP responses.

### Error Model

The app uses three main exception types:

- `ValidationException` -> HTTP 400
- `NotFoundException` -> HTTP 404
- `ServiceException` -> HTTP 500

Controllers do not use `try/catch`. Errors bubble to global middleware, which turns them into a
consistent JSON response.

## Domain Model

### `ApplicationUser`

Extended ASP.NET Identity user with profile data:

- `firstName`
- `lastName`
- `location`
- `birthdate`
- `gender`
- `linkedIn`
- `gitHub`
- `createdDate`
- `updatedDate`

### `Company`

Represents a target company in the interview catalog:

- `id`
- `name`
- `tier`
- `description`
- `amountOfEmployees`
- `createdDate`
- `updatedDate`
- `positions`

### `Position`

Represents a role under a company:

- `id`
- `companyId`
- `title`
- `level`
- `shortDescription`
- `contextualDescription`
- `estimatedSalary`
- `createdDate`
- `updatedDate`
- `company`

### `MockSession`

Represents one mock interview session:

- `id`
- `userId`
- `company`
- `title`
- `transcript`
- `durationInMinutes`
- `createdDate`
- `updatedDate`
- `turns`

### `SessionTurn`

Represents one question/answer pair inside a session:

- `id`
- `mockSessionId`
- `sortOrder`
- `interviewerQuestion`
- `interviewerTimestamp`
- `userResponse`
- `userTimestamp`
- `feedbackInsightId`
- `feedbackInsight`

### `FeedbackInsight`

Represents the AI feedback generated from a turn:

- `id`
- `sessionTurnId`
- `traitName`
- `score`
- `weakPhraseQuote`
- `refactoredSuggestion`
- `generalFeedback`
- `timestampOffset`
- `createdDate`

## API Surface

### Base URLs

- Local API: `http://localhost:5000`
- OpenAPI: `/openapi/v1.json`
- Scalar UI: `/scalar/v1`

### Authentication

Identity endpoints are mounted at the root by `MapIdentityApi`:

- `POST /register`
- `POST /login`
- `POST /refresh`
- `POST /forgotPassword`
- `POST /resetPassword`
- `GET /manage/info`
- `POST /manage/info`
- `POST /manage/2fa`

Google sign-in is available at:

- `POST /api/auth/google`

Use the returned bearer token for protected requests:

```http
Authorization: Bearer <accessToken>
```

### Domain Controllers

- `GET /api/users`
- `GET /api/users/me`
- `GET /api/users/{id}`
- `PUT /api/users`
- `DELETE /api/users/{id}`

- `GET /api/companies`
- `POST /api/companies`
- `GET /api/companies/{id}`
- `PUT /api/companies`
- `DELETE /api/companies/{id}`

- `GET /api/positions`
- `POST /api/positions`
- `GET /api/positions/{id}`
- `PUT /api/positions`
- `DELETE /api/positions/{id}`

- `GET /api/mocksessions`
- `POST /api/mocksessions`
- `GET /api/mocksessions/{id}`
- `PUT /api/mocksessions`
- `DELETE /api/mocksessions/{id}`

### Live Interview

- `GET /api/session/live`

This endpoint upgrades to WebSocket. It accepts:

- `access_token` in the query string for the WebSocket handshake
- `role` as an optional query parameter
- `company` as an optional query parameter

The live flow is:

1. Create a `MockSession`
2. Connect to Gemini Live
3. Relay audio and transcripts between browser and Gemini
4. Save each `SessionTurn`
5. Queue turn analysis
6. Save a `FeedbackInsight` for the completed turn

`SessionTurn` and `FeedbackInsight` records are created by the live interview flow and the
background analysis worker. They are persisted in the database, but they do not currently have
dedicated controllers in this repo.

## Local Setup

### Prerequisites

- .NET 10 SDK
- PostgreSQL
- Gemini API key
- Optional: Google OAuth client credentials

### Configuration

Edit `SpeakDiff.Api/appsettings.json` or use environment variables for:

- `ConnectionStrings:DefaultConnection`
- `Jwt:Key`
- `Jwt:Issuer`
- `Jwt:Audience`
- `Jwt:ExpiryMinutes`
- `GEMINI_API_KEY`
- `Authentication:Google:ClientId`

### Run the API

```bash
dotnet run --project SpeakDiff.Api
```

The app starts with:

- controllers
- Identity endpoints
- OpenAPI JSON
- Scalar documentation

## Development Notes

- OData is enabled on list endpoints.
- Create operations usually set `createdDate` and `updatedDate` on the server.
- Update operations preserve the original `createdDate`.
- `MockSession.Company` is stored as a GUID reference.
- `SessionTurn.FeedbackInsightId` is filled in after background analysis completes.

## Project Layout

```text
SpeakDiff.Api/
├── Brokers/
├── Controllers/
├── Middleware/
├── Models/
├── Services/
├── Program.cs
└── appsettings.json
```
