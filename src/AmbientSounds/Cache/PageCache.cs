using AmbientSounds.Models;
using AmbientSounds.Repositories;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace AmbientSounds.Cache;

public class PageCache : IPageCache
{
    private readonly SemaphoreSlim _catalogueRowCacheLock = new(1, 1);
    private readonly List<AssetRow> _catalogueRowsCache = [];
    private readonly SemaphoreSlim _meditatePageCacheLock = new(1, 1);
    private readonly List<AssetRow> _meditatePageRowsCache = [];
    private readonly SemaphoreSlim _channelPageCacheLock = new(1, 1);
    private readonly List<AssetRow> _channelPageRowsCache = [];
    private readonly IPagesRepository _pagesRepository;

    public PageCache(IPagesRepository pagesRepository)
    {
        _pagesRepository = pagesRepository;
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<AssetRow>> GetCatalogueRowsAsync(CancellationToken ct = default)
    {
        await _catalogueRowCacheLock.WaitAsync(ct);
        if (_catalogueRowsCache.Count == 0)
        {
            IReadOnlyList<AssetRow> rowsData = await _pagesRepository.GetCataloguePageAsync(ct);
            _catalogueRowsCache.AddRange(rowsData);
        }

        _ = _catalogueRowCacheLock.Release();
        return _catalogueRowsCache;
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<AssetRow>> GetMeditatePageRowsAsync(CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        await _meditatePageCacheLock.WaitAsync(ct);
        if (_meditatePageRowsCache.Count == 0)
        {
            IReadOnlyList<AssetRow> rowsData = await _pagesRepository.GetMeditatePageAsync(ct);
            _meditatePageRowsCache.AddRange(rowsData);
        }

        _ = _meditatePageCacheLock.Release();
        return _meditatePageRowsCache;
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<AssetRow>> GetChannelPageRowsAsync(CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        await _channelPageCacheLock.WaitAsync(ct);
        if (_channelPageRowsCache.Count == 0)
        {
            IReadOnlyList<AssetRow> rowsData = await _pagesRepository.GetChannelsPageAsync(ct);
            _channelPageRowsCache.AddRange(rowsData);
        }

        _ = _channelPageCacheLock.Release();
        return _channelPageRowsCache;
    }
}
