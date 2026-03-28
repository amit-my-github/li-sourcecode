using System;

namespace LI.Model.BusinessModel.Settings
{
    /// <summary>
    /// Batch job data class
    /// </summary>
    public class BatchJobData
    {
        #region Properties

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public long Id { get; set; }

        /// <summary>
        /// Gets or sets the job code.
        /// </summary>
        /// <value>
        /// The job code.
        /// </value>
        public string JobCode { get; set; }

        /// <summary>
        /// Gets or sets the description.
        /// </summary>
        /// <value>
        /// The description of job.
        /// </value>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="BatchJobData"/> is status.
        /// </summary>
        /// <value>
        ///   <c>true</c> if status; otherwise, <c>false</c>.
        /// </value>
        public bool Status { get; set; }

        /// <summary>
        /// Gets or sets the last updated on.
        /// </summary>
        /// <value>
        /// The last updated on.
        /// </value>
        public DateTime? LastUpdatedOn { get; set; }

        /// <summary>
        /// Gets or sets the to recipients.
        /// </summary>
        /// <value>
        /// The to recipients.
        /// </value>
        public string ToRecipients { get; set; }

        /// <summary>
        /// Gets or sets the cc recipients.
        /// </summary>
        /// <value>
        /// The cc recipients.
        /// </value>
        public string CcRecipients { get; set; }

        #endregion
    }
}
