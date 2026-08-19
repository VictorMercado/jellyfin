using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Jellyfin.Database.Implementations.Entities.Watchlists
{
    /// <summary>
    /// An entity representing an item inside a watchlist.
    /// </summary>
    public class WatchlistItem
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="WatchlistItem"/> class.
        /// </summary>
        /// <param name="watchlistId">The id of the watchlist this item belongs to.</param>
        /// <param name="mediaItemId">The id of the media item.</param>
        /// <param name="order">The display order of this item in the watchlist.</param>
        public WatchlistItem(Guid watchlistId, Guid mediaItemId, int order)
        {
            Id = Guid.NewGuid();
            WatchlistId = watchlistId;
            MediaItemId = mediaItemId;
            Order = order;
        }

        /// <summary>
        /// Gets or sets the unique identifier for the watchlist item.
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the Id of the watchlist this item belongs to.
        /// </summary>
        [Required]
        public Guid WatchlistId { get; set; }

        /// <summary>
        /// Gets or sets the navigation property to the watchlist.
        /// </summary>
        [ForeignKey("WatchlistId")]
        public virtual Watchlist? Watchlist { get; set; }

        /// <summary>
        /// Gets or sets the Id of the media item this entry represents.
        /// </summary>
        [Required]
        public Guid MediaItemId { get; set; }

        /// <summary>
        /// Gets or sets the order in which this item appears in the watchlist.
        /// </summary>
        [Required]
        public int Order { get; set; }
    }
}
