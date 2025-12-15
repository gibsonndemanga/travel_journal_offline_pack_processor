using Microsoft.AspNetCore.Mvc;
using TravelJournal.OfflinePackProcessor.Application.Contracts.Services;

namespace TravelJournal.OfflinePackProcessor.Controllers;

[ApiController]
[Route("offline-packs")]
public class OfflinePacksController : ControllerBase
{
    private readonly IOfflinePackService _offlinePackService;
    private readonly ILogger<OfflinePacksController> _logger;

    public OfflinePacksController(IOfflinePackService offlinePackService, ILogger<OfflinePacksController> logger)
    {
        _offlinePackService = offlinePackService;
        _logger = logger;
    }

    [HttpGet("{regionId}")]
    public async Task<IActionResult> GetManifest(string regionId, CancellationToken cancellationToken)
    {
        var manifest = await _offlinePackService.GetManifestAsync(regionId, cancellationToken);
        if (manifest is null)
        {
            _logger.LogWarning("Requested region {RegionId} not found", regionId);
            return NotFound();
        }

        return Ok(manifest);
    }
}
