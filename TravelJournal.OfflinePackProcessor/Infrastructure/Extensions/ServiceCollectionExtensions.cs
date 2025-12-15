using Microsoft.Extensions.Options;
using MongoDB.Driver;
using TravelJournal.OfflinePackProcessor.Application.Contracts.Repositories;
using TravelJournal.OfflinePackProcessor.Application.Contracts.Services;
using TravelJournal.OfflinePackProcessor.Application.Services;
using TravelJournal.OfflinePackProcessor.Configuration;
using TravelJournal.OfflinePackProcessor.Infrastructure.Repositories;
using TravelJournal.OfflinePackProcessor.Infrastructure.Seed;

namespace TravelJournal.OfflinePackProcessor.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddOfflinePackServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<MongoOptions>(configuration.GetSection("Mongo"));
        services.AddSingleton<IOptions<SeedDataOptions>>(_ => Options.Create(SeedDataProvider.Build()));

        services.AddSingleton<IMongoClient>(sp =>
        {
            var options = sp.GetRequiredService<IOptions<MongoOptions>>().Value;
            return new MongoClient(options.ConnectionString);
        });

        services.AddSingleton(sp =>
        {
            var mongoOptions = sp.GetRequiredService<IOptions<MongoOptions>>().Value;
            var client = sp.GetRequiredService<IMongoClient>();
            return client.GetDatabase(mongoOptions.DatabaseName);
        });

        services.AddScoped<ICountryRepository, MongoCountryRepository>();
        services.AddScoped<IRegionRepository, MongoRegionRepository>();
        services.AddScoped<IOfflinePackRepository, MongoOfflinePackRepository>();

        services.AddScoped<IOfflinePackService, OfflinePackService>();
        services.AddScoped<DatabaseSeeder>();

        return services;
    }
}
