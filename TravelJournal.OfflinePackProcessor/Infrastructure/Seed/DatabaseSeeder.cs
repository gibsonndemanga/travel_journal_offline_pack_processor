using Microsoft.Extensions.Options;
using TravelJournal.OfflinePackProcessor.Application.Contracts.Repositories;
using TravelJournal.OfflinePackProcessor.Configuration;
using TravelJournal.OfflinePackProcessor.Domain.Entities;

namespace TravelJournal.OfflinePackProcessor.Infrastructure.Seed;

public class DatabaseSeeder
{
    private readonly SeedDataOptions _seedData;
    private readonly ICountryRepository _countryRepository;
    private readonly IRegionRepository _regionRepository;
    private readonly IOfflinePackRepository _offlinePackRepository;
    private readonly ILogger<DatabaseSeeder> _logger;

    public DatabaseSeeder(
        IOptions<SeedDataOptions> seedData,
        ICountryRepository countryRepository,
        IRegionRepository regionRepository,
        IOfflinePackRepository offlinePackRepository,
        ILogger<DatabaseSeeder> logger)
    {
        _seedData = seedData.Value;
        _countryRepository = countryRepository;
        _regionRepository = regionRepository;
        _offlinePackRepository = offlinePackRepository;
        _logger = logger;
    }

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        await SeedCountries(cancellationToken);
        await SeedRegions(cancellationToken);
        await SeedOfflinePacks(cancellationToken);
    }

    private async Task SeedCountries(CancellationToken cancellationToken)
    {
        foreach (var country in _seedData.Countries)
        {
            await _countryRepository.UpsertAsync(country, cancellationToken);
            _logger.LogInformation("Seeded country {CountryCode}", country.CountryCode);
        }
    }

    private async Task SeedRegions(CancellationToken cancellationToken)
    {
        foreach (var region in _seedData.Regions)
        {
            await _regionRepository.UpsertAsync(region, cancellationToken);
            _logger.LogInformation("Seeded region {RegionId}", region.RegionId);
        }
    }

    private async Task SeedOfflinePacks(CancellationToken cancellationToken)
    {
        foreach (var pack in _seedData.OfflinePacks)
        {
            await _offlinePackRepository.UpsertAsync(pack, cancellationToken);
            _logger.LogInformation("Seeded offline pack {PackId}", pack.PackId);
        }
    }
}
