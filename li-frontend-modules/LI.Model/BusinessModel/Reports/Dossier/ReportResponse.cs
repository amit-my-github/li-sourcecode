using System.Collections.Generic;

namespace LI.Model.BusinessModel.Reports.Dossier
{
    /// <summary>
    /// Report response class
    /// </summary>
    public class ReportResponse
    {
        /// <summary>
        /// Gets or sets the dossiers.
        /// </summary>
        /// <value>
        /// The dossiers.
        /// </value>
        public List<DossierReport> Dossiers { get; set; }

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

        /// <summary>
        /// Gets or sets a value indicating whether show dossier identifier or not.
        /// </summary>
        /// <value>
        /// Returns true if show dossier identifier value is true otherwise false.
        /// </value>
        public bool ShowDossierId { get; set; }
    }
}
