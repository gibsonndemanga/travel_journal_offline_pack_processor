using MongoDB.Bson.Serialization.Attributes;

namespace TravelJournal.OfflinePackProcessor.Domain.Entities;

public class OfflinePack
{
    [BsonId]
    public string PackId { get; set; } = default!;

    public string RegionId { get; set; } = default!;

    public string Tier { get; set; } = default!;

    public string Version { get; set; } = default!;

    public int PoiCount { get; set; }

    public double SizeMb { get; set; }

    public string DownloadUrl { get; set; } = default!;
}
