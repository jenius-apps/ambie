using AmbientSounds.Models;
using AmbientSounds.Services;
using CommunityToolkit.Diagnostics;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace AmbientSounds.Repositories;

public class PagesRepository : IPagesRepository
{
    private readonly string _pagesUrl;
    private readonly HttpClient _client;

    public PagesRepository(
        HttpClient httpClient,
        IAppSettings appSettings)
    {
        Guard.IsNotNull(httpClient);
        Guard.IsNotNull(appSettings);
        _client = httpClient;
        _pagesUrl = appSettings.PagesUrl;
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<AssetRow>> GetCataloguePageAsync(CancellationToken ct = default)
    {
        //string url = _pagesUrl + "/catalogue2";
        string url = "https://ambiecataloguestorage.blob.core.windows.net/pages/cataloguepage2.json";
        return await GetAssetRowsAsync(url, ct);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<AssetRow>> GetMeditatePageAsync(CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        string url = _pagesUrl + "/meditate";
        return await GetAssetRowsAsync(url, ct);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<AssetRow>> GetChannelsPageAsync(CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        string url = _pagesUrl + "/channel";
        return await GetAssetRowsAsync(url, ct);
    }

    private async Task<IReadOnlyList<AssetRow>> GetAssetRowsAsync(string url, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();

        try
        {
            using Stream result = await _client.GetStreamAsync(url);
            AssetRow[]? results = await JsonSerializer.DeserializeAsync(result, AmbieJsonSerializerContext.CaseInsensitive.AssetRowArray, ct);
            return results ?? [];
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch
        {
            return [];
        }
    }
}
