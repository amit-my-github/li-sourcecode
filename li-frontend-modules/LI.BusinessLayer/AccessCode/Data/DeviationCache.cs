using System;

namespace LI.BusinessLayer.AccessCode.Data
{
    /// <summary>
    /// Deviation cache class
    /// </summary>
    [Serializable]
    public class DeviationCache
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
        /// Gets or sets a value indicating whether deviation is exist or not.
        /// </summary>
        /// <value>
        /// <c>true</c> if deviation exist; otherwise, <c>false</c>.
        /// </value>
        public bool HasDeviation { get; set; }

        #endregion
    }
}
