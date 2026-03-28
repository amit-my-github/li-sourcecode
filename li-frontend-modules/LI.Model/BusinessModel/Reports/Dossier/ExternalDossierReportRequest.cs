using System.Collections.Generic;

namespace LI.Model.BusinessModel.Reports.Dossier
{
    /// <summary>
    /// External dossier report request class
    /// </summary>
    public class ExternalDossierReportRequest
    {
        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }
        
        /// <summary>
        /// Gets or sets the start offset.
        /// </summary>
        /// <value>
        /// The start offset.
        /// </value>
        public int StartOffset { get; set; }

        /// <summary>
        /// Gets or sets the approval status.
        /// </summary>
        /// <value>
        /// The approval status.
        /// </value>
        public string ApprovalStatus { get; set; }

        /// <summary>
        /// Gets or sets the sort.
        /// </summary>
        /// <value>
        /// The sort.
        /// </value>
        public string Sort { get; set; }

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

        /// <summary>
        /// Gets or sets the global placeholders.
        /// </summary>
        /// <value>
        /// The global placeholders.
        /// </value>
        public Dictionary<string, string> GlobalPlaceholders { get; set; }

        
        /// <summary>
        /// Gets or sets the report header.
        /// </summary>
        /// <value>
        /// The report header.
        /// </value>
        public List<string> ReportHeader { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is legal intelligence admin.
        /// </summary>
        /// <value>
        ///  If true this instance is company admin otherwise not .
        /// </value>
        public bool IsCompanyAdmin { get; set; }

    }
}