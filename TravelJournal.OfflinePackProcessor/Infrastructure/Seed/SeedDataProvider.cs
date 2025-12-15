using TravelJournal.OfflinePackProcessor.Configuration;
using TravelJournal.OfflinePackProcessor.Domain.Entities;

namespace TravelJournal.OfflinePackProcessor.Infrastructure.Seed;

public static class SeedDataProvider
{
    public static SeedDataOptions Build()
    {
        var seedData = new SeedDataOptions
        {
            Countries = CountrySeedData.LoadCountries(),
            Regions = BuildRegions(),
            OfflinePacks = BuildOfflinePacks()
        };

        return seedData;
    }

    private static IList<Region> BuildRegions() =>
    [
        new Region
        {
            RegionId = "phuket_th",
            CountryCode = "th",
            Name = "Phuket",
            Bbox = new[] { 7.746, 8.186, 98.239, 98.535 },
            Priority = 1,
            LastGenerated = DateTime.SpecifyKind(new DateTime(2025, 3, 15), DateTimeKind.Utc)
        },
        new Region
        {
            RegionId = "bangkok_th",
            CountryCode = "th",
            Name = "Bangkok",
            Bbox = new[] { 13.542, 13.988, 100.327, 100.987 },
            Priority = 2,
            LastGenerated = DateTime.SpecifyKind(new DateTime(2025, 3, 15), DateTimeKind.Utc)
        },
        new Region
        {
            RegionId = "seoul_kr",
            CountryCode = "kr",
            Name = "Seoul",
            Bbox = new[] { 37.413, 37.715, 126.734, 127.269 },
            Priority = 1,
            LastGenerated = DateTime.SpecifyKind(new DateTime(2025, 3, 15), DateTimeKind.Utc)
        }
    ];

    private static IList<OfflinePack> BuildOfflinePacks() =>
    [
        new OfflinePack
        {
            PackId = "phuket_th_major",
            RegionId = "phuket_th",
            Tier = "major",
            Version = "2025_03",
            PoiCount = 1240,
            SizeMb = 1.8,
            DownloadUrl = "https://download.geofabrik.de/asia/thailand-latest.osm.pbf"
        },
        new OfflinePack
        {
            PackId = "phuket_th_all",
            RegionId = "phuket_th",
            Tier = "all",
            Version = "2025_03",
            PoiCount = 3200,
            SizeMb = 4.9,
            DownloadUrl = "https://download.geofabrik.de/asia/thailand-latest.osm.pbf"
        },
        new OfflinePack
        {
            PackId = "bangkok_th_major",
            RegionId = "bangkok_th",
            Tier = "major",
            Version = "2025_03",
            PoiCount = 6200,
            SizeMb = 6.4,
            DownloadUrl = "https://download.geofabrik.de/asia/thailand-latest.osm.pbf"
        },
        new OfflinePack
        {
            PackId = "bangkok_th_all",
            RegionId = "bangkok_th",
            Tier = "all",
            Version = "2025_03",
            PoiCount = 18100,
            SizeMb = 18.7,
            DownloadUrl = "https://download.geofabrik.de/asia/thailand-latest.osm.pbf"
        },
        new OfflinePack
        {
            PackId = "seoul_kr_major",
            RegionId = "seoul_kr",
            Tier = "major",
            Version = "2025_03",
            PoiCount = 7200,
            SizeMb = 7.1,
            DownloadUrl = "https://download.geofabrik.de/asia/south-korea-latest.osm.pbf"
        },
        new OfflinePack
        {
            PackId = "seoul_kr_all",
            RegionId = "seoul_kr",
            Tier = "all",
            Version = "2025_03",
            PoiCount = 20100,
            SizeMb = 21.4,
            DownloadUrl = "https://download.geofabrik.de/asia/south-korea-latest.osm.pbf"
        }
    ];
}
