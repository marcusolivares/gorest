# GoRest API Test Framework

Automated API test suite targeting the [GoRest](https://gorest.co.in) public REST API. Built with .NET 8, xUnit, and Bogus for test data generation.

---

## Prerequisites

| Requirement | Version |
|---|---|
| [.NET SDK](https://dotnet.microsoft.com/download) | 8.0 or later |
| GoRest Bearer token | Free — see below |

### Obtaining a GoRest Bearer Token

1. Visit [https://gorest.co.in](https://gorest.co.in) and log in with a GitHub, Google, or Microsoft account.
2. Navigate to your account page and copy the access token.

---

## Setup

### 1. Clone the repository

```bash
git clone <repository-url>
cd api
```

### 2. Set the Bearer token as an environment variable

The token must be available to the test runner as `MY_APP_TOKEN`.

**PowerShell**
```powershell
$env:MY_APP_TOKEN = "<your-token>"
```

**bash / zsh**
```bash
export MY_APP_TOKEN="<your-token>"
```

> The variable must be set in the same shell session (or system environment) before running the tests. The suite will throw an `InvalidOperationException` at startup if it is missing.

### 3. Restore dependencies

```bash
dotnet restore
```

---

## Running the Tests

```bash
dotnet test
```

To see live console output (HTTP request/response logs):

```bash
dotnet test --logger "console;verbosity=detailed"
```

To run from Visual Studio or VS Code, use the built-in Test Explorer. Ensure the `MY_APP_TOKEN` environment variable is set in your IDE's launch environment.

---

## Project Structure

```
api/
├── Core/
│   ├── ApiClient.cs          # HTTP client wrapper (GET, POST, PATCH, DELETE)
│   └── SessionManager.cs     # Bearer token lifecycle management
├── Models/
│   └── GoRestModels.cs       # Request and response record types
├── Scenarios/
│   ├── Steps/
│   │   └── GoRestSteps.cs    # Reusable step methods (arrange/act layer)
│   └── GoRestScenariosTests.cs  # xUnit test class
└── ApiFramework.csproj
```

---

## Test Design

### Architecture

The suite follows a layered pattern:

- **`ApiClient`** — thin wrapper around `HttpClient` that serializes/deserializes JSON, applies the Bearer token, and logs each request/response to the console.
- **`SessionManager`** — holds the token and its expiry. For this suite the token lifetime is set to 24 hours.
- **`GoRestSteps`** — reusable step methods that compose `ApiClient` calls with Bogus-generated test data. These are the building blocks for test scenarios.
- **`GoRestScenariosTests`** — the xUnit test class. Shares state across tests via `IClassFixture<GoRestTestContext>`.

### Shared Context (`IClassFixture`)

All six tests share a single `GoRestTestContext` instance. The context stores the `UserId`, `PostId`, `PostTitle`, and `PostBody` created during earlier tests so subsequent tests can reference them without repeating setup calls.

> **Important:** xUnit does not guarantee the execution order of `[Fact]` tests. The tests are prefixed `One_` through `Six_` to communicate their intended order, and they are designed to be run as a full suite rather than in isolation for the purpose of this assessment. Running a single test (e.g., `Five_DeleteBlogPost`) without first running the preceding tests will result in a failure because the shared state (`PostId`, `UserId`) will be zero/empty.

### Test Data

User and post data are generated at runtime using the **Bogus** library — each test run uses a unique name, email address, and lorem-ipsum content. This prevents collisions between runs and avoids hardcoded fixture data.

### Assumptions

- The GoRest API is available and accessible from the machine running the tests (internet connection required).
- The provided Bearer token belongs to an active GoRest account with write permissions.
- Tests are executed as a complete suite in the declared order (xUnit alphabetical/declaration order). Partial runs are not supported without additional setup.
- The API enforces unique email addresses per user; Bogus-generated emails are treated as sufficiently unique for sequential runs.
