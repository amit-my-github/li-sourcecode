using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.AccessCode.Data
{
    /// <summary>
    /// Excluded access code cache class
    /// </summary>
    [Serializable]
    public class ExcludedAccessCodeCache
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
        /// Gets or sets the access codes.
        /// </summary>
        /// <value>
        /// The access codes.
        /// </value>
        public ICollection<string> AccessCodes { get; set; }

        #endregion
    }
}
