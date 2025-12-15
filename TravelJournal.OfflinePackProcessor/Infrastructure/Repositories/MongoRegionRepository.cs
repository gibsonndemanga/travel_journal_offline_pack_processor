using MongoDB.Driver;
using TravelJournal.OfflinePackProcessor.Application.Contracts.Repositories;
using TravelJournal.OfflinePackProcessor.Domain.Entities;

namespace TravelJournal.OfflinePackProcessor.Infrastructure.Repositories;

public class MongoRegionRepository : IRegionRepository
{
    private readonly IMongoCollection<Region> _regions;

    public MongoRegionRepository(IMongoDatabase database)
    {
        _regions = database.GetCollection<Region>("regions");
    }

    public async Task<Region?> GetByIdAsync(string regionId, CancellationToken cancellationToken = default)
    {
        var filter = Builders<Region>.Filter.Eq(r => r.RegionId, regionId);
        return await _regions.Find(filter).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task UpsertAsync(Region region, CancellationToken cancellationToken = default)
    {
        var filter = Builders<Region>.Filter.Eq(r => r.RegionId, region.RegionId);
        await _regions.ReplaceOneAsync(filter, region, new ReplaceOptions { IsUpsert = true }, cancellationToken);
    }
}
