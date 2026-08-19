using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Jellyfin.Database.Implementations.Entities.Watchlists;

namespace Jellyfin.Database.Implementations.Interfaces
{
    /// <summary>
    /// Interface for managing watchlists.
    /// </summary>
    public interface IWatchlistManager
    {
        /// <summary>
        /// Gets all watchlists for a specific user.
        /// </summary>
        /// <param name="userId">The user id.</param>
        /// <returns>A list of watchlists.</returns>
        Task<List<Watchlist>> GetWatchlistsForUserAsync(Guid userId);

        /// <summary>
        /// Gets a single watchlist by its ID.
        /// </summary>
        /// <param name="watchlistId">The watchlist id.</param>
        /// <returns>The watchlist.</returns>
        Task<Watchlist?> GetWatchlistAsync(Guid watchlistId);

        /// <summary>
        /// Creates a new watchlist.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <param name="userId">The user id.</param>
        /// <returns>The watchlist.</returns>
        Task<Watchlist> CreateWatchlistAsync(string name, Guid userId);

        /// <summary>
        /// Adds a media item to a watchlist at a specific order.
        /// </summary>
        /// <param name="watchlistId">The watchlist id.</param>
        /// <param name="mediaItemId">The media item id.</param>
        /// <param name="order">The order.</param>
        /// <returns>A task.</returns>
        Task AddItemToWatchlistAsync(Guid watchlistId, Guid mediaItemId, int order);

        /// <summary>
        /// Removes a media item from a watchlist.
        /// </summary>
        /// <param name="watchlistId">The watchlist id.</param>
        /// <param name="mediaItemId">The media item id.</param>
        /// <returns>A task.</returns>
        Task RemoveItemFromWatchlistAsync(Guid watchlistId, Guid mediaItemId);

        /// <summary>
        /// Assigns (copies) an existing watchlist to another user.
        /// </summary>
        /// <param name="originalWatchlistId">The original watchlist id.</param>
        /// <param name="targetUserId">The target user id.</param>
        /// <returns>The watchlist.</returns>
        Task<Watchlist> AssignWatchlistToUserAsync(Guid originalWatchlistId, Guid targetUserId);

        /// <summary>
        /// Checks if a user has completed the watchlist (watched all items).
        /// </summary>
        /// <param name="watchlistId">The watchlist id.</param>
        /// <param name="userId">The user id.</param>
        /// <returns>If finished.</returns>
        Task<bool> IsWatchlistFinishedAsync(Guid watchlistId, Guid userId);
    }
}
