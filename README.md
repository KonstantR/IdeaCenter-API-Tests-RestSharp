# Idea Center API Test Automation

API test automation project for the Idea Center application, developed using C#, RestSharp, and NUnit.

## Technologies

- C#
- .NET 10
- RestSharp
- NUnit
- GitHub Actions

## Project Structure

```text
IdeaCenter.API.Tests/
├── Core/
│   └── ApiClient.cs
├── DTOs/
│   ├── ApiResponseDTO.cs
│   ├── AuthResponseDTO.cs
│   ├── IdeaDTO.cs
│   └── LoginRequestDTO.cs
├── Tests/
│   ├── BaseTest.cs
│   └── IdeaTests.cs
├── IdeaCenter.API.Tests.csproj
└── IdeaCenter.API.Tests.slnx
```

## Automated Tests

The project includes seven API tests:

**Positive scenarios**
- Create an idea successfully.
- Retrieve all ideas and identify the newly created idea.
- Edit the created idea.
- Delete the created idea.

**Negative scenarios**
- Attempt to create an idea without required fields.
- Attempt to edit a non-existing idea.
- Attempt to delete a non-existing idea.

## Configuration

The tests require the following environment variables:

- `IDEACENTER_EMAIL`
- `IDEACENTER_PASSWORD`

These variables contain the credentials used to authenticate against the Idea Center API.


## Running the Tests

Restore dependencies:

```bash
dotnet restore IdeaCenter.API.Tests/IdeaCenter.API.Tests.csproj
```

Run the tests:

```bash
dotnet test IdeaCenter.API.Tests/IdeaCenter.API.Tests.csproj
```

Make sure both environment variables are configured before running the tests.

## API

- Application: http://144.91.123.158:82/
- Swagger: http://144.91.123.158:82/swagger/index.html

## CI/CD

GitHub Actions is configured to automatically restore, build, and run the NUnit API tests on every push to the main branch. The workflow has been successfully executed.
