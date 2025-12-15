using TravelJournal.OfflinePackProcessor.Domain.Entities;

namespace TravelJournal.OfflinePackProcessor.Configuration;

public class SeedDataOptions
{
    public IList<Country> Countries { get; init; } = new List<Country>();

    public IList<Region> Regions { get; init; } = new List<Region>();

    public IList<OfflinePack> OfflinePacks { get; init; } = new List<OfflinePack>();
}
