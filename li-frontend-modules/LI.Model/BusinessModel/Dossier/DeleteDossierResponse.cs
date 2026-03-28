using System.Collections.Generic;

namespace LI.Model.BusinessModel.Dossier
{
    /// <summary>
    /// Delete dossier response class
    /// </summary>
    public class DeleteDossierResponse
    {
        /// <summary>
        /// Gets or sets the private note dossier ids.
        /// </summary>
        /// <value>
        /// The private note dossier ids.
        /// </value>
        public List<long> PrivateNoteDossierIds { get; set; }
    }
}