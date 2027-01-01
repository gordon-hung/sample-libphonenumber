# sample-libphonenumber

[![Ask DeepWiki](https://img.shields.io/badge/Ask-DeepWiki-blue)](https://deepwiki.com/gordon-hung/sample-libphonenumber) [![codecov](https://codecov.io/github/gordon-hung/sample-libphonenumber/graph/badge.svg)](https://codecov.io/github/gordon-hung/sample-libphonenumber) [![Quality gate status](https://sonarcloud.io/api/project_badges/measure?project=gordon-hung_sample-libphonenumber&metric=alert_status)](https://sonarcloud.io/summary/new_code?id=gordon-hung_sample-libphonenumber) [![OSV-Scanner](https://github.com/gordon-hung/sample-libphonenumber/actions/workflows/osv-scanner.yml/badge.svg)](https://github.com/gordon-hung/sample-libphonenumber/actions/workflows/osv-scanner.yml)

**English** | [繁體中文](README.zh-TW.md)

A minimal .NET Web API that validates and formats phone numbers with [`libphonenumber-csharp`](https://github.com/twcclegg/libphonenumber-csharp), the C# port of Google's libphonenumber.

## Endpoint

`GET /phone/Validate?phone={phone}&defaultRegion={region}`

- `phone` - the number to parse, in any common format (`0912345678`, `+886 912 345 678`, ...)
- `defaultRegion` - ISO 3166-1 region used when the number has no country code (default `TW`)

A parsable number returns `200 OK` with the number in the `E164`, `International`, `National` and `RFC3966` formats. An empty or unparsable number returns `400 Bad Request` with an error message.

API documentation is available through OpenAPI + Scalar.

## Project structure

```
sample-libphonenumber/
├─ src/
│  └─ SampleLibPhoneNumber.WebApi/   minimal API (Program.cs)
└─ tests/
   └─ SampleLibPhoneNumber.WebApiTests/
```

- Project file: `src/SampleLibPhoneNumber.WebApi/SampleLibPhoneNumber.WebApi.csproj`
- Target framework: `net11.0`; `Nullable` and `ImplicitUsings` are enabled

## Dependencies

- `libphonenumber-csharp` - parses and formats phone numbers.
- `Microsoft.AspNetCore.OpenApi` - generates the OpenAPI document.
- `Scalar.AspNetCore` - interactive API reference UI for the OpenAPI document.

## Getting started

Prerequisite: [.NET 11 SDK](https://dotnet.microsoft.com/download). From the repository root:

```bash
dotnet restore
dotnet build
dotnet run --project src/SampleLibPhoneNumber.WebApi
```

## Running the tests

```bash
dotnet test
```

The tests in `tests/SampleLibPhoneNumber.WebApiTests` run the API in memory.

## For AI agents

See [AGENTS.md](AGENTS.md) for repository conventions and commands.
