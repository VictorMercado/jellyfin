using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Jellyfin.Database.Implementations.Entities;
using Jellyfin.Database.Implementations.Entities.Watchlists;
using Jellyfin.Database.Implementations.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Jellyfin.Database.Implementations.Services
{
    /// <summary>
    /// Manager for handling watchlist operations.
    /// </summary>
    public class WatchlistManager : IWatchlistManager
    {
        private readonly IDbContextFactory<JellyfinDbContext> _dbContextFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="WatchlistManager"/> class.
        /// </summary>
        /// <param name="dbContextFactory">The db context factory.</param>
        public WatchlistManager(IDbContextFactory<JellyfinDbContext> dbContextFactory)
        {
            _dbContextFactory = dbContextFactory;
        }

        /// <inheritdoc />
        public async Task<List<Watchlist>> GetWatchlistsForUserAsync(Guid userId)
        {
            await using var dbContext = await _dbContextFactory.CreateDbContextAsync().ConfigureAwait(false);
            return await dbContext.Watchlists
                .Include(w => w.Items)
                .Where(w => w.UserId.Equals(userId))
                .ToListAsync()
                .ConfigureAwait(false);
        }

        /// <inheritdoc />
        public async Task<Watchlist?> GetWatchlistAsync(Guid watchlistId)
        {
            await using var dbContext = await _dbContextFactory.CreateDbContextAsync().ConfigureAwait(false);
            return await dbContext.Watchlists
                .Include(w => w.Items)
                .FirstOrDefaultAsync(w => w.Id.Equals(watchlistId))
                .ConfigureAwait(false);
        }

        /// <inheritdoc />
        public async Task<Watchlist> CreateWatchlistAsync(string name, Guid userId)
        {
            await using var dbContext = await _dbContextFactory.CreateDbContextAsync().ConfigureAwait(false);

            var watchlist = new Watchlist(name, userId);

            dbContext.Watchlists.Add(watchlist);
            await dbContext.SaveChangesAsync().ConfigureAwait(false);

            return watchlist;
        }

        /// <inheritdoc />
        public async Task AddItemToWatchlistAsync(Guid watchlistId, Guid mediaItemId, int order)
        {
            await using var dbContext = await _dbContextFactory.CreateDbContextAsync().ConfigureAwait(false);

            var watchlist = await dbContext.Watchlists.FindAsync(watchlistId).ConfigureAwait(false);
            if (watchlist == null)
            {
                throw new ArgumentException("Watchlist not found", nameof(watchlistId));
            }

            var item = new WatchlistItem(watchlistId, mediaItemId, order);
            dbContext.WatchlistItems.Add(item);

            await dbContext.SaveChangesAsync().ConfigureAwait(false);
        }

        /// <inheritdoc />
        public async Task RemoveItemFromWatchlistAsync(Guid watchlistId, Guid mediaItemId)
        {
            await using var dbContext = await _dbContextFactory.CreateDbContextAsync().ConfigureAwait(false);

            var item = await dbContext.WatchlistItems
                .FirstOrDefaultAsync(i => i.WatchlistId.Equals(watchlistId) && i.MediaItemId.Equals(mediaItemId))
                .ConfigureAwait(false);

            if (item != null)
            {
                dbContext.WatchlistItems.Remove(item);
                await dbContext.SaveChangesAsync().ConfigureAwait(false);
            }
        }

        /// <inheritdoc />
        public async Task<Watchlist> AssignWatchlistToUserAsync(Guid originalWatchlistId, Guid targetUserId)
        {
            await using var dbContext = await _dbContextFactory.CreateDbContextAsync().ConfigureAwait(false);

            var originalWatchlist = await dbContext.Watchlists
                .Include(w => w.Items)
                .FirstOrDefaultAsync(w => w.Id.Equals(originalWatchlistId))
                .ConfigureAwait(false);

            if (originalWatchlist == null)
            {
                throw new ArgumentException("Original watchlist not found", nameof(originalWatchlistId));
            }

            var newWatchlist = new Watchlist($"{originalWatchlist.Name} (Copy)", targetUserId);
            dbContext.Watchlists.Add(newWatchlist);

            foreach (var originalItem in originalWatchlist.Items)
            {
                var newItem = new WatchlistItem(newWatchlist.Id, originalItem.MediaItemId, originalItem.Order);
                dbContext.WatchlistItems.Add(newItem);
            }

            await dbContext.SaveChangesAsync().ConfigureAwait(false);

            return newWatchlist;
        }

        /// <inheritdoc />
        public async Task<bool> IsWatchlistFinishedAsync(Guid watchlistId, Guid userId)
        {
            await using var dbContext = await _dbContextFactory.CreateDbContextAsync().ConfigureAwait(false);

            var watchlist = await dbContext.Watchlists
                .Include(w => w.Items)
                .FirstOrDefaultAsync(w => w.Id.Equals(watchlistId))
                .ConfigureAwait(false);

            if (watchlist == null || watchlist.Items.Count == 0)
            {
                return false;
            }

            var mediaItemIds = watchlist.Items.Select(i => i.MediaItemId).ToList();

            // Check UserData table to see if the user has watched all items
            var watchedItemIds = await dbContext.UserData
                .Where(ud => ud.UserId.Equals(userId) && mediaItemIds.Contains(ud.ItemId) && ud.Played)
                .Select(ud => ud.ItemId)
                .ToListAsync()
                .ConfigureAwait(false);

            return watchedItemIds.Count >= mediaItemIds.Count;
        }
    }
}
