namespace LI.Model.BusinessModel.User
{
    /// <summary>
    /// Move to alumni company queue process response class
    /// </summary>
    public class MoveToAlumniCompanyQueueProcessResponse
    {
        #region Properties

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the name of the report file.
        /// </summary>
        /// <value>
        /// The name of the report file.
        /// </value>
        public string ReportFileName { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether report file uploaded.
        /// </summary>
        /// <value>
        ///   <c>true</c> if report file uploaded; otherwise, <c>false</c>.
        /// </value>
        public bool IsReportFileUploaded { get; set; }

        #endregion
    }
}
