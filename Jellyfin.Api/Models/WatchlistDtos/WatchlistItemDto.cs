using System;

namespace Jellyfin.Api.Models.WatchlistDtos
{
    /// <summary>
    /// DTO representing an item in a watchlist.
    /// </summary>
    public class WatchlistItemDto
    {
        /// <summary>
        /// Gets or sets the unique identifier.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the associated media item id.
        /// </summary>
        public Guid MediaItemId { get; set; }

        /// <summary>
        /// Gets or sets the order.
        /// </summary>
        public int Order { get; set; }
    }
}
