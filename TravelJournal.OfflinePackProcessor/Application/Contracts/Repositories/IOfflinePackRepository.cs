using TravelJournal.OfflinePackProcessor.Domain.Entities;

namespace TravelJournal.OfflinePackProcessor.Application.Contracts.Repositories;

public interface IOfflinePackRepository
{
    Task<IReadOnlyCollection<OfflinePack>> GetByRegionIdAsync(string regionId, CancellationToken cancellationToken = default);

    Task UpsertAsync(OfflinePack pack, CancellationToken cancellationToken = default);
}
