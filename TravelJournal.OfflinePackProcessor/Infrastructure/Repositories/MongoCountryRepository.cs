using MongoDB.Driver;
using TravelJournal.OfflinePackProcessor.Application.Contracts.Repositories;
using TravelJournal.OfflinePackProcessor.Domain.Entities;

namespace TravelJournal.OfflinePackProcessor.Infrastructure.Repositories;

public class MongoCountryRepository : ICountryRepository
{
    private readonly IMongoCollection<Country> _countries;

    public MongoCountryRepository(IMongoDatabase database)
    {
        _countries = database.GetCollection<Country>("countries");
    }

    public async Task<Country?> GetByCodeAsync(string countryCode, CancellationToken cancellationToken = default)
    {
        var filter = Builders<Country>.Filter.Eq(c => c.CountryCode, countryCode);
        return await _countries.Find(filter).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task UpsertAsync(Country country, CancellationToken cancellationToken = default)
    {
        var filter = Builders<Country>.Filter.Eq(c => c.CountryCode, country.CountryCode);
        await _countries.ReplaceOneAsync(filter, country, new ReplaceOptions { IsUpsert = true }, cancellationToken);
    }
}
