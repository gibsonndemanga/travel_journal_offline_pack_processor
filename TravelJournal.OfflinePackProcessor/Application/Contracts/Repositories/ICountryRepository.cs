using TravelJournal.OfflinePackProcessor.Domain.Entities;

namespace TravelJournal.OfflinePackProcessor.Application.Contracts.Repositories;

public interface ICountryRepository
{
    Task<Country?> GetByCodeAsync(string countryCode, CancellationToken cancellationToken = default);

    Task UpsertAsync(Country country, CancellationToken cancellationToken = default);
}
