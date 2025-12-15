using TravelJournal.OfflinePackProcessor.Domain.Entities;

namespace TravelJournal.OfflinePackProcessor.Application.Contracts.Repositories;

public interface IRegionRepository
{
    Task<Region?> GetByIdAsync(string regionId, CancellationToken cancellationToken = default);

    Task UpsertAsync(Region region, CancellationToken cancellationToken = default);
}
