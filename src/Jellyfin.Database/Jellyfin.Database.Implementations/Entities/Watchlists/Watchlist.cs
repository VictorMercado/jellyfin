using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Jellyfin.Database.Implementations.Entities;

namespace Jellyfin.Database.Implementations.Entities.Watchlists
{
    /// <summary>
    /// An entity representing a user's watchlist.
    /// </summary>
    public class Watchlist
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Watchlist"/> class.
        /// </summary>
        /// <param name="name">The name of the watchlist.</param>
        /// <param name="userId">The Id of the user who owns the watchlist.</param>
        public Watchlist(string name, Guid userId)
        {
            ArgumentException.ThrowIfNullOrEmpty(name);

            Id = Guid.NewGuid();
            Name = name;
            UserId = userId;
            Items = new List<WatchlistItem>();
        }

        /// <summary>
        /// Gets or sets the unique identifier for the watchlist.
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the name of the watchlist.
        /// </summary>
        [Required]
        [MaxLength(255)]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the Id of the user who owns this watchlist.
        /// </summary>
        [Required]
        public Guid UserId { get; set; }

        /// <summary>
        /// Gets or sets the navigation property to the user who owns this watchlist.
        /// </summary>
        [ForeignKey("UserId")]
        public virtual User? User { get; set; }

        /// <summary>
        /// Gets or sets the items in this watchlist.
        /// </summary>
        public virtual ICollection<WatchlistItem> Items { get; set; }
    }
}
