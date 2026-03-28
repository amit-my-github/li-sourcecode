using System.Collections.Generic;

namespace LI.Model.BusinessModel.Dossier
{
    /// <summary>
    /// Existing dossiers data class
    /// </summary>
    public class ExistingDossiersData
    {
        /// <summary>
        /// Gets or sets the existing recent dossiers.
        /// </summary>
        /// <value>
        /// The existing recent dossiers.
        /// </value>
        public List<ExistingDossiersResponse> ExistingRecentDossiers { get; set; }

        /// <summary>
        /// Gets or sets the existing other dossiers.
        /// </summary>
        /// <value>
        /// The existing other dossiers.
        /// </value>
        public List<ExistingDossiersResponse> ExistingOtherDossiers { get; set; }
    }
}
