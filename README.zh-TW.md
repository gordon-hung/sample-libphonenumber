# sample-libphonenumber

[![Ask DeepWiki](https://img.shields.io/badge/Ask-DeepWiki-blue)](https://deepwiki.com/gordon-hung/sample-libphonenumber) [![codecov](https://codecov.io/github/gordon-hung/sample-libphonenumber/graph/badge.svg)](https://codecov.io/github/gordon-hung/sample-libphonenumber) [![Quality gate status](https://sonarcloud.io/api/project_badges/measure?project=gordon-hung_sample-libphonenumber&metric=alert_status)](https://sonarcloud.io/summary/new_code?id=gordon-hung_sample-libphonenumber) [![OSV-Scanner](https://github.com/gordon-hung/sample-libphonenumber/actions/workflows/osv-scanner.yml/badge.svg)](https://github.com/gordon-hung/sample-libphonenumber/actions/workflows/osv-scanner.yml)

[English](README.md) | **繁體中文**

使用 [`libphonenumber-csharp`](https://github.com/twcclegg/libphonenumber-csharp)（Google libphonenumber 的 C# 移植版）驗證與格式化電話號碼的精簡 .NET Web API 範例。

## 端點

`GET /phone/Validate?phone={phone}&defaultRegion={region}`

- `phone`：要解析的號碼，可使用常見格式（`0912345678`、`+886 912 345 678` 等）
- `defaultRegion`：號碼未含國碼時使用的 ISO 3166-1 地區代碼（預設 `TW`）

可解析的號碼會回傳 `200 OK`，並以 `E164`、`International`、`National`、`RFC3966` 格式輸出；空值或無法解析的號碼回傳 `400 Bad Request` 與錯誤訊息。

API 文件透過 OpenAPI + Scalar 提供。

## 專案架構

```
sample-libphonenumber/
├─ src/
│  └─ SampleLibPhoneNumber.WebApi/   Minimal API（Program.cs）
└─ tests/
   └─ SampleLibPhoneNumber.WebApiTests/
```

- 專案檔：`src/SampleLibPhoneNumber.WebApi/SampleLibPhoneNumber.WebApi.csproj`
- 目標框架：`net11.0`；已啟用 `Nullable` 與 `ImplicitUsings`

## 相依套件

- `libphonenumber-csharp`：解析與格式化電話號碼。
- `Microsoft.AspNetCore.OpenApi`：產生 OpenAPI 文件。
- `Scalar.AspNetCore`：提供 OpenAPI 文件的互動式 API 參考介面。

## 快速啟動

需求：[.NET 11 SDK](https://dotnet.microsoft.com/download)。在專案根目錄執行：

```bash
dotnet restore
dotnet build
dotnet run --project src/SampleLibPhoneNumber.WebApi
```

## 執行測試

```bash
dotnet test
```

`tests/SampleLibPhoneNumber.WebApiTests` 的測試在記憶體中執行 API。

## 給 AI agent

儲存庫慣例與指令請見 [AGENTS.md](AGENTS.md)。
