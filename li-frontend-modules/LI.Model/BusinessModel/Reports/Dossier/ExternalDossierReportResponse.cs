using System.Collections.Generic;

namespace LI.Model.BusinessModel.Reports.Dossier
{
    /// <summary>
    /// External dossier report response class
    /// </summary>
    public class ExternalDossierReportResponse
    {
        /// <summary>
        /// Gets or sets the dossiers.
        /// </summary>
        /// <value>
        /// The dossiers.
        /// </value>
        public List<ExternalDossierReport> Dossiers { get; set; }

        /// <summary>
        /// Gets or sets the total result.
        /// </summary>
        /// <value>
        /// The total result.
        /// </value>
        public int TotalResult { get; set; }

        /// <summary>
        /// Gets or sets the error message.
        /// </summary>
        /// <value>
        /// The error message.
        /// </value>
        public string ErrorMessage { get; set; }
    }
}