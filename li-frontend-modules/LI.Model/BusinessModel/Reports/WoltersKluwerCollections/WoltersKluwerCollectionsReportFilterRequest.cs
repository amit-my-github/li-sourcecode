namespace LI.Model.BusinessModel.Reports.WoltersKluwerCollections
{
    /// <summary>
    /// Wolters kluwer collections report filter request class
    /// </summary>
    public class WoltersKluwerCollectionsReportFilterRequest
    {
        #region Properties

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether it is from sales report.
        /// </summary>
        /// <value>
        /// True, if it is from sales report; otherwise, false.
        /// </value>
        public bool IsFromSalesReportPage { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether it is li administrator.
        /// </summary>
        /// <value>
        /// True, if it is li administrator; otherwise false.
        /// </value>
        public bool IsLIAdministrator { get; set; }

        #endregion
    }
}
