using System.Collections.Generic;

namespace LI.Model.BusinessModel.Dossier
{
    /// <summary>
    /// Change dossier owner class
    /// </summary>
    public class DossierOwner
    {
        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public long DossierId { get; set; }

        /// <summary>
        /// Gets or sets the new owner identifier.
        /// </summary>
        /// <value>
        /// The new owner identifier.
        /// </value>
        public int NewOwnerId { get; set; }

        /// <summary>
        /// Gets or sets the alert ids.
        /// </summary>
        /// <value>
        /// The alert ids.
        /// </value>
        public List<int> MappedAlertIds { get; set; }
    }
}