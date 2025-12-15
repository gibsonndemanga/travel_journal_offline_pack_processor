using MongoDB.Bson.Serialization.Attributes;

namespace TravelJournal.OfflinePackProcessor.Domain.Entities;

public class Country
{
    [BsonId]
    public string CountryCode { get; set; } = default!;

    public string CountryName { get; set; } = default!;

    public string OsmUrl { get; set; } = default!;

    public DateTime? LastRefresh { get; set; }

    public string? OsmSnapshot { get; set; }
}
