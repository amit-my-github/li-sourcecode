using System.Collections.Generic;
namespace LI.Model.BusinessModel.Dossier
{
    /// <summary>
    /// Pin unpin dossier request.
    /// </summary>
    public class PinUnpinDossierRequest
    {
        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the dossier ids.
        /// </summary>
        /// <value>
        /// The dossier ids.
        /// </value>
        public List<long> DossierIds { get; set; }

        /// <summary>
        /// Gets or sets the dossier status.
        /// </summary>
        /// <value>
        /// The dossier status.
        /// </value>
        public List<bool> DossierStatus { get; set; }
    }
}
