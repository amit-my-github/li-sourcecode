namespace LI.Model.BusinessModel.Settings
{
    /// <summary>
    /// Batch job report details class.
    /// </summary>
    public class BatchJobReportDetails
    {
        #region Properties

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
        /// Gets or sets the report data.
        /// </summary>
        /// <value>
        /// The report data.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1819:PropertiesShouldNotReturnArrays")]
        public byte[] ReportData { get; set; }

        #endregion
    }
}
