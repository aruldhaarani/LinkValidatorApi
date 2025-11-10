# Link Validator API

A .NET Core Web API that validates URLs and tracks their status.

## Features

- Add URLs for validation
- Validate links asynchronously
- Track link status (valid/broken)
- Get list of broken links with failure reasons

## API Endpoints

### POST /api/links
Add new URLs for validation
```json
{
    "urls": ["https://example.com", "https://test.com"]
}
```

### POST /api/links/validate
Trigger validation of all stored links

### GET /api/links/broken
Get list of broken links with their status

## Configuration

MongoDB connection settings in `appsettings.json`:
```json
{
  "MongoSettings": {
    "ConnectionString": "your_connection_string",
    "DatabaseName": "your_database"
  }
}
```

## Running Locally

```bash
dotnet restore
dotnet build
dotnet run
```

The API will be available at `https://localhost:5001` or `http://localhost:5000`