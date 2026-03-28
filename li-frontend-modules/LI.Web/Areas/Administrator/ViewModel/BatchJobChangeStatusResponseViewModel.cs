using System;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Batch job change status response view model class
    /// </summary>
    public class BatchJobChangeStatusResponseViewModel
    {
        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="BatchJobChangeStatusResponseViewModel"/> is status.
        /// </summary>
        /// <value>
        /// <c>true</c> if status on; otherwise, <c>false</c>.
        /// </value>
        public bool Status { get; set; }

        /// <summary>
        /// Gets or sets the last updated on.
        /// </summary>
        /// <value>
        /// The last updated on.
        /// </value>
        public DateTime? LastUpdatedOn { get; set; }
    }
}