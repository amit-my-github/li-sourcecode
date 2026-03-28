using System;

namespace LI.Model.BusinessModel.Settings
{
    /// <summary>
    /// Batch job run data class.
    /// </summary>
    public class BatchJobRunData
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

        /// <summary>
        /// Gets or sets the batch job code.
        /// </summary>
        /// <value>
        /// The batch job code.
        /// </value>
        public string BatchJobCode { get; set; }

        /// <summary>
        /// Gets or sets the name of the file.
        /// </summary>
        /// <value>
        /// The name of the file.
        /// </value>
        public string FileName { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is file uploaded.
        /// </summary>
        /// <value>
        /// True if file is uploaded; otherwise false.
        /// </value>
        public bool IsFileUploaded { get; set; }

        /// <summary>
        /// Gets or sets the display path.
        /// </summary>
        /// <value>
        /// The display path.
        /// </value>
        public string DisplayPath { get; set; }

        #endregion
    }
}
