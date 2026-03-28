namespace LI.Model.BusinessModel.Reports.WoltersKluwerCollections
{
    /// <summary>
    /// Wolters kluwer collections report request class
    /// </summary>
    public class WoltersKluwerCollectionsReportRequest : ExportScheduleRequest, IScheduleCriteriaData
    {
        #region Properties

        /// <summary>
        /// Gets or sets the sub site identifier.
        /// </summary>
        /// <value>
        /// The sub site identifier.
        /// </value>
        public int? SubSiteId { get; set; }

        /// <summary>
        /// Gets the law areas.
        /// </summary>
        /// <value>
        /// The law areas.
        /// </value>
        public string LawArea { get; set; }

        /// <summary>
        /// Gets the type of the source.
        /// </summary>
        /// <value>
        /// The type of the source.
        /// </value>
        public string SourceType { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the page number.
        /// </summary>
        /// <value>
        /// The page number.
        /// </value>
        public int PageNumber { get; set; }

        /// <summary>
        /// Gets or sets the exported by.
        /// </summary>
        /// <value>
        /// The exported by.
        /// </value>
        public int ExportedBy { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is export report.
        /// </summary>
        /// <value>
        /// True, if this instance is export report; otherwise, False.
        /// </value>
        public bool IsExportReport { get; set; }

        /// <summary>
        /// Gets or sets the publication title identifier.
        /// </summary>
        /// <value>
        /// The publication title identifier.
        /// </value>
        public int PublicationTitleId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether it is company administrator.
        /// </summary>
        /// <value>
        /// True, if it is company administrator; otherwise, False.
        /// </value>
        public bool IsCompanyAdministrator { get; set; }

        #endregion
    }
}
