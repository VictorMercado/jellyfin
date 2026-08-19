using System;
using System.ComponentModel.DataAnnotations;

namespace Jellyfin.Api.Models.WatchlistDtos
{
    /// <summary>
    /// DTO for creating a watchlist.
    /// </summary>
    public class CreateWatchlistDto
    {
        /// <summary>
        /// Gets or sets the name of the watchlist.
        /// </summary>
        [Required]
        public string Name { get; set; } = string.Empty;
    }
}
