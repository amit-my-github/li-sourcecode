namespace OspCustomFilterMigrationTool.Analysis
{
    /// <summary>
    /// Migration data class
    /// </summary>
    public class MigrationData
    {
        /// <summary>
        /// Gets or sets the field.
        /// </summary>
        /// <value>
        /// The field.
        /// </value>
        public string Field { get; set; }

        /// <summary>
        /// Gets or sets the value.
        /// </summary>
        /// <value>
        /// The value.
        /// </value>
        public string Value { get; set; }

        /// <summary>
        /// Gets or sets the NSP field.
        /// </summary>
        /// <value>
        /// The NSP field.
        /// </value>
        public string NspField { get; set; }

        /// <summary>
        /// Gets or sets the NSP value.
        /// </summary>
        /// <value>
        /// The NSP value.
        /// </value>
        public string NspValue { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }
    }
}
