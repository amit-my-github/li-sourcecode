namespace LI.Model.BusinessModel.Reports.AutoComplete
{
    /// <summary>
    /// Total clicks report data class
    /// </summary>
    public class TotalClicksReportData

    {
        /// <summary>
        /// Gets or sets the year.
        /// </summary>
        /// <value>
        /// The year.
        /// </value>
        public string Year { get; set; }

        /// <summary>
        /// Gets or sets the period.
        /// </summary>
        /// <value>
        /// The period (number of week or month).
        /// </value>
        public string Period { get; set; }

        /// <summary>
        /// Gets or sets the total count.
        /// </summary>
        /// <value>
        /// The total count.
        /// </value>
        public int TotalCount { get; set; }

        /// <summary>
        /// Gets or sets the total keystrokes saved count.
        /// </summary>
        /// <value>
        /// The total keystrokes saved count.
        /// </value>
        public double TotalKeystrokesSavedCount { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }
    }
}
