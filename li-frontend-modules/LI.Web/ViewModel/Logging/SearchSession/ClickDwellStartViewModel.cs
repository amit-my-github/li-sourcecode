using System;

namespace LI.Web.ViewModel.Logging.SearchSession
{
    /// <summary>
    /// Click dwell start view model class
    /// </summary>
    public class ClickDwellStartViewModel
    {
        #region Properties

        /// <summary>
        /// Gets or sets the search session identifier.
        /// </summary>
        /// <value>
        /// The search session identifier.
        /// </value>
        public string SearchSessionId { get; set; }

        /// <summary>
        /// Gets or sets the timestamp.
        /// </summary>
        /// <value>
        /// The timestamp.
        /// </value>
        public DateTime? Timestamp { get; set; }

        /// <summary>
        /// Gets or sets the click dwell identifier.
        /// </summary>
        /// <value>
        /// The click dwell identifier.
        /// </value>
        public string DwellId { get; set; }

        #endregion
    }
}