using System.Collections.Generic;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// External dossier overview report view model class
    /// </summary>
    public class ExternalDossierOverviewReportViewModel
    {
        /// <summary>
        /// Gets or sets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        public string CompanyName { get; set; }

        /// <summary>
        /// Gets or sets the sort options.
        /// </summary>
        /// <value>
        /// The sort options.
        /// </value>
        public Dictionary<string, string> SortOptions { get; set; }
        
        /// <summary>
        /// Gets or sets the approval status.
        /// </summary>
        /// <value>
        /// The approval status.
        /// </value>
        public Dictionary<string, string> ApprovalStatus { get; set; }

        /// <summary>
        /// Gets or sets the sort.
        /// </summary>
        /// <value>
        /// The sort.
        /// </value>
        public string Sort { get; set; }

        /// <summary>
        /// Gets or sets the approval.
        /// </summary>
        /// <value>
        /// The approval.
        /// </value>
        public string Approval { get; set; }


    }
}