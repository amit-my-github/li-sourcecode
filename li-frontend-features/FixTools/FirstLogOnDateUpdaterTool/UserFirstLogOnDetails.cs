using System;

namespace FirstLogOnDateUpdaterTool
{
    /// <summary>
    /// User first Logon details
    /// </summary>
    public class UserFirstLogOnDetails
    {
        #region Properties

        /// <summary>
        /// Gets or sets the user ids.
        /// </summary>
        /// <value>
        /// The user ids.
        /// </value>
        public int? UserIds { get; set; }

        /// <summary>
        /// Gets or sets the first log on date.
        /// </summary>
        /// <value>
        /// The first log on date.
        /// </value>
        public DateTime? FirstLogOnDate { get; set; }

        #endregion
    }
}
