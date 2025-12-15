# Travel Journal Offline Pack Processor

ASP.NET Core API that surfaces offline POI pack manifests backed by MongoDB metadata. It follows a simple services/repositories structure to keep the responsibilities clear without over-engineering.

## Project layout
- `TravelJournal.OfflinePackProcessor/` — Web API project
  - `Application/` — service interfaces and DTOs for manifest responses
  - `Domain/` — entity definitions for countries, regions, and offline packs
  - `Infrastructure/` — MongoDB repositories, service registration, and seeding utilities
  - `Controllers/` — HTTP endpoints (currently `/offline-packs/{regionId}`)

## Configuration
The API reads MongoDB connection details from `appsettings.json`:
```json
"Mongo": {
  "ConnectionString": "mongodb://localhost:27017",
  "DatabaseName": "offline_pack_metadata"
}
```
Seed data is now generated in code. At startup, the seeder loads the ISO 3166 country catalog from
`Infrastructure/Seed/Data/iso_countries.json`, maps it to Geofabrik extract URLs, and injects a handful of
example regions and offline pack records so `/offline-packs/{regionId}` responds immediately.

## Running locally
1. Ensure MongoDB is reachable at the configured connection string.
2. Restore and build:
   ```bash
   dotnet build
   ```
3. Run the API:
   ```bash
   dotnet run --project TravelJournal.OfflinePackProcessor
   ```
4. Query a manifest (example):
   ```bash
   curl http://localhost:5254/offline-packs/phuket_th
   ```

The startup seeder upserts the configured countries, regions, and offline packs so the manifest endpoint can respond immediately.
