using System;

namespace LI.BusinessLayer.AcademicBookshop.Data
{
    /// <summary>
    /// Authentication token class
    /// </summary>
    public class AuthenticationToken
    {
        #region Properties

        /// <summary>
        /// Gets or sets the token value.
        /// </summary>
        /// <value>
        /// The token value.
        /// </value>
        public string TokenValue { get; set; }

        /// <summary>
        /// Gets or sets the expires at.
        /// </summary>
        /// <value>
        /// The expires at.
        /// </value>
        public DateTime ExpiresAt { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

        #endregion
    }
}
