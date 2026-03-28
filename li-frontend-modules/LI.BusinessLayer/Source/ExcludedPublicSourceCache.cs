using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Source
{
    /// <summary>
    /// Excluded public source cache class.
    /// </summary>
    [Serializable]
    public class ExcludedPublicSourceCache
    {

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ExcludedPublicSourceCache"/> class.
        /// </summary>
        public ExcludedPublicSourceCache()
        {
            ExcludedPublicSources = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the timestamp.
        /// </summary>
        /// <value>
        /// The timestamp.
        /// </value>
        public DateTime Timestamp { get; set; }

        /// <summary>
        /// Gets the excluded public sources.
        /// </summary>
        /// <value>
        /// The excluded public sources.
        /// </value>
        public ICollection<string> ExcludedPublicSources { get; private set; }

        #endregion

    }
}
