# API Contract Checklist

Use this checklist before and after dependency upgrades to ensure API behavior stays stable.

## Environment Variables

Set these before running tests:

- `API_BASE_URL` (e.g. `https://localhost:5001`)
- `LEGACY_USERNAME`
- `LEGACY_PASSWORD`
- `COMPANY_EMAIL` (optional)
- `COMPANY_PASSWORD` (optional)

If company credentials are not set, company contract tests are skipped.

## Run Contract Tests

```powershell
dotnet test "GIP.UnitTests\GIP.UnitTests.csproj"
```

## Current Contract Assertions

### Legacy Auth + Users

- `POST /api/Users/authenticate` returns:
  - `id`
  - `username`
  - `token`
- token works for `GET /api/Users`
- `GET /api/Users` returns JSON array

### Company Auth + Me

- `POST /api/Auth/login` (non-2FA account) returns:
  - `message`
  - `userId`
  - `isSuperAdmin`
- `GET /api/Auth/me` returns:
  - `userId`
  - `email`
  - `name`
  - `isSuperAdmin`
  - `twoFactorEnabled`

## Upgrade Safety Process

1. Run `dotnet test` and save result.
2. Upgrade a small package batch.
3. Rebuild and rerun `dotnet test`.
4. If contract test fails, rollback that package batch and inspect.

