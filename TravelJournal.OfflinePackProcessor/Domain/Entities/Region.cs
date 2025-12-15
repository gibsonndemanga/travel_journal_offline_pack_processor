using MongoDB.Bson.Serialization.Attributes;

namespace TravelJournal.OfflinePackProcessor.Domain.Entities;

public class Region
{
    [BsonId]
    public string RegionId { get; set; } = default!;

    public string CountryCode { get; set; } = default!;

    public string Name { get; set; } = default!;

    public double[] Bbox { get; set; } = Array.Empty<double>();

    public int Priority { get; set; }

    public DateTime? LastGenerated { get; set; }
}
