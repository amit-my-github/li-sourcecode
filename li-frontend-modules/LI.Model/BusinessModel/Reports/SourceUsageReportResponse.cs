namespace LI.Model.BusinessModel.Reports
{
    /// <summary>
    /// Source usage report response class
    /// </summary>
    public class SourceUsageReportResponse
    {
        /// <summary>
        /// Gets or sets the name of the field.
        /// </summary>
        /// <value>
        /// The name of the field.
        /// </value>
        public string FieldName { get; set; }

        /// <summary>
        /// Gets or sets the field value.
        /// </summary>
        /// <value>
        /// The field value.
        /// </value>
        public string FieldValue { get; set; }

        /// <summary>
        /// Gets or sets the count.
        /// </summary>
        /// <value>
        /// The count.
        /// </value>
        public int Count { get; set; }

        /// <summary>
        /// Gets or sets the child item.
        /// </summary>
        /// <value>
        /// The child item.
        /// </value>
        public SourceUsageReportResponse ChildItem { get; set; }
    }
}