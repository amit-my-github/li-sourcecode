using System;

namespace LI.Model.BusinessModel.Awareness
{
    /// <summary>
    /// Alert execution details class
    /// </summary>
    public class AwarenessExecutionDetails
    {
        /// <summary>
        /// Gets or sets a value indicating whether send alert email.
        /// </summary>
        /// <value>
        ///   <c>true</c> if send alert email; otherwise, <c>false</c>.
        /// </value>
        public bool SendAlertEmail { get; set; }

        /// <summary>
        /// Gets or sets the type of the search.
        /// </summary>
        /// <value>
        /// The type of the search.
        /// </value>
        public string SearchType { get; set; }

        /// <summary>
        /// Gets or sets the awareness identifier.
        /// </summary>
        /// <value>
        /// The awareness identifier.
        /// </value>
        public int AwarenessId { get; set; }

        /// <summary>
        /// Gets or sets the view identifier.
        /// </summary>
        /// <value>
        /// The view identifier.
        /// </value>
        public string ViewId { get; set; }

        /// <summary>
        /// Gets or sets the last search date.
        /// </summary>
        /// <value>
        /// The last search date.
        /// </value>
        public DateTime LastSearchDate { get; set; }
    }
}
