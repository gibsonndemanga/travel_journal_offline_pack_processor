namespace TravelJournal.OfflinePackProcessor.Application.Models;

public class OfflinePackSummary
{
    public string Tier { get; set; } = default!;

    public double SizeMb { get; set; }

    public string Version { get; set; } = default!;

    public string Url { get; set; } = default!;

    public int PoiCount { get; set; }
}
