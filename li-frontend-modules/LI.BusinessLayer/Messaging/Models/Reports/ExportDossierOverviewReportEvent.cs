namespace LI.BusinessLayer.Messaging.Models.Reports
{
    /// <summary>
    /// Export dossier overview report event class
    /// </summary>
    public class ExportDossierOverviewReportEvent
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
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        public string SearchText { get; set; }

        /// <summary>
        /// Gets or sets the department.
        /// </summary>
        /// <value>
        /// The department.
        /// </value>
        public string Department { get; set; }

        /// <summary>
        /// Gets or sets the start offset.
        /// </summary>
        /// <value>
        /// The start offset.
        /// </value>
        public int StartOffset { get; set; }

        /// <summary>
        /// Gets or sets the sort.
        /// </summary>
        /// <value>
        /// The sort.
        /// </value>
        public string Sort { get; set; }

        /// <summary>
        /// Gets or sets the search by.
        /// </summary>
        /// <value>
        /// The search by.
        /// </value>
        public string SearchBy { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether show dossier identifier or not.
        /// </summary>
        /// <value>
        /// Returns true if show dossier identifier value is true otherwise false.
        /// </value>
        public bool ShowDossierId { get; set; }

        /// <summary>
        /// Gets or sets the exported by.
        /// </summary>
        /// <value>
        /// The exported by.
        /// </value>
        public int ExportedBy { get; set; }

        #endregion
    }
}
