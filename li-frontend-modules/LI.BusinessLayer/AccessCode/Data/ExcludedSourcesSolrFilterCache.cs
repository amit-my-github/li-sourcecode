using System;

namespace LI.BusinessLayer.AccessCode.Data
{
    /// <summary>
    /// Excluded sources solr filter cache class
    /// </summary>
    [Serializable]
    public class ExcludedSourcesSolrFilterCache
    {
        #region Properties

        /// <summary>
        /// Gets or sets the timestamp.
        /// </summary>
        /// <value>
        /// The timestamp.
        /// </value>
        public DateTime Timestamp { get; set; }

        /// <summary>
        /// Gets or sets the filter.
        /// </summary>
        /// <value>
        /// The filter.
        /// </value>
        public string Filter { get; set; }

        #endregion
    }
}
