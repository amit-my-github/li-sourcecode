using System;

namespace LI.BusinessLayer.AccessCode.Data
{
    /// <summary>
    /// Access code solr filter cache class
    /// </summary>
    [Serializable]
    public class AccessCodeSolrFilterCache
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
