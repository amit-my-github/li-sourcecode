using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.AccessCode.Data
{
    /// <summary>
    /// Access cache class
    /// </summary>
    [Serializable]
    public class AccessCache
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
        /// Gets or sets a value indicating whether enable enhanced internal knowhow access.
        /// </summary>
        /// <value>
        /// <c>true</c> if enhanced internal knowhow access enabled; otherwise, <c>false</c>.
        /// </value>
        public bool EnableEnhancedInternalKnowhowAccess { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether allow internal content.
        /// </summary>
        /// <value>
        /// <c>true</c> if allow internal content; otherwise, <c>false</c>.
        /// </value>
        public bool AllowInternalContent { get; set; }


        /// <summary>
        /// Gets or sets a value indicating whether tp allow access to library catalog.
        /// </summary>
        /// <value>
        ///   <c>true</c> if allow access to library catalog; otherwise, <c>false</c>.
        /// </value>
        public bool AllowAccessToLibraryCatalog { get; set; }

        /// <summary>
        /// Gets or sets the access codes.
        /// </summary>
        /// <value>
        /// The access codes.
        /// </value>
        public ICollection<string> AccessCodes { get; set; }

        /// <summary>
        /// Gets or sets the internal knowhow access codes.
        /// </summary>
        /// <value>
        /// The internal knowhow access codes.
        /// </value>
        public ICollection<string> InternalKnowhowAccessCodes { get; set; }

        /// <summary>
        /// Gets or sets the user level access codes.
        /// </summary>
        /// <value>
        /// The user level access codes.
        /// </value>
        public ICollection<string> UserLevelAccessCodes { get; set; }

        #endregion
    }
}
