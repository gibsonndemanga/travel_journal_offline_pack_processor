using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using TravelJournal.OfflinePackProcessor.Domain.Entities;

namespace TravelJournal.OfflinePackProcessor.Infrastructure.Seed;

public static class CountrySeedData
{
    private const string CountryDataFile = "Infrastructure/Seed/Data/iso_countries.json";

    public static IList<Country> LoadCountries()
    {
        var filePath = Path.Combine(AppContext.BaseDirectory, CountryDataFile);
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"Seed country data file not found at {filePath}");
        }

        var json = File.ReadAllText(filePath);
        var sources = JsonSerializer.Deserialize<List<CountrySource>>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        }) ?? new List<CountrySource>();

        var snapshot = DateTime.UtcNow.ToString("yyyy-MM", CultureInfo.InvariantCulture);
        var lastRefresh = DateTime.UtcNow.Date;

        var countries = new List<Country>(sources.Count);
        foreach (var source in sources)
        {
            var osmUrl = BuildOsmUrl(source);
            if (string.IsNullOrWhiteSpace(osmUrl))
            {
                continue;
            }

            countries.Add(new Country
            {
                CountryCode = source.Alpha2.ToLowerInvariant(),
                CountryName = source.Name,
                OsmUrl = osmUrl,
                LastRefresh = lastRefresh,
                OsmSnapshot = snapshot
            });
        }

        return countries;
    }

    private static string? BuildOsmUrl(CountrySource source)
    {
        var continent = MapContinent(source.Region, source.SubRegion);
        if (continent is null)
        {
            return null;
        }

        var slug = ToSlug(source.Name);
        if (string.IsNullOrWhiteSpace(slug))
        {
            return null;
        }

        return $"https://download.geofabrik.de/{continent}/{slug}-latest.osm.pbf";
    }

    private static string? MapContinent(string? region, string? subRegion)
    {
        if (string.IsNullOrWhiteSpace(region))
        {
            return null;
        }

        return region.ToLowerInvariant() switch
        {
            "africa" => "africa",
            "antarctic" => "antarctica",
            "asia" => "asia",
            "europe" => "europe",
            "oceania" => "australia-oceania",
            "americas" => MapAmericas(subRegion),
            _ => null
        };
    }

    private static string? MapAmericas(string? subRegion)
    {
        if (string.IsNullOrWhiteSpace(subRegion))
        {
            return null;
        }

        return subRegion.ToLowerInvariant() switch
        {
            "south america" => "south-america",
            "central america" => "central-america",
            "caribbean" => "central-america",
            _ => "north-america"
        };
    }

    private static string ToSlug(string value)
    {
        var normalized = value.Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder();

        foreach (var c in normalized)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark)
            {
                continue;
            }

            if (char.IsLetterOrDigit(c))
            {
                builder.Append(char.ToLowerInvariant(c));
            }
            else if (c == ' ' || c == '_' || c == '-' || c == '/')
            {
                builder.Append('-');
            }
        }

        var slug = builder.ToString();
        while (slug.Contains("--", StringComparison.Ordinal))
        {
            slug = slug.Replace("--", "-", StringComparison.Ordinal);
        }

        return slug.Trim('-');
    }

    private sealed class CountrySource
    {
        [JsonPropertyName("name")]
        public string Name { get; init; } = string.Empty;

        [JsonPropertyName("alpha-2")]
        public string Alpha2 { get; init; } = string.Empty;

        [JsonPropertyName("region")]
        public string Region { get; init; } = string.Empty;

        [JsonPropertyName("sub-region")]
        public string SubRegion { get; init; } = string.Empty;
    }
}
