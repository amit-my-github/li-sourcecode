using System;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Batch job run detail class.
    /// </summary>
    public class BatchJobRunDetail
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
        /// Gets or sets the batch job identifier.
        /// </summary>
        /// <value>
        /// The batch job identifier.
        /// </value>
        public long BatchJobId { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the start time.
        /// </summary>
        /// <value>
        /// The start time.
        /// </value>
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// Gets or sets the end time.
        /// </summary>
        /// <value>
        /// The end time.
        /// </value>
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// Gets or sets the report upload path.
        /// </summary>
        /// <value>
        /// The report upload path.
        /// </value>
        public string ReportUploadPath { get; set; }

        #endregion
    }
}