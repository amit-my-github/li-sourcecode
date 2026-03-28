using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.AccessCode.Data
{
    /// <summary>
    /// Internal knowhow access code class
    /// </summary>
    [Serializable]
    public class InternalKnowhowAccessCode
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
        /// Gets or sets the type of the allow.
        /// </summary>
        /// <value>
        /// The type of the allow.
        /// </value>
        public string AllowType { get; set; }

        /// <summary>
        /// Gets or sets the sub site codes.
        /// </summary>
        /// <value>
        /// The sub site codes.
        /// </value>
        public ICollection<string> SubSiteCodes { get; set; }

        /// <summary>
        /// Gets or sets the allow filters.
        /// </summary>
        /// <value>
        /// The allow filters.
        /// </value>
        public ICollection<InternalKnowhowAccessFilter> AllowFilters { get; set; }

        #endregion
    }
}
