

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// External dossier report request view model class
    /// </summary>
    public class ExternalDossierReportRequestViewModel
    {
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
        /// Gets or sets the approval status.
        /// </summary>
        /// <value>
        /// The approval status.
        /// </value>
        public string ApprovalStatus { get; set; }

        /// <summary>
        /// Gets or sets the shared identifier.
        /// </summary>
        /// <value>
        /// The shared identifier.
        /// </value>
        public long SharedId { get; set; }

        /// <summary>
        /// Gets or sets the approval status changed by.
        /// </summary>
        /// <value>
        /// The approval status changed by.
        /// </value>
        public int ApprovalStatusChangedBy { get; set; }
    }
}