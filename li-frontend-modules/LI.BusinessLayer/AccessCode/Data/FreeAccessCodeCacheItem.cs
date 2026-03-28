using System;

namespace LI.BusinessLayer.AccessCode.Data
{
    /// <summary>
    /// Free access code cache item class
    /// </summary>
    [Serializable]
    public class FreeAccessCodeCacheItem
    {
        #region Properties

        /// <summary>
        /// Gets or sets the access code.
        /// </summary>
        /// <value>
        /// The access code.
        /// </value>
        public string AccessCode { get; set; }

        /// <summary>
        /// Gets or sets the sub site code.
        /// </summary>
        /// <value>
        /// The sub site code.
        /// </value>
        public string SubSiteCode { get; set; }

        #endregion
    }
}
