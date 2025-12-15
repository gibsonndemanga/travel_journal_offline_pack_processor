using TravelJournal.OfflinePackProcessor.Application.Models;

namespace TravelJournal.OfflinePackProcessor.Application.Contracts.Services;

public interface IOfflinePackService
{
    Task<OfflinePackManifestResponse?> GetManifestAsync(string regionId, CancellationToken cancellationToken = default);
}
