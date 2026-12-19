using AmbientSounds.Models;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace AmbientSounds.Cache;

/// <summary>
/// Cache for page data.
/// </summary>
public interface IPageCache
{
    /// <summary>
    /// Retrieves list of catalogue page data.
    /// </summary>
    /// <returns>List of catalogue rows that define the page.</returns>
    Task<IReadOnlyList<AssetRow>> GetCatalogueRowsAsync(CancellationToken ct = default);

    /// <summary>
    /// Retrieves list of channel page data. 
    /// </summary>
    /// <param name="ct">A cancellation token</param>
    Task<IReadOnlyList<AssetRow>> GetChannelPageRowsAsync(CancellationToken ct = default);

    /// <summary>
    /// Retrieves list of meditate page data.
    /// </summary>
    /// <returns>List of meditate rows that define the page.</returns>
    Task<IReadOnlyList<AssetRow>> GetMeditatePageRowsAsync(CancellationToken ct = default);
}