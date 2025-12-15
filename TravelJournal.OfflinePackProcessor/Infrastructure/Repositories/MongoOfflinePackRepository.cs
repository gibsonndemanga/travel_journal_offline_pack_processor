using MongoDB.Driver;
using TravelJournal.OfflinePackProcessor.Application.Contracts.Repositories;
using TravelJournal.OfflinePackProcessor.Domain.Entities;

namespace TravelJournal.OfflinePackProcessor.Infrastructure.Repositories;

public class MongoOfflinePackRepository : IOfflinePackRepository
{
    private readonly IMongoCollection<OfflinePack> _packs;

    public MongoOfflinePackRepository(IMongoDatabase database)
    {
        _packs = database.GetCollection<OfflinePack>("offline_packs");
    }

    public async Task<IReadOnlyCollection<OfflinePack>> GetByRegionIdAsync(string regionId, CancellationToken cancellationToken = default)
    {
        var filter = Builders<OfflinePack>.Filter.Eq(p => p.RegionId, regionId);
        var cursor = await _packs.FindAsync(filter, cancellationToken: cancellationToken);
        return await cursor.ToListAsync(cancellationToken);
    }

    public async Task UpsertAsync(OfflinePack pack, CancellationToken cancellationToken = default)
    {
        var filter = Builders<OfflinePack>.Filter.Eq(p => p.PackId, pack.PackId);
        await _packs.ReplaceOneAsync(filter, pack, new ReplaceOptions { IsUpsert = true }, cancellationToken);
    }
}
