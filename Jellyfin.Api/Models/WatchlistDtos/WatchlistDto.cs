using System;
using System.Collections.Generic;

namespace Jellyfin.Api.Models.WatchlistDtos
{
    /// <summary>
    /// DTO for a watchlist response, including whether it is finished.
    /// </summary>
    public class WatchlistDto
    {
        /// <summary>
        /// Gets or sets the ID.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the user ID.
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the watchlist is fully finished.
        /// </summary>
        public bool IsFinished { get; set; }

        /// <summary>
        /// Gets or sets the list of items in the watchlist.
        /// </summary>
        public List<WatchlistItemDto> Items { get; set; } = new List<WatchlistItemDto>();
    }
}
