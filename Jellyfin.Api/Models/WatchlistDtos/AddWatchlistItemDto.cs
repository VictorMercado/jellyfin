using System;
using System.ComponentModel.DataAnnotations;

namespace Jellyfin.Api.Models.WatchlistDtos
{
    /// <summary>
    /// DTO for adding an item to a watchlist.
    /// </summary>
    public class AddWatchlistItemDto
    {
        /// <summary>
        /// Gets or sets the media item id.
        /// </summary>
        [Required]
        public Guid MediaItemId { get; set; }

        /// <summary>
        /// Gets or sets the order.
        /// </summary>
        public int Order { get; set; }
    }
}
