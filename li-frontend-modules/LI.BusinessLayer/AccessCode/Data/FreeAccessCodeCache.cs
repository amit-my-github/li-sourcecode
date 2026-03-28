using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.AccessCode.Data
{
    /// <summary>
    /// Free access code cache data class
    /// </summary>
    [Serializable]
    public class FreeAccessCodeCache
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
        public ICollection<FreeAccessCodeCacheItem> AccessCodes { get; set; }
        
        #endregion
    }
}
