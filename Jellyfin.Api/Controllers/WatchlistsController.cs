using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Jellyfin.Api.Helpers;
using Jellyfin.Api.Models.WatchlistDtos;
using Jellyfin.Database.Implementations.Interfaces;
using MediaBrowser.Common.Api;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Jellyfin.Api.Controllers
{
    /// <summary>
    /// Watchlists controller.
    /// </summary>
    [Authorize]
    [Route("Users")]
    public class WatchlistsController : BaseJellyfinApiController
    {
        private readonly IWatchlistManager _watchlistManager;

        /// <summary>
        /// Initializes a new instance of the <see cref="WatchlistsController"/> class.
        /// </summary>
        /// <param name="watchlistManager">The watchlist manager.</param>
        public WatchlistsController(IWatchlistManager watchlistManager)
        {
            _watchlistManager = watchlistManager;
        }

        /// <summary>
        /// Gets all watchlists for a user.
        /// </summary>
        /// <param name="userId">The user id.</param>
        /// <returns>A list of watchlists.</returns>
        [HttpGet("{userId}/Watchlists")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<WatchlistDto>>> GetWatchlists([FromRoute, Required] Guid userId)
        {
            userId = RequestHelpers.GetUserId(User, userId);
            var watchlists = await _watchlistManager.GetWatchlistsForUserAsync(userId).ConfigureAwait(false);
            var result = new List<WatchlistDto>();

            foreach (var w in watchlists)
            {
                var isFinished = await _watchlistManager.IsWatchlistFinishedAsync(w.Id, userId).ConfigureAwait(false);
                result.Add(new WatchlistDto
                {
                    Id = w.Id,
                    Name = w.Name,
                    UserId = w.UserId,
                    IsFinished = isFinished,
                    Items = w.Items?.Select(i => new WatchlistItemDto
                    {
                        Id = i.Id,
                        MediaItemId = i.MediaItemId,
                        Order = i.Order
                    }).OrderBy(i => i.Order).ToList() ?? new List<WatchlistItemDto>()
                });
            }

            return Ok(result);
        }

        /// <summary>
        /// Gets a watchlist by ID.
        /// </summary>
        /// <param name="userId">The user id.</param>
        /// <param name="watchlistId">The watchlist id.</param>
        /// <returns>The watchlist.</returns>
        [HttpGet("{userId}/Watchlists/{watchlistId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<WatchlistDto>> GetWatchlist([FromRoute, Required] Guid userId, [FromRoute, Required] Guid watchlistId)
        {
            userId = RequestHelpers.GetUserId(User, userId);
            var watchlist = await _watchlistManager.GetWatchlistAsync(watchlistId).ConfigureAwait(false);
            if (watchlist == null || !watchlist.UserId.Equals(userId))
            {
                return NotFound();
            }

            var isFinished = await _watchlistManager.IsWatchlistFinishedAsync(watchlist.Id, userId).ConfigureAwait(false);

            return Ok(new WatchlistDto
            {
                Id = watchlist.Id,
                Name = watchlist.Name,
                UserId = watchlist.UserId,
                IsFinished = isFinished,
                Items = watchlist.Items?.Select(i => new WatchlistItemDto
                {
                    Id = i.Id,
                    MediaItemId = i.MediaItemId,
                    Order = i.Order
                }).OrderBy(i => i.Order).ToList() ?? new List<WatchlistItemDto>()
            });
        }

        /// <summary>
        /// Creates a new watchlist for a user.
        /// </summary>
        /// <param name="userId">The user id.</param>
        /// <param name="createDto">The create dto.</param>
        /// <returns>The created watchlist.</returns>
        [HttpPost("{userId}/Watchlists")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<WatchlistDto>> CreateWatchlist([FromRoute, Required] Guid userId, [FromBody, Required] CreateWatchlistDto createDto)
        {
            userId = RequestHelpers.GetUserId(User, userId);
            var watchlist = await _watchlistManager.CreateWatchlistAsync(createDto.Name, userId).ConfigureAwait(false);

            return Ok(new WatchlistDto
            {
                Id = watchlist.Id,
                Name = watchlist.Name,
                UserId = watchlist.UserId,
                IsFinished = false,
                Items = new List<WatchlistItemDto>()
            });
        }

        /// <summary>
        /// Adds an item to a watchlist.
        /// </summary>
        /// <param name="userId">The user id.</param>
        /// <param name="watchlistId">The watchlist id.</param>
        /// <param name="addDto">The add item dto.</param>
        /// <returns>An OK result.</returns>
        [HttpPost("{userId}/Watchlists/{watchlistId}/Items")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> AddItemToWatchlist([FromRoute, Required] Guid userId, [FromRoute, Required] Guid watchlistId, [FromBody, Required] AddWatchlistItemDto addDto)
        {
            userId = RequestHelpers.GetUserId(User, userId);
            var watchlist = await _watchlistManager.GetWatchlistAsync(watchlistId).ConfigureAwait(false);
            if (watchlist == null || !watchlist.UserId.Equals(userId))
            {
                return NotFound();
            }

            await _watchlistManager.AddItemToWatchlistAsync(watchlistId, addDto.MediaItemId, addDto.Order).ConfigureAwait(false);
            return NoContent();
        }

        /// <summary>
        /// Removes an item from a watchlist.
        /// </summary>
        /// <param name="userId">The user id.</param>
        /// <param name="watchlistId">The watchlist id.</param>
        /// <param name="mediaItemId">The media item id to remove.</param>
        /// <returns>An OK result.</returns>
        [HttpDelete("{userId}/Watchlists/{watchlistId}/Items/{mediaItemId}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> RemoveItemFromWatchlist([FromRoute, Required] Guid userId, [FromRoute, Required] Guid watchlistId, [FromRoute, Required] Guid mediaItemId)
        {
            userId = RequestHelpers.GetUserId(User, userId);
            var watchlist = await _watchlistManager.GetWatchlistAsync(watchlistId).ConfigureAwait(false);
            if (watchlist == null || !watchlist.UserId.Equals(userId))
            {
                return NotFound();
            }

            await _watchlistManager.RemoveItemFromWatchlistAsync(watchlistId, mediaItemId).ConfigureAwait(false);
            return NoContent();
        }

        /// <summary>
        /// Assigns a watchlist to a user.
        /// </summary>
        /// <param name="userId">The admin user id.</param>
        /// <param name="watchlistId">The watchlist id.</param>
        /// <param name="targetUserId">The target user id to assign to.</param>
        /// <returns>The copied watchlist.</returns>
        [HttpPost("{userId}/Watchlists/{watchlistId}/Assign/{targetUserId}")]
        [Authorize(Policy = Policies.RequiresElevation)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<WatchlistDto>> AssignWatchlist([FromRoute, Required] Guid userId, [FromRoute, Required] Guid watchlistId, [FromRoute, Required] Guid targetUserId)
        {
            userId = RequestHelpers.GetUserId(User, userId);
            var original = await _watchlistManager.GetWatchlistAsync(watchlistId).ConfigureAwait(false);
            if (original == null || !original.UserId.Equals(userId))
            {
                return NotFound();
            }

            var copiedWatchlist = await _watchlistManager.AssignWatchlistToUserAsync(watchlistId, targetUserId).ConfigureAwait(false);

            return Ok(new WatchlistDto
            {
                Id = copiedWatchlist.Id,
                Name = copiedWatchlist.Name,
                UserId = copiedWatchlist.UserId,
                IsFinished = false,
                Items = copiedWatchlist.Items?.Select(i => new WatchlistItemDto
                {
                    Id = i.Id,
                    MediaItemId = i.MediaItemId,
                    Order = i.Order
                }).OrderBy(i => i.Order).ToList() ?? new List<WatchlistItemDto>()
            });
        }
    }
}
