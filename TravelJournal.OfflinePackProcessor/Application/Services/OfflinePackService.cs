using TravelJournal.OfflinePackProcessor.Application.Contracts.Repositories;
using TravelJournal.OfflinePackProcessor.Application.Contracts.Services;
using TravelJournal.OfflinePackProcessor.Application.Models;

namespace TravelJournal.OfflinePackProcessor.Application.Services;

public class OfflinePackService : IOfflinePackService
{
    private readonly IRegionRepository _regionRepository;
    private readonly IOfflinePackRepository _offlinePackRepository;

    public OfflinePackService(IRegionRepository regionRepository, IOfflinePackRepository offlinePackRepository)
    {
        _regionRepository = regionRepository;
        _offlinePackRepository = offlinePackRepository;
    }

    public async Task<OfflinePackManifestResponse?> GetManifestAsync(string regionId, CancellationToken cancellationToken = default)
    {
        var region = await _regionRepository.GetByIdAsync(regionId, cancellationToken);
        if (region is null)
        {
            return null;
        }

        var packs = await _offlinePackRepository.GetByRegionIdAsync(regionId, cancellationToken);
        var summaries = packs
            .OrderBy(p => p.Tier)
            .Select(p => new OfflinePackSummary
            {
                Tier = p.Tier,
                SizeMb = p.SizeMb,
                Version = p.Version,
                Url = p.DownloadUrl,
                PoiCount = p.PoiCount
            })
            .ToArray();

        return new OfflinePackManifestResponse
        {
            Region = region.Name,
            Packs = summaries
        };
    }
}
