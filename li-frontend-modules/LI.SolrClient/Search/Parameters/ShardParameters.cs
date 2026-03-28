using System.Collections.Generic;
using System.Linq;

namespace LI.SolrClient.Search.Parameters
{
    /// <summary>
    /// Shard parameters class
    /// </summary>
    public class ShardParameters
    {

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ShardParameters"/> class.
        /// </summary>
        public ShardParameters() : this(ShardSeparator.Combine) { }

        /// <summary>
        /// Initializes a new instance of the <see cref="ShardParameters"/> class.
        /// </summary>
        /// <param name="separator">The separator.</param>
        public ShardParameters(string separator) : this(separator, null){}

        /// <summary>
        /// Initializes a new instance of the <see cref="ShardParameters"/> class.
        /// </summary>
        /// <param name="separator">The separator.</param>
        /// <param name="shards">The shards.</param>
        public ShardParameters(string separator, ICollection<string> shards)
        {
            Separator = !string.IsNullOrWhiteSpace(separator) ? separator : ShardSeparator.Combine;
            Shards = shards != null && shards.Count > 0 ? shards : new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the separator.
        /// </summary>
        /// <value>
        /// The separator.
        /// </value>
        public string Separator { get; }

        /// <summary>
        /// The shard
        /// </summary>
        public ICollection<string> Shards { get; private set; }

        #endregion

        #region Methods

        /// <summary>
        /// Converts to string.
        /// </summary>
        /// <returns>
        /// A <see cref="string" /> that represents this instance.
        /// </returns>
        public override string ToString()
        {
            return string.Join(Separator, Shards.Select(x => x.Trim()).ToList());
        }

        #endregion
    }
}
