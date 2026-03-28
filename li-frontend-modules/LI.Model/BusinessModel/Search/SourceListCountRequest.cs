using System;

namespace LI.Model.BusinessModel.Search
{
    /// <summary>
    /// Source list count request class
    /// </summary>
    public class SourceListCountRequest
    {

        /// <summary>
        /// Gets or sets the source.
        /// </summary>
        /// <value>
        /// The source.
        /// </value>
        public string Source { get; set; }

        /// <summary>
        /// Gets or sets the last search date.
        /// </summary>
        /// <value>
        /// The last search date.
        /// </value>
        public DateTime? LastSearchDate { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the last log on.
        /// </summary>
        /// <value>
        /// The last log on.
        /// </value>
        public DateTime? LastLogOn { get; set; }

    }
}
