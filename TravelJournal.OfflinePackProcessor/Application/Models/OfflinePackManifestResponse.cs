namespace TravelJournal.OfflinePackProcessor.Application.Models;

public class OfflinePackManifestResponse
{
    public string Region { get; set; } = default!;

    public IReadOnlyCollection<OfflinePackSummary> Packs { get; set; } = Array.Empty<OfflinePackSummary>();
}
